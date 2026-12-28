namespace ECLauncher.Models;

public sealed class LauncherSettings
{
    public List<MinecraftInstallation> Installations { get; set; } = [];
    public string? SelectedGameDirectory { get; set; }
    public string? SelectedServerId { get; set; }
    public string? SelectedJavaPath { get; set; }
    public int MaximumRamMb { get; set; } = MinecraftExecutionSettings.DefaultMaximumRamMb;
    public bool MinimizeOnGameStart { get; set; } = true;
    public string ThemeMode { get; set; } = "dark";
    public string AccentColor { get; set; } = "#258BFF";
    public string SeasonThemeMode { get; set; } = "auto";
    public bool ReduceMotion { get; set; }
    public Dictionary<string, string> ServerBackgroundPaths { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
