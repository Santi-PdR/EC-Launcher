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
    IReadOnlyList<ModpackSourceFile> PublishedFiles,
    IReadOnlyList<ModpackSourceChange> Changes);

/// <summary>
/// Scans an owner-selected modpack folder or selected individual files and previews publication changes.
/// It never uploads or modifies the source folder.
/// </summary>
public sealed class ModpackPublicationPlanner
{
    public async Task<ModpackPublicationPlan> BuildPlanAsync(
        string sourceDirectory,
        string serverId,
        string targetVersion,
        ModpackManifest? previousManifest = null,
        IReadOnlyCollection<string>? selectedPaths = null,
        IReadOnlyCollection<string>? explicitlyRemovedPaths = null,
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

        var previousFiles = (previousManifest?.Files ?? Array.Empty<ModpackFileEntry>())
            .ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
        List<ModpackSourceFile> currentFiles;
        List<ModpackSourceFile> publishedFiles;
        var changes = new List<ModpackSourceChange>();

        if (selectedPaths is null)
        {
            if (explicitlyRemovedPaths is { Count: > 0 })
                throw new ArgumentException("Las retiradas explícitas solo se usan al administrar archivos individuales.", nameof(explicitlyRemovedPaths));

            currentFiles = await ScanFolderAsync(root, cancellationToken);
            publishedFiles = [.. currentFiles];
            var currentByPath = currentFiles.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);

            foreach (ModpackSourceFile current in currentFiles)
                changes.Add(CreateChange(current, previousFiles.GetValueOrDefault(current.Path)));

            foreach (ModpackFileEntry previous in previousFiles.Values
                         .Where(file => !currentByPath.ContainsKey(file.Path))
                         .OrderBy(file => file.Path, StringComparer.OrdinalIgnoreCase))
            {
                changes.Add(new(previous.Path, ModpackSourceChangeKind.Removed, previous.Size, null,
                    previous.Sha256, null, previous.ConflictPolicy));
            }
        }
        else
        {
            var selected = ValidateSelection(selectedPaths, nameof(selectedPaths));
            var removed = ValidateSelection(explicitlyRemovedPaths ?? Array.Empty<string>(), nameof(explicitlyRemovedPaths));
            if (selected.Overlaps(removed))
                throw new ArgumentException("Un archivo no puede seleccionarse y retirarse en la misma publicación.");

            foreach (string path in removed)
            {
                if (!previousFiles.ContainsKey(path))
                    throw new InvalidDataException($"No se puede retirar un archivo que no figura en la publicación anterior: {path}.");
            }

            currentFiles = [];
            foreach (string path in selected.OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
            {
                cancellationToken.ThrowIfCancellationRequested();
                string fullPath = ResolveSourceFile(root, path);
                currentFiles.Add(await InspectFileAsync(fullPath, path, cancellationToken));
            }

            var currentByPath = currentFiles.ToDictionary(file => file.Path, StringComparer.OrdinalIgnoreCase);
            publishedFiles = [.. currentFiles];
            foreach (ModpackFileEntry previous in previousFiles.Values)
            {
                if (removed.Contains(previous.Path))
                {
                    changes.Add(new(previous.Path, ModpackSourceChangeKind.Removed, previous.Size, null,
                        previous.Sha256, null, previous.ConflictPolicy));
                }
                else if (!currentByPath.ContainsKey(previous.Path))
                {
                    // An unselected file remains published exactly as it was.
                    publishedFiles.Add(new ModpackSourceFile(previous.Path, previous.Size, previous.Sha256));
                    changes.Add(new(previous.Path, ModpackSourceChangeKind.Unchanged,
                        previous.Size, previous.Size, previous.Sha256, previous.Sha256, previous.ConflictPolicy));
                }
            }

            foreach (ModpackSourceFile current in currentFiles)
                changes.Add(CreateChange(current, previousFiles.GetValueOrDefault(current.Path)));
        }

        currentFiles.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Path, right.Path));
        publishedFiles.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Path, right.Path));
        changes.Sort((left, right) => StringComparer.OrdinalIgnoreCase.Compare(left.Path, right.Path));

        return new ModpackPublicationPlan(serverId, targetVersion, root, currentFiles, publishedFiles, changes);
    }

    private static HashSet<string> ValidateSelection(IEnumerable<string> paths, string parameterName)
    {
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string path in paths)
        {
            ModpackManifestValidator.ValidateRelativePath(path);
            if (!selected.Add(path))
                throw new ArgumentException($"La selección contiene una ruta duplicada: {path}.", parameterName);
        }
        return selected;
    }

    private static async Task<List<ModpackSourceFile>> ScanFolderAsync(
        string root,
        CancellationToken cancellationToken)
    {
        var files = new List<ModpackSourceFile>();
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

                files.Add(await InspectFileAsync(entry, relativePath, cancellationToken));
            }
        }

        return files;
    }

    private static string ResolveSourceFile(string root, string relativePath)
    {
        ModpackManifestValidator.ValidateRelativePath(relativePath);
        string candidate = Path.GetFullPath(Path.Combine(
            root, relativePath.Replace('/', Path.DirectorySeparatorChar)));
        string prefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La selección intenta salir de la carpeta de origen.");

        string current = root;
        string[] segments = relativePath.Split('/');
        for (int i = 0; i < segments.Length; i++)
        {
            current = Path.Combine(current, segments[i]);
            if (!File.Exists(current) && !Directory.Exists(current))
                throw new FileNotFoundException($"No se encontró el archivo seleccionado: {relativePath}.", current);
            FileAttributes attributes = File.GetAttributes(current);
            if ((attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException($"El archivo seleccionado utiliza un enlace: {relativePath}.");
            if (i < segments.Length - 1 && (attributes & FileAttributes.Directory) == 0)
                throw new InvalidDataException($"La ruta seleccionada atraviesa un archivo: {relativePath}.");
        }

        if (Directory.Exists(candidate))
            throw new InvalidDataException($"La selección debe ser un archivo, no una carpeta: {relativePath}.");
        return candidate;
    }

    private static async Task<ModpackSourceFile> InspectFileAsync(
        string fullPath,
        string relativePath,
        CancellationToken cancellationToken)
    {
        ModpackManifestValidator.ValidateRelativePath(relativePath);
        await using var stream = new FileStream(
            fullPath, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        long size = stream.Length;
        if (size > 2L * 1024 * 1024 * 1024)
            throw new InvalidDataException($"El archivo supera el límite de 2 GB: {relativePath}.");
        byte[] hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return new ModpackSourceFile(relativePath, size, Convert.ToHexString(hash));
    }

    private static ModpackSourceChange CreateChange(
        ModpackSourceFile current,
        ModpackFileEntry? previous)
    {
        if (previous is null)
            return new(current.Path, ModpackSourceChangeKind.Added, null, current.Size,
                null, current.Sha256, ModpackFileConflictPolicy.PreserveLocalChanges);

        bool unchanged = current.Size == previous.Size &&
            string.Equals(current.Sha256, previous.Sha256, StringComparison.OrdinalIgnoreCase);
        return new(current.Path,
            unchanged ? ModpackSourceChangeKind.Unchanged : ModpackSourceChangeKind.Modified,
            previous.Size, current.Size, previous.Sha256, current.Sha256, previous.ConflictPolicy);
    }
}
