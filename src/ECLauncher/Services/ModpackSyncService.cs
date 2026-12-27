using System.IO;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed record ModpackSyncProgress(int CompletedFiles, int TotalFiles, string CurrentPath);
public sealed record ModpackSyncResult(
    string BackupId,
    string ServerId,
    string? PreviousVersion,
    string InstalledVersion,
    int DownloadedFiles,
    int RemovedFiles);

public sealed class ModpackPlanChangedException(string message) : InvalidOperationException(message);

/// <summary>
/// Applies an approved modpack plan with verified HTTPS downloads and a recoverable backup.
/// </summary>
public sealed class ModpackSyncService
{
    private static readonly JsonSerializerOptions JsonOptions = ModpackManifestJson.CreateOptions();
    private readonly HttpClient _httpClient;
    private readonly ModpackUpdatePlanner _planner = new();

    public ModpackSyncService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<ModpackManifest?> LoadInstalledManifestAsync(
        string installationDirectory,
        string expectedServerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedServerId);
        string root = Path.GetFullPath(installationDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de instalación del modpack no existe.");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de instalación no puede ser un enlace.");

        string metadataRoot = Path.Combine(root, ".ec-launcher");
        if (!Directory.Exists(metadataRoot))
            return null;
        if ((File.GetAttributes(metadataRoot) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta interna del launcher no puede ser un enlace.");

        string statePath = Path.Combine(metadataRoot, "installed-manifest.json");
        if (!File.Exists(statePath))
            return null;
        if ((File.GetAttributes(statePath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("El manifiesto instalado no puede ser un enlace.");

        ModpackManifest? manifest;
        try
        {
            string json = await File.ReadAllTextAsync(statePath, cancellationToken);
            manifest = JsonSerializer.Deserialize<ModpackManifest>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("El manifiesto instalado está dañado.", exception);
        }

        if (manifest is null)
            throw new InvalidDataException("El manifiesto instalado está vacío.");
        ModpackManifestValidator.Validate(manifest, expectedServerId);
        return manifest;
    }

    public async Task<ModpackSyncResult> ApplyPlanAsync(
        string installationDirectory,
        ModpackManifest? installedManifest,
        ModpackManifest publishedManifest,
        ModpackUpdatePlan approvedPlan,
        IProgress<ModpackSyncProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(approvedPlan);
        ModpackManifestValidator.Validate(publishedManifest);
        if (installedManifest is not null)
            ModpackManifestValidator.Validate(installedManifest, publishedManifest.ServerId);

        string root = Path.GetFullPath(installationDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de instalación del modpack no existe.");

        ModpackUpdatePlan freshPlan = await _planner.BuildPlanAsync(
            root, installedManifest, publishedManifest, cancellationToken);
        if (!PlansMatch(approvedPlan, freshPlan))
            throw new ModpackPlanChangedException(
                "Los archivos locales cambiaron después de mostrar el resumen. Vuelve a revisar los cambios antes de aplicarlos.");

        string metadataRoot = Path.Combine(root, ".ec-launcher");
        EnsureSafeDirectory(root, metadataRoot);
        string backupId = Guid.NewGuid().ToString("N");
        string stagingRoot = Path.Combine(metadataRoot, "staging", backupId);
        string backupRoot = Path.Combine(metadataRoot, "rollback", backupId);
        EnsureSafeDirectory(metadataRoot, Path.GetDirectoryName(stagingRoot)!);
        EnsureSafeDirectory(metadataRoot, Path.GetDirectoryName(backupRoot)!);
        Directory.CreateDirectory(stagingRoot);
        Directory.CreateDirectory(backupRoot);

        string journalPath = Path.Combine(backupRoot, "transaction.json");
        string statePath = Path.Combine(metadataRoot, "installed-manifest.json");
        if (File.Exists(statePath) &&
            (File.GetAttributes(statePath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("El manifiesto instalado no puede ser un enlace.");

        var journal = new ModpackTransactionJournal
        {
            BackupId = backupId,
            ServerId = publishedManifest.ServerId,
            PreviousVersion = installedManifest?.Version,
            TargetVersion = publishedManifest.Version,
            CreatedAt = DateTimeOffset.UtcNow,
            PreviousManifestExists = File.Exists(statePath)
        };

        var targetEntries = publishedManifest.Files.ToDictionary(
            file => file.Path, StringComparer.OrdinalIgnoreCase);
        ModpackSyncAction[] downloads = freshPlan.Actions
            .Where(action => action.Kind is ModpackSyncActionKind.Download or ModpackSyncActionKind.ReplaceRequired)
            .ToArray();

        try
        {
            await WriteJournalAsync(journalPath, journal);
            int completedDownloads = 0;
            foreach (ModpackSyncAction action in downloads)
            {
                cancellationToken.ThrowIfCancellationRequested();
                ModpackFileEntry entry = targetEntries[action.Path];
                _ = ModpackUpdatePlanner.ResolveSafePath(root, entry.Path);
                string stagedPath = Path.Combine(
                    stagingRoot, entry.Path.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(stagedPath)!);
                await DownloadAndVerifyAsync(entry, stagedPath, cancellationToken);
                completedDownloads++;
                progress?.Report(new ModpackSyncProgress(completedDownloads, downloads.Length, entry.Path));
            }

            if (journal.PreviousManifestExists)
            {
                string previousManifestBackup = Path.Combine(backupRoot, "installed-manifest.json");
                File.Move(statePath, previousManifestBackup);
            }

            int removedFiles = 0;
            foreach (ModpackSyncAction action in freshPlan.Actions.Where(action =>
                         action.Kind is ModpackSyncActionKind.Download or
                             ModpackSyncActionKind.ReplaceRequired or ModpackSyncActionKind.Remove))
            {
                cancellationToken.ThrowIfCancellationRequested();
                string targetPath = ModpackUpdatePlanner.ResolveSafePath(root, action.Path);
                if (Directory.Exists(targetPath))
                    throw new ModpackPlanChangedException($"La ruta ahora es una carpeta: {action.Path}.");

                bool hadOriginal = File.Exists(targetPath);
                bool installsNewFile = action.Kind is ModpackSyncActionKind.Download or ModpackSyncActionKind.ReplaceRequired;
                if (action.Kind == ModpackSyncActionKind.Remove && !hadOriginal)
                    throw new ModpackPlanChangedException($"El archivo que se iba a retirar ya no existe: {action.Path}.");

                var change = new ModpackTransactionChange
                {
                    RelativePath = action.Path,
                    HadOriginal = hadOriginal,
                    InstallsNewFile = installsNewFile
                };
                journal.Changes.Add(change);
                await WriteJournalAsync(journalPath, journal);

                if (hadOriginal)
                {
                    string backupFile = Path.Combine(
                        backupRoot, "files", action.Path.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(backupFile)!);
                    File.Move(targetPath, backupFile);
                }

                if (installsNewFile)
                {
                    targetPath = ModpackUpdatePlanner.ResolveSafePath(root, action.Path);
                    Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
                    string stagedPath = Path.Combine(
                        stagingRoot, action.Path.Replace('/', Path.DirectorySeparatorChar));
                    File.Move(stagedPath, targetPath);
                }
                else
                {
                    removedFiles++;
                }
            }

            await WriteAtomicAsync(statePath, JsonSerializer.Serialize(publishedManifest, JsonOptions), cancellationToken);
            journal.Completed = true;
            await WriteJournalAsync(journalPath, journal);

            return new ModpackSyncResult(
                backupId,
                publishedManifest.ServerId,
                installedManifest?.Version,
                publishedManifest.Version,
                downloads.Length,
                removedFiles);
        }
        catch (Exception applyException)
        {
            try
            {
                await RollbackCoreAsync(root, backupRoot, journalPath, journal);
                if (Directory.Exists(backupRoot))
                    Directory.Delete(backupRoot, recursive: true);
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException(
                    "La actualización falló y también hubo un problema al restaurar los archivos anteriores. Conservamos la carpeta de recuperación.",
                    applyException,
                    rollbackException);
            }

            throw;
        }
        finally
        {
            if (Directory.Exists(stagingRoot))
                Directory.Delete(stagingRoot, recursive: true);
        }
    }

    public Task RollbackAsync(
        string installationDirectory,
        string backupId,
        CancellationToken cancellationToken = default) =>
        RollbackAsync(installationDirectory, backupId, expectedServerId: null, cancellationToken: cancellationToken);

    public async Task<IReadOnlyList<ModpackRollbackPoint>> ListRollbackPointsAsync(
        string installationDirectory,
        string expectedServerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedServerId);

        string root = Path.GetFullPath(installationDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de instalación del modpack no existe.");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de instalación no puede ser un enlace.");

        string metadataRoot = Path.Combine(root, ".ec-launcher");
        string rollbackRoot = Path.Combine(metadataRoot, "rollback");
        if (!Directory.Exists(rollbackRoot))
            return Array.Empty<ModpackRollbackPoint>();
        if ((File.GetAttributes(metadataRoot) & FileAttributes.ReparsePoint) != 0 ||
            (File.GetAttributes(rollbackRoot) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de recuperación no puede ser un enlace.");

        var points = new List<ModpackRollbackPoint>();
        foreach (string backupRoot in Directory.EnumerateDirectories(rollbackRoot))
        {
            cancellationToken.ThrowIfCancellationRequested();
            string backupId = Path.GetFileName(backupRoot);
            try
            {
                if (!Guid.TryParseExact(backupId, "N", out _) ||
                    (File.GetAttributes(backupRoot) & FileAttributes.ReparsePoint) != 0)
                    continue;

                string journalPath = Path.Combine(backupRoot, "transaction.json");
                if (!File.Exists(journalPath) ||
                    (File.GetAttributes(journalPath) & FileAttributes.ReparsePoint) != 0)
                    continue;

                var journalInfo = new FileInfo(journalPath);
                if (journalInfo.Length > 1024 * 1024)
                    continue;

                ModpackTransactionJournal? journal = JsonSerializer.Deserialize<ModpackTransactionJournal>(
                    await File.ReadAllTextAsync(journalPath, cancellationToken), JsonOptions);
                if (journal is null ||
                    !IsRecoverableJournal(root, backupRoot, backupId, expectedServerId, journal))
                    continue;

                DateTimeOffset createdAt = journal.CreatedAt == default
                    ? new DateTimeOffset(Directory.GetLastWriteTimeUtc(backupRoot), TimeSpan.Zero)
                    : journal.CreatedAt;
                points.Add(new ModpackRollbackPoint(
                    journal.BackupId,
                    journal.ServerId,
                    journal.PreviousVersion,
                    journal.TargetVersion,
                    createdAt,
                    journal.Changes.Count));
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException or JsonException or
                    InvalidDataException or ArgumentException or NotSupportedException)
            {
                // A damaged recovery folder must not hide other valid recovery points.
            }
        }

        return points
            .OrderByDescending(point => point.CreatedAt)
            .ToArray();
    }

    public async Task RollbackAsync(
        string installationDirectory,
        string backupId,
        string? expectedServerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(installationDirectory);
        if (!Guid.TryParseExact(backupId, "N", out _))
            throw new ArgumentException("El identificador de recuperación no es válido.", nameof(backupId));

        string root = Path.GetFullPath(installationDirectory);
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException("La carpeta de instalación del modpack no existe.");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de instalación no puede ser un enlace.");

        string metadataRoot = Path.Combine(root, ".ec-launcher");
        EnsureSafeDirectory(root, metadataRoot);
        string rollbackRoot = Path.Combine(metadataRoot, "rollback");
        EnsureSafeDirectory(metadataRoot, rollbackRoot);
        string backupRoot = Path.Combine(rollbackRoot, backupId);
        if (!Directory.Exists(backupRoot))
            throw new DirectoryNotFoundException("No se encontró esa copia de recuperación.");
        if ((File.GetAttributes(backupRoot) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La copia de recuperación no puede ser un enlace.");

        string journalPath = Path.Combine(backupRoot, "transaction.json");
        if (!File.Exists(journalPath) ||
            (File.GetAttributes(journalPath) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La copia de recuperación no contiene un registro válido o utiliza un enlace.");

        if (new FileInfo(journalPath).Length > 1024 * 1024)
            throw new InvalidDataException("El registro de recuperación supera el tamaño permitido.");

        ModpackTransactionJournal? journal =
            JsonSerializer.Deserialize<ModpackTransactionJournal>(
                await File.ReadAllTextAsync(journalPath, cancellationToken), JsonOptions);
        if (journal is null ||
            !IsRecoverableJournal(root, backupRoot, backupId, expectedServerId, journal))
            throw new InvalidDataException("La copia no está completa, no corresponde a este servidor o ya se utilizó.");

        await RollbackCoreAsync(root, backupRoot, journalPath, journal);
    }

    private static bool IsRecoverableJournal(
        string root,
        string backupRoot,
        string backupId,
        string? expectedServerId,
        ModpackTransactionJournal journal)
    {
        if (!string.Equals(journal.BackupId, backupId, StringComparison.Ordinal) ||
            !journal.Completed ||
            journal.RolledBack ||
            string.IsNullOrWhiteSpace(journal.ServerId) ||
            (expectedServerId is not null &&
             !string.Equals(journal.ServerId, expectedServerId, StringComparison.Ordinal)) ||
            journal.Changes is null ||
            journal.Changes.Count > 100_000)
            return false;

        foreach (ModpackTransactionChange change in journal.Changes)
        {
            if (change is null || string.IsNullOrWhiteSpace(change.RelativePath))
                return false;

            _ = ModpackUpdatePlanner.ResolveSafePath(root, change.RelativePath);
            if (!change.HadOriginal)
                continue;

            string backupFile = ResolveSafeBackupFile(backupRoot, change.RelativePath);
            if (!File.Exists(backupFile) ||
                (File.GetAttributes(backupFile) & FileAttributes.ReparsePoint) != 0)
                return false;
        }

        if (journal.PreviousManifestExists)
        {
            string previousManifest = Path.Combine(backupRoot, "installed-manifest.json");
            if (!File.Exists(previousManifest) ||
                (File.GetAttributes(previousManifest) & FileAttributes.ReparsePoint) != 0)
                return false;
        }

        return true;
    }

    private static string ResolveSafeBackupFile(string backupRoot, string relativePath)
    {
        ModpackManifestValidator.ValidateRelativePath(relativePath);
        string candidate = Path.GetFullPath(Path.Combine(
            backupRoot, "files", relativePath.Replace('/', Path.DirectorySeparatorChar)));
        string filesRoot = Path.GetFullPath(Path.Combine(backupRoot, "files"));
        string prefix = filesRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La ruta de recuperación sale de su carpeta.");

        if (Directory.Exists(filesRoot) &&
            (File.GetAttributes(filesRoot) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta de archivos recuperados no puede ser un enlace.");

        string current = filesRoot;
        foreach (string segment in relativePath.Split('/'))
        {
            current = Path.Combine(current, segment);
            if ((Directory.Exists(current) || File.Exists(current)) &&
                (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("La copia de recuperación contiene un enlace.");
        }

        return candidate;
    }

    private async Task DownloadAndVerifyAsync(
        ModpackFileEntry entry,
        string destinationPath,
        CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(entry.DownloadUrl, UriKind.Absolute, out Uri? uri) ||
            uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.UserInfo))
            throw new InvalidDataException($"La descarga de {entry.Path} no utiliza una dirección HTTPS válida.");

        using HttpResponseMessage response = await _httpClient.GetAsync(
            uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        if (response.RequestMessage?.RequestUri is Uri finalUri && finalUri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidDataException("La descarga fue redirigida fuera de HTTPS.");
        if (response.Content.Headers.ContentLength is long contentLength && contentLength != entry.Size)
            throw new InvalidDataException($"El tamaño anunciado no coincide con el manifiesto: {entry.Path}.");

        await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var output = new FileStream(
            destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        byte[] buffer = new byte[128 * 1024];
        long totalBytes = 0;
        while (true)
        {
            int read = await input.ReadAsync(buffer, cancellationToken);
            if (read == 0)
                break;
            totalBytes += read;
            if (totalBytes > entry.Size)
                throw new InvalidDataException($"La descarga supera el tamaño indicado: {entry.Path}.");
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }
        await output.FlushAsync(cancellationToken);

        if (totalBytes != entry.Size)
            throw new InvalidDataException($"La descarga está incompleta: {entry.Path}.");

        await output.DisposeAsync();
        await using var verifyStream = new FileStream(
            destinationPath, FileMode.Open, FileAccess.Read, FileShare.Read,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        byte[] hash = await SHA256.HashDataAsync(verifyStream, cancellationToken);
        if (!string.Equals(Convert.ToHexString(hash), entry.Sha256, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"La verificación SHA-256 falló para {entry.Path}.");
    }

    private static bool PlansMatch(ModpackUpdatePlan approved, ModpackUpdatePlan current)
    {
        if (!string.Equals(approved.ServerId, current.ServerId, StringComparison.Ordinal) ||
            !string.Equals(approved.PreviousVersion, current.PreviousVersion, StringComparison.Ordinal) ||
            !string.Equals(approved.TargetVersion, current.TargetVersion, StringComparison.Ordinal) ||
            approved.Actions.Count != current.Actions.Count)
            return false;

        for (int i = 0; i < approved.Actions.Count; i++)
        {
            ModpackSyncAction left = approved.Actions[i];
            ModpackSyncAction right = current.Actions[i];
            if (!string.Equals(left.Path, right.Path, StringComparison.OrdinalIgnoreCase) ||
                left.Kind != right.Kind ||
                !string.Equals(left.LocalSha256, right.LocalSha256, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(left.TargetSha256, right.TargetSha256, StringComparison.OrdinalIgnoreCase))
                return false;
        }
        return true;
    }

    private static void EnsureSafeDirectory(string root, string directory)
    {
        string fullRoot = Path.GetFullPath(root);
        string fullDirectory = Path.GetFullPath(directory);
        string prefix = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!fullDirectory.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La carpeta interna de sincronización queda fuera de la instalación.");

        if (File.Exists(fullDirectory))
            throw new InvalidDataException("La ruta interna de sincronización está ocupada por un archivo.");
        if (Directory.Exists(fullDirectory) &&
            (File.GetAttributes(fullDirectory) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("La carpeta interna de sincronización no puede ser un enlace.");
        Directory.CreateDirectory(fullDirectory);
    }

    private static async Task WriteAtomicAsync(string path, string contents, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            await File.WriteAllTextAsync(temporary, contents, cancellationToken);
            File.Move(temporary, path, true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }

    private static async Task WriteJournalAsync(string path, ModpackTransactionJournal journal)
    {
        await WriteAtomicAsync(path, JsonSerializer.Serialize(journal, JsonOptions), CancellationToken.None);
    }

    private static Task RollbackCoreAsync(
        string root,
        string backupRoot,
        string journalPath,
        ModpackTransactionJournal journal)
    {
        foreach (ModpackTransactionChange change in journal.Changes.AsEnumerable().Reverse())
        {
            string target = ModpackUpdatePlanner.ResolveSafePath(root, change.RelativePath);
            string backup = Path.Combine(
                backupRoot, "files", change.RelativePath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(backup))
            {
                if (Directory.Exists(target))
                    throw new InvalidDataException($"No se puede restaurar porque la ruta ahora es una carpeta: {change.RelativePath}.");
                if (File.Exists(target))
                    File.Delete(target);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(backup, target, overwrite: true);
            }
            else if (!change.HadOriginal && change.InstallsNewFile && File.Exists(target))
            {
                File.Delete(target);
            }
        }

        string metadataRoot = Path.Combine(root, ".ec-launcher");
        string statePath = Path.Combine(metadataRoot, "installed-manifest.json");
        string previousManifestBackup = Path.Combine(backupRoot, "installed-manifest.json");
        if (File.Exists(previousManifestBackup))
        {
            if (File.Exists(statePath))
                File.Delete(statePath);
            File.Copy(previousManifestBackup, statePath, overwrite: true);
        }
        else if (!journal.PreviousManifestExists && File.Exists(statePath))
        {
            File.Delete(statePath);
        }

        journal.RolledBack = true;
        return WriteJournalAsync(journalPath, journal);
    }
}

internal sealed class ModpackTransactionJournal
{
    public ModpackTransactionJournal() { }
    public string BackupId { get; set; } = string.Empty;
    public string ServerId { get; set; } = string.Empty;
    public string? PreviousVersion { get; set; }
    public string TargetVersion { get; set; } = string.Empty;
    public bool PreviousManifestExists { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public bool Completed { get; set; }
    public bool RolledBack { get; set; }
    public List<ModpackTransactionChange> Changes { get; set; } = [];
}

internal sealed class ModpackTransactionChange
{
    public ModpackTransactionChange() { }
    public string RelativePath { get; set; } = string.Empty;
    public bool HadOriginal { get; set; }
    public bool InstallsNewFile { get; set; }
}
