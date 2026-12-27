namespace ECLauncher.Models;

public sealed record JavaRuntimeInfo(
    string ExecutablePath,
    string VersionText,
    int MajorVersion,
    int? RequiredMajorVersion);
