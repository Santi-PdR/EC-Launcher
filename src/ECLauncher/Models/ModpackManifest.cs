namespace ECLauncher.Models;

public enum ModpackFileConflictPolicy
{
    PreserveLocalChanges,
    ReplaceRequired
}

public sealed record ModpackManifest(
    int SchemaVersion,
    string ServerId,
    string Version,
    DateTimeOffset PublishedAt,
    string? Changelog,
    IReadOnlyList<ModpackFileEntry> Files);

public sealed record ModpackFileEntry(
    string Path,
    long Size,
    string Sha256,
    string DownloadUrl,
    ModpackFileConflictPolicy ConflictPolicy = ModpackFileConflictPolicy.PreserveLocalChanges);

public enum ModpackSyncActionKind
{
    Download,
    ReplaceRequired,
    PreserveLocal,
    Remove,
    Keep
}

public sealed record ModpackSyncAction(
    string Path,
    ModpackSyncActionKind Kind,
    string? LocalSha256,
    string? TargetSha256,
    string Reason);

public sealed record ModpackUpdatePlan(
    string ServerId,
    string? PreviousVersion,
    string TargetVersion,
    IReadOnlyList<ModpackSyncAction> Actions);
