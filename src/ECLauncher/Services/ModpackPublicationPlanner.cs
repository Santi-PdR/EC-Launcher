using System.IO;
using System.Security.Cryptography;
using ECLauncher.Models;

namespace ECLauncher.Services;

public enum ModpackSourceChangeKind
{
    Added,
    Modified,
    Removed,
    Unchanged
}

public sealed record ModpackSourceFile(string Path, long Size, string Sha256);

public sealed record ModpackSourceChange(
    string Path,
    ModpackSourceChangeKind Kind,
    long? PreviousSize,
    long? CurrentSize,
    string? PreviousSha256,
    string? CurrentSha256,
    ModpackFileConflictPolicy ConflictPolicy);

public sealed record ModpackPublicationPlan(
    string ServerId,
    string TargetVersion,
    string SourceDirectory,
    IReadOnlyList<ModpackSourceFile> CurrentFiles,
    IReadOnlyList<ModpackSourceChange> Changes);

/// <summary>
/// Scans an owner-selected modpack folder and previews additions, edits and removals.
/// It never uploads or modifies the source folder.
/// </summary>
public sealed class ModpackPublicationPlanner
{
    public async Task<ModpackPublicationPlan> BuildPlanAsync(
        string sourceDirectory,
        string serverId,
        string targetVersion,
        ModpackManifest? previousManifest = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceDirectory);
        var header = new ModpackManifest(1, serverId, targetVersion, DateTimeOffset.UtcNow, null, []);
        ModpackManifestValidator.Validate(header);
        if (previousManifest is not null)
            ModpackManifestValidator.Validate(previousManifest, serverId);

        string root = Path.GetFullPath(sourceDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de origen del modpack no existe.");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de origen no puede ser un enlace o punto de reanálisis.");

        var currentFiles = new List<ModpackSourceFile>();
        var pendingDirectories = new Stack<string>();
        pendingDirectories.Push(root);

        while (pendingDirectories.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string currentDirectory = pendingDirectories.Pop();
            foreach (string entry in Directory.EnumerateFileSystemEntries(currentDirectory)
                         .OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                cancellationToken.ThrowIfCancellationRequested();
                FileAttributes attributes = File.GetAttributes(entry);
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException($"El origen contiene un enlace que no se puede publicar: {entry}.");

                string relativePath = Path.GetRelativePath(root, entry).Replace('\\', '/');
                if ((attributes & FileAttributes.Directory) != 0)
                {
                    if (relativePath.Equals(".ec-launcher", StringComparison.OrdinalIgnoreCase))
                        continue;
                    pendingDirectories.Push(entry);
                    continue;
                }

                ModpackManifestValidator.ValidateRelativePath(relativePath);
                var info = new FileInfo(entry);
                if (info.Length > 2L * 1024 * 1024 * 1024)
                    throw new InvalidDataException($"El archivo supera el límite de 2 GB: {relativePath}.");

                await using var stream = new FileStream(
                    entry, FileMode.Open, FileAccess.Read, FileShare.Read,
                    128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                byte[] hash = await SHA256.HashDataAsync(stream, cancellationToken);
                currentFiles.Add(new ModpackSourceFile(relativePath, info.Length, Convert.ToHexString(hash)));
            }
        }

        currentFiles.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Path, right.Path));
        var previousFiles = (previousManifest?.Files ?? Array.Empty<ModpackFileEntry>())
            .ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var currentByPath = currentFiles.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        var changes = new List<ModpackSourceChange>();

        foreach (ModpackSourceFile current in currentFiles)
        {
            if (!previousFiles.TryGetValue(current.Path, out ModpackFileEntry? previous))
            {
                changes.Add(new(current.Path, ModpackSourceChangeKind.Added, null, current.Size,
                    null, current.Sha256, ModpackFileConflictPolicy.PreserveLocalChanges));
            }
            else
            {
                bool unchanged = current.Size == previous.Size &&
                    string.Equals(current.Sha256, previous.Sha256, StringComparison.OrdinalIgnoreCase);
                changes.Add(new(current.Path,
                    unchanged ? ModpackSourceChangeKind.Unchanged : ModpackSourceChangeKind.Modified,
                    previous.Size, current.Size, previous.Sha256, current.Sha256, previous.ConflictPolicy));
            }
        }

        foreach (ModpackFileEntry previous in previousFiles.Values
                     .Where(file => !currentByPath.ContainsKey(file.Path))
                     .OrderBy(file => file.Path, StringComparer.OrdinalIgnoreCase))
        {
            changes.Add(new(previous.Path, ModpackSourceChangeKind.Removed, previous.Size, null,
                previous.Sha256, null, previous.ConflictPolicy));
        }

        return new ModpackPublicationPlan(serverId, targetVersion, root, currentFiles, changes);
    }
}
