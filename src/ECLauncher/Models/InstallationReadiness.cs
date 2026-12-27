namespace ECLauncher.Models;

public sealed record InstallationReadiness(bool IsRecognized, bool IsReadyForSelectedServer, string Message);
