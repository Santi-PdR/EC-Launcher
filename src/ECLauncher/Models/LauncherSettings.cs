namespace ECLauncher.Models;

public sealed class LauncherSettings
{
    public List<MinecraftInstallation> Installations { get; set; } = [];
    public string? SelectedGameDirectory { get; set; }
    public string? SelectedServerId { get; set; }
    public string? SelectedJavaPath { get; set; }
}
