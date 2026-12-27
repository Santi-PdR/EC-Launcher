using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed record ModpackUpdatePreview(
    ModpackManifest? InstalledManifest,
    ModpackManifest PublishedManifest,
    ModpackUpdatePlan Plan);

/// <summary>
/// Connects manifest retrieval, local state, preview and the transactional updater.
/// </summary>
public sealed class ModpackUpdateCoordinator
{
    private readonly ModpackManifestClient _manifestClient;
    private readonly ModpackUpdatePlanner _planner;
    private readonly ModpackSyncService _syncService;

    public ModpackUpdateCoordinator(
        ModpackManifestClient manifestClient,
        ModpackUpdatePlanner planner,
        ModpackSyncService syncService)
    {
        _manifestClient = manifestClient ?? throw new ArgumentNullException(nameof(manifestClient));
        _planner = planner ?? throw new ArgumentNullException(nameof(planner));
        _syncService = syncService ?? throw new ArgumentNullException(nameof(syncService));
    }

    public async Task<ModpackUpdatePreview> PreviewAsync(
        string installationDirectory,
        Uri manifestUri,
        string serverId,
        CancellationToken cancellationToken = default)
    {
        ModpackManifest published = await _manifestClient.FetchAsync(
            manifestUri, serverId, cancellationToken);
        ModpackManifest? installed = await _syncService.LoadInstalledManifestAsync(
            installationDirectory, serverId, cancellationToken);
        ModpackUpdatePlan plan = await _planner.BuildPlanAsync(
            installationDirectory, installed, published, cancellationToken);
        return new ModpackUpdatePreview(installed, published, plan);
    }

    public Task<ModpackSyncResult> ApplyAsync(
        string installationDirectory,
        ModpackUpdatePreview preview,
        IProgress<ModpackSyncProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(preview);
        return _syncService.ApplyPlanAsync(
            installationDirectory,
            preview.InstalledManifest,
            preview.PublishedManifest,
            preview.Plan,
            progress,
            cancellationToken);
    }

    public Task RollbackAsync(
        string installationDirectory,
        string backupId,
        CancellationToken cancellationToken = default) =>
        _syncService.RollbackAsync(installationDirectory, backupId, cancellationToken);
}
