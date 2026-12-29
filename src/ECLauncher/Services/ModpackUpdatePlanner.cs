using System.IO;
using System.Security.Cryptography;
using ECLauncher.Models;

namespace ECLauncher.Services;

/// <summary>
/// Creates a safe preview of modpack changes. It does not download, overwrite or delete files.
/// </summary>
public sealed class ModpackUpdatePlanner
{
    public async Task<ModpackUpdatePlan> BuildPlanAsync(
        string installationDirectory,
        ModpackManifest? installedManifest,
        ModpackManifest publishedManifest,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationDirectory);
        ArgumentNullException.ThrowIfNull(publishedManifest);
        ModpackManifestValidator.Validate(publishedManifest);

        if (installedManifest is not null)
        {
            ModpackManifestValidator.Validate(installedManifest, publishedManifest.ServerId);
        }

        string root = Path.GetFullPath(installationDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de instalación del modpack no existe.");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de instalación no puede ser un enlace o punto de reanálisis.");

        var previousFiles = (installedManifest?.Files ?? Array.Empty<ModpackFileEntry>())
            .ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var publishedFiles = publishedManifest.Files.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var actions = new List<ModpackSyncAction>();

        foreach (ModpackFileEntry target in publishedManifest.Files.OrderBy(file => file.Path, StringComparer.OrdinalIgnoreCase))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string localPath = ResolveSafePath(root, target.Path);
            ModpackFileEntry? previous = previousFiles.GetValueOrDefault(target.Path);

            if (Directory.Exists(localPath))
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.PreserveLocal, null, target.Sha256,
                    "Ya existe una carpeta con el nombre del archivo; no se modifica."));
                continue;
            }

            string? localHash = File.Exists(localPath)
                ? await ComputeSha256Async(localPath, cancellationToken)
                : null;

            if (localHash is null)
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.Download, null, target.Sha256,
                    "El archivo todavía no existe en la instalación."));
                continue;
            }

            if (string.Equals(localHash, target.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.Keep, localHash, target.Sha256,
                    "El archivo local ya coincide con la publicación."));
                continue;
            }

            bool localMatchesPrevious = previous is not null &&
                string.Equals(localHash, previous.Sha256, StringComparison.OrdinalIgnoreCase);
            bool isPersonalMod = target.Path.StartsWith("mods/", StringComparison.OrdinalIgnoreCase);
            if (isPersonalMod && !localMatchesPrevious)
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.PreserveLocal, localHash, target.Sha256,
                    "Este mod tiene cambios locales; se conserva para proteger mods personales y ajustes del jugador."));
            }
            else if (target.ConflictPolicy == ModpackFileConflictPolicy.ReplaceRequired)
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.ReplaceRequired, localHash, target.Sha256,
                    "El owner marcó este archivo como obligatorio; se reemplazará al aplicar."));
            }
            else if (localMatchesPrevious)
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.Download, localHash, target.Sha256,
                    "El archivo coincide con la versión anterior y puede actualizarse."));
            }
            else
            {
                actions.Add(new(target.Path, ModpackSyncActionKind.PreserveLocal, localHash, target.Sha256,
                    "El archivo tiene cambios locales; se conservará."));
            }
        }

        foreach (ModpackFileEntry previous in previousFiles.Values
                     .Where(file => !publishedFiles.ContainsKey(file.Path))
                     .OrderBy(file => file.Path, StringComparer.OrdinalIgnoreCase))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string localPath = ResolveSafePath(root, previous.Path);
            if (Directory.Exists(localPath))
            {
                actions.Add(new(previous.Path, ModpackSyncActionKind.PreserveLocal, null, null,
                    "La ruta retirada ahora es una carpeta; no se elimina."));
                continue;
            }
            if (!File.Exists(localPath))
                continue;

            string localHash = await ComputeSha256Async(localPath, cancellationToken);
            if (string.Equals(localHash, previous.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                actions.Add(new(previous.Path, ModpackSyncActionKind.Remove, localHash, null,
                    "El owner retiró el archivo y no tiene cambios locales."));
            }
            else
            {
                actions.Add(new(previous.Path, ModpackSyncActionKind.PreserveLocal, localHash, null,
                    "El owner retiró el archivo, pero tiene cambios locales; se conservará."));
            }
        }

        return new ModpackUpdatePlan(
            publishedManifest.ServerId,
            installedManifest?.Version,
            publishedManifest.Version,
            actions);
    }

    public static string ResolveSafePath(string installationRoot, string relativePath)
    {
        ModpackManifestValidator.ValidateRelativePath(relativePath);
        string root = Path.GetFullPath(installationRoot);
        string candidate = Path.GetFullPath(Path.Combine(
            root,
            relativePath.Replace('/', Path.DirectorySeparatorChar)));
        string rootPrefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La ruta del manifiesto intenta salir de la carpeta de instalación.");

        string current = root;
        string[] segments = relativePath.Split('/');
        for (int i = 0; i < segments.Length; i++)
        {
            current = Path.Combine(current, segments[i]);
            if ((Directory.Exists(current) || File.Exists(current)) &&
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"No se puede actualizar a través de un enlace: {relativePath}.");
        }

        return candidate;
    }

    private static async Task<string> ComputeSha256Async(string path, CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        byte[] hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return Convert.ToHexString(hash);
    }
}
