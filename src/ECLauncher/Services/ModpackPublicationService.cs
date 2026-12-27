using System.IO;
using System.Security.Cryptography;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class ModpackPublicationService
{
    public async Task<ModpackManifest> PublishAsync(
        ModpackPublicationPlan plan,
        ModpackManifest? previousManifest,
        string? changelog,
        IModpackFileStorage fileStorage,
        IModpackManifestStore manifestStore,
        IReadOnlyDictionary<string, ModpackFileConflictPolicy>? policyOverrides = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(fileStorage);
        ArgumentNullException.ThrowIfNull(manifestStore);

        var header = new ModpackManifest(1, plan.ServerId, plan.TargetVersion, DateTimeOffset.UtcNow, changelog, []);
        ModpackManifestValidator.Validate(header);
        if (previousManifest is not null)
            ModpackManifestValidator.Validate(previousManifest, plan.ServerId);

        string root = Path.GetFullPath(plan.SourceDirectory);
        if (!Directory.Exists(root) || (File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de origen ya no está disponible o es un enlace.");

        var previousFiles = (previousManifest?.Files ?? Array.Empty<ModpackFileEntry>())
            .ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var currentFiles = plan.CurrentFiles.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var publishedFiles = plan.PublishedFiles.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var overrides = new Dictionary<string, ModpackFileConflictPolicy>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in policyOverrides ?? new Dictionary<string, ModpackFileConflictPolicy>())
        {
            ModpackManifestValidator.ValidateRelativePath(pair.Key);
            if (!publishedFiles.ContainsKey(pair.Key))
                throw new InvalidDataException($"No se puede cambiar la política de un archivo que no se publicará: {pair.Key}.");
            if (!Enum.IsDefined(pair.Value))
                throw new InvalidDataException($"La política seleccionada no es válida para {pair.Key}.");
            if (!overrides.TryAdd(pair.Key, pair.Value))
                throw new InvalidDataException($"La política se indicó dos veces para {pair.Key}.");
        }

        if (currentFiles.Keys.Any(path => !publishedFiles.ContainsKey(path)))
            throw new InvalidDataException("El plan incluye archivos seleccionados que no forman parte de la publicación.");

        var uploaded = new List<ModpackStoredObject>();
        try
        {
            var manifestFiles = new List<ModpackFileEntry>();
            foreach (ModpackSourceFile file in plan.PublishedFiles.OrderBy(item => item.Path, StringComparer.OrdinalIgnoreCase))
            {
                cancellationToken.ThrowIfCancellationRequested();
                previousFiles.TryGetValue(file.Path, out ModpackFileEntry? previous);
                currentFiles.TryGetValue(file.Path, out ModpackSourceFile? current);

                string downloadUrl;
                ModpackFileConflictPolicy policy = overrides.GetValueOrDefault(
                    file.Path, previous?.ConflictPolicy ?? ModpackFileConflictPolicy.PreserveLocalChanges);

                bool matchesPrevious = previous is not null &&
                    previous.Size == file.Size &&
                    string.Equals(previous.Sha256, file.Sha256, StringComparison.OrdinalIgnoreCase);

                if (current is null)
                {
                    if (!matchesPrevious)
                        throw new InvalidDataException($"El plan intenta conservar un archivo que no existe en la publicación anterior: {file.Path}.");
                    downloadUrl = previous!.DownloadUrl;
                }
                else if (matchesPrevious)
                {
                    downloadUrl = previous!.DownloadUrl;
                }
                else
                {
                    string sourcePath = ResolveSafeSourceFile(root, current.Path);
                    await using var stream = new FileStream(
                        sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                        128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                    long actualSize = stream.Length;
                    byte[] actualHash = await SHA256.HashDataAsync(stream, cancellationToken);
                    string actualHashText = Convert.ToHexString(actualHash);
                    if (actualSize != current.Size ||
                        !string.Equals(actualHashText, current.Sha256, StringComparison.OrdinalIgnoreCase))
                        throw new ModpackPlanChangedException(
                            $"El archivo cambió después de preparar la publicación: {current.Path}.");

                    stream.Position = 0;
                    ModpackStoredObject stored = await fileStorage.UploadAsync(
                        plan.ServerId, plan.TargetVersion, current.Path,
                        stream, current.Size, current.Sha256, cancellationToken);
                    if (stored is null || string.IsNullOrWhiteSpace(stored.StorageKey))
                        throw new InvalidDataException($"El almacenamiento no devolvió una clave válida para {current.Path}.");
                    uploaded.Add(stored);

                    if (!Uri.TryCreate(stored.DownloadUrl, UriKind.Absolute, out Uri? downloadUri) ||
                        downloadUri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(downloadUri.UserInfo))
                        throw new InvalidDataException($"El almacenamiento devolvió una URL insegura para {current.Path}.");
                    downloadUrl = stored.DownloadUrl;
                }

                manifestFiles.Add(new ModpackFileEntry(
                    file.Path, file.Size, file.Sha256, downloadUrl, policy));
            }

            var manifest = new ModpackManifest(
                1, plan.ServerId, plan.TargetVersion, DateTimeOffset.UtcNow, changelog, manifestFiles);
            ModpackManifestValidator.Validate(manifest);
            await manifestStore.PublishAsync(manifest, cancellationToken);
            return manifest;
        }
        catch (Exception publicationException)
        {
            var cleanupErrors = new List<Exception>();
            foreach (ModpackStoredObject stored in uploaded.AsEnumerable().Reverse())
            {
                try
                {
                    await fileStorage.DeleteAsync(stored.StorageKey, CancellationToken.None);
                }
                catch (Exception cleanupException)
                {
                    cleanupErrors.Add(cleanupException);
                }
            }

            if (cleanupErrors.Count > 0)
                throw new AggregateException(
                    "La publicación falló y no se pudieron retirar todos los archivos temporales del almacenamiento.",
                    [publicationException, .. cleanupErrors]);
            throw;
        }
    }

    private static string ResolveSafeSourceFile(string root, string relativePath)
    {
        ModpackManifestValidator.ValidateRelativePath(relativePath);
        string candidate = Path.GetFullPath(Path.Combine(
            root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La ruta del archivo intenta salir de la carpeta de origen.");

        string current = root;
        string[] segments = relativePath.Split('/');
        for (int i = 0; i < segments.Length; i++)
        {
            current = Path.Combine(current, segments[i]);
            if (!File.Exists(current) && !Directory.Exists(current))
                throw new FileNotFoundException($"No se encontró el archivo de origen: {relativePath}.", current);
            FileAttributes attributes = File.GetAttributes(current);
            if ((attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"El archivo de origen utiliza un enlace: {relativePath}.");
            if (i < segments.Length - 1 && (attributes & FileAttributes.Directory) == 0)
                throw new InvalidDataException($"La ruta de origen atraviesa un archivo: {relativePath}.");
        }

        if (Directory.Exists(candidate))
            throw new InvalidDataException($"La ruta seleccionada es una carpeta: {relativePath}.");
        return candidate;
    }
}
