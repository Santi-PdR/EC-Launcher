using System.IO;
using ECLauncher.Models;

namespace ECLauncher.Services;

/// <summary>
/// Storage adapter for a future free-tier backend (for example, Supabase Storage or an object store).
/// </summary>
public interface IModpackFileStorage
{
    Task<ModpackStoredObject> UploadAsync(
        string serverId,
        string version,
        string relativePath,
        Stream content,
        long size,
        string sha256,
        CancellationToken cancellationToken);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
}

public sealed record ModpackStoredObject(string StorageKey, string DownloadUrl);

/// <summary>
/// Publishes the manifest only after every new or changed file has been stored successfully.
/// </summary>
public interface IModpackManifestStore
{
    Task PublishAsync(ModpackManifest manifest, CancellationToken cancellationToken);
}
