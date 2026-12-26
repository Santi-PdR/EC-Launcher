namespace ECLauncher.Models;

public sealed record MinecraftInstallation(
    string Name,
    string GameDirectory,
    bool IsDefault,
    bool IsManaged = false);
