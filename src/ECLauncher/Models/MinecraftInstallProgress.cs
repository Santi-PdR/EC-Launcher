namespace ECLauncher.Models;

public sealed record MinecraftInstallProgress(
    string Message,
    int CompletedTasks,
    int TotalTasks,
    long CompletedBytes,
    long TotalBytes);
