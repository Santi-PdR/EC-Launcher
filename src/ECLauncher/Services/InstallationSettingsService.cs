using System.IO;
using System.Text.Json;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class InstallationSettingsService
{
    private readonly string _settingsPath;
    private readonly InstallationDiscoveryService _discoveryService;

    public InstallationSettingsService(InstallationDiscoveryService discoveryService, string? settingsPathOverride = null)
    {
        _discoveryService = discoveryService;
        if (!string.IsNullOrWhiteSpace(settingsPathOverride))
        {
            _settingsPath = Path.GetFullPath(settingsPathOverride);
            return;
        }

        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _settingsPath = Path.Combine(localAppData, "EternalCraft", "launcher-settings.json");
    }

    public LauncherSettings Load()
    {
        if (!File.Exists(_settingsPath))
            return new LauncherSettings();

        try
        {
            string json = File.ReadAllText(_settingsPath);
            LauncherSettings? settings = JsonSerializer.Deserialize<LauncherSettings>(json);
            if (settings is null)
                return new LauncherSettings();

            settings.Installations ??= [];
            settings.ThemeMode = string.Equals(settings.ThemeMode, "light", StringComparison.OrdinalIgnoreCase) ? "light" : "dark";
            settings.AccentColor = IsAllowedAccent(settings.AccentColor) ? settings.AccentColor : "#258BFF";
            settings.SeasonThemeMode = IsAllowedSeason(settings.SeasonThemeMode) ? settings.SeasonThemeMode : "auto";
            if (settings.MaximumRamMb < MinecraftExecutionSettings.MinimumRamMb ||
                settings.MaximumRamMb > MinecraftExecutionSettings.MaximumRamMbLimit ||
                settings.MaximumRamMb % MinecraftExecutionSettings.RamStepMb != 0)
                settings.MaximumRamMb = MinecraftExecutionSettings.DefaultMaximumRamMb;
            settings.ServerBackgroundPaths ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            settings.ServerBackgroundPaths = settings.ServerBackgroundPaths
                .Where(pair => ((pair.Key is "siege" or "ghouls" or "jobs") && !string.IsNullOrWhiteSpace(pair.Value)))
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase);
            settings.Installations = settings.Installations
                .Where(IsStillAvailable)
                .GroupBy(installation => installation.GameDirectory, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();

            if (settings.SelectedGameDirectory is not null &&
                !settings.Installations.Any(installation =>
                    string.Equals(installation.GameDirectory, settings.SelectedGameDirectory, StringComparison.OrdinalIgnoreCase)))
            {
                settings.SelectedGameDirectory = null;
            }

            if (settings.SelectedServerId is not null &&
                !ServerCatalog.CreateDefault().Any(server =>
                    server.CanSelect && string.Equals(server.Id, settings.SelectedServerId, StringComparison.Ordinal)))
            {
                settings.SelectedServerId = null;
            }

            return settings;
        }
        catch (JsonException)
        {
            return new LauncherSettings();
        }
        catch (IOException)
        {
            return new LauncherSettings();
        }
        catch (UnauthorizedAccessException)
        {
            return new LauncherSettings();
        }
    }

    public void Save(
        IEnumerable<MinecraftInstallation> installations,
        MinecraftInstallation? selectedInstallation,
        string? selectedServerId = null,
        string? selectedJavaPath = null,
        string themeMode = "dark",
        string accentColor = "#258BFF",
        IReadOnlyDictionary<string, string>? serverBackgroundPaths = null,
        MinecraftExecutionSettings? executionSettings = null,
        string seasonThemeMode = "auto",
        bool reduceMotion = false)
    {
        string directory = Path.GetDirectoryName(_settingsPath)!;
        Directory.CreateDirectory(directory);

        MinecraftExecutionSettings effectiveExecutionSettings = executionSettings ?? new MinecraftExecutionSettings();
        effectiveExecutionSettings.Validate();

        var settings = new LauncherSettings
        {
            Installations = installations.ToList(),
            SelectedGameDirectory = selectedInstallation?.GameDirectory,
            SelectedServerId = selectedServerId is not null &&
                ServerCatalog.CreateDefault().Any(server =>
                    server.CanSelect && string.Equals(server.Id, selectedServerId, StringComparison.Ordinal))
                    ? selectedServerId
                    : null,
            SelectedJavaPath = string.IsNullOrWhiteSpace(selectedJavaPath) ? null : Path.GetFullPath(selectedJavaPath),
            MaximumRamMb = effectiveExecutionSettings.MaximumRamMb,
            MinimizeOnGameStart = effectiveExecutionSettings.MinimizeOnGameStart,
            ThemeMode = string.Equals(themeMode, "light", StringComparison.OrdinalIgnoreCase) ? "light" : "dark",
            AccentColor = IsAllowedAccent(accentColor) ? accentColor : "#55B8FF",
            SeasonThemeMode = IsAllowedSeason(seasonThemeMode) ? seasonThemeMode : "auto",
            ReduceMotion = reduceMotion,
            ServerBackgroundPaths = (serverBackgroundPaths ?? new Dictionary<string, string>())
                .Where(pair => ((pair.Key is "siege" or "ghouls" or "jobs") && !string.IsNullOrWhiteSpace(pair.Value)))
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.OrdinalIgnoreCase)
        };

        string temporaryPath = _settingsPath + ".tmp";
        string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });

        try
        {
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, _settingsPath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
                File.Delete(temporaryPath);
        }
    }

    private static bool IsAllowedSeason(string? mode) =>
        mode is "auto" or "spring" or "summer" or "autumn" or "winter" or "christmas" or "halloween" or "endofyear";

    private static bool IsAllowedAccent(string? color) =>
        color is "#258BFF" or "#55B8FF" or "#8CCFFF" or "#D7A85A" or "#C65C52" or "#8CA66B";

    private bool IsStillAvailable(MinecraftInstallation installation)
    {
        if (installation.IsManaged)
            return _discoveryService.IsManagedInstallation(installation.GameDirectory);

        return _discoveryService.IsMinecraftDirectory(installation.GameDirectory);
    }
}
