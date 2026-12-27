using System.Diagnostics;
using System.Net.Http;
using System.IO;
using System.Text.Json;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.Installers;
using CmlLib.Core.Installer.Forge;
extern alias NeoForgeLib;
using NeoForgeInstaller = NeoForgeLib::CmlLib.Core.Installer.NeoForge.NeoForgeInstaller;
using NeoForgeInstallOptions = NeoForgeLib::CmlLib.Core.Installer.NeoForge.Installers.NeoForgeInstallOptions;
using NeoForgeVersion = NeoForgeLib::CmlLib.Core.Installer.NeoForge.Versions.NeoForgeVersion;
using CmlLib.Core.ModLoaders.FabricMC;
using CmlLib.Core.ProcessBuilder;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class MinecraftInstallationService
{
    public async Task<IReadOnlyList<MinecraftVersionOption>> GetReleaseVersionsAsync(
        CancellationToken cancellationToken = default)
    {
        var launcher = new MinecraftLauncher();
        var versions = await launcher.GetAllVersionsAsync(cancellationToken);

        return versions
            .Where(version => string.Equals(version.Type, "release", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(version => version.ReleaseTime)
            .Select(version => new MinecraftVersionOption(
                version.Name,
                version.Type ?? "release",
                version.ReleaseTime))
            .ToList();
    }

    public async Task<IReadOnlyList<ForgeVersionOption>> GetForgeVersionsAsync(
        string minecraftVersion)
    {
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));

        var installer = new ForgeInstaller(new MinecraftLauncher());
        var versions = await installer.GetForgeVersions(minecraftVersion);

        return versions
            .OrderByDescending(version => version.IsRecommendedVersion)
            .ThenByDescending(version => version.IsLatestVersion)
            .Select(version => new ForgeVersionOption(
                version.MinecraftVersionName,
                version.ForgeVersionName,
                version.IsRecommendedVersion,
                version.IsLatestVersion,
                version.Time))
            .ToList();
    }

    public async Task<string> InstallForgeVersionAsync(
        string gameDirectory,
        string minecraftVersion,
        string forgeVersion,
        IProgress<MinecraftInstallProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));
        if (string.IsNullOrWhiteSpace(forgeVersion))
            throw new ArgumentException("Selecciona una versión de Forge.", nameof(forgeVersion));

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        cancellationToken.ThrowIfCancellationRequested();

        var launcher = new MinecraftLauncher(new MinecraftPath(fullPath));
        var fileProgress = new Progress<InstallerProgressChangedEventArgs>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                value.Name ?? "Instalando componentes de Forge",
                value.ProgressedTasks,
                value.TotalTasks,
                0,
                0));
        });
        var byteProgress = new Progress<ByteProgress>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                "Descargando componentes de Forge",
                0,
                0,
                value.ProgressedBytes,
                value.TotalBytes));
        });
        var installer = new ForgeInstaller(launcher);
        var options = new ForgeInstallOptions
        {
            FileProgress = fileProgress,
            ByteProgress = byteProgress,
            InstallerOutput = new Progress<string>(message =>
                progress?.Report(new MinecraftInstallProgress(message, 0, 0, 0, 0))),
            CancellationToken = cancellationToken,
            SkipIfAlreadyInstalled = true
        };

        string installedProfile = await installer.Install(minecraftVersion, forgeVersion, options);
        await launcher.InstallAsync(installedProfile, fileProgress, byteProgress, cancellationToken);

        string profileJson = Path.Combine(fullPath, "versions", installedProfile, $"{installedProfile}.json");
        if (!File.Exists(profileJson))
            throw new IOException($"Forge terminó sin crear el perfil esperado: {installedProfile}");

        _ = await GetJavaRuntimePathAsync(fullPath, installedProfile, cancellationToken);
        return installedProfile;
    }

    public async Task<IReadOnlyList<FabricVersionOption>> GetFabricVersionsAsync(
        string minecraftVersion,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));

        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        using var cancellationRegistration = cancellationToken.Register(httpClient.CancelPendingRequests);
        var installer = new FabricInstaller(httpClient);
        IReadOnlyCollection<FabricLoader> versions = await installer.GetLoaders(minecraftVersion);
        cancellationToken.ThrowIfCancellationRequested();

        return versions
            .Where(version => !string.IsNullOrWhiteSpace(version.Version))
            .OrderByDescending(version => version.Stable)
            .ThenByDescending(version => version.Build)
            .Select(version => new FabricVersionOption(version.Version!, version.Build, version.Stable))
            .ToList();
    }

    public async Task<string> InstallFabricVersionAsync(
        string gameDirectory,
        string minecraftVersion,
        string fabricLoaderVersion,
        IProgress<MinecraftInstallProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));
        if (string.IsNullOrWhiteSpace(fabricLoaderVersion))
            throw new ArgumentException("Selecciona una versión de Fabric.", nameof(fabricLoaderVersion));

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        cancellationToken.ThrowIfCancellationRequested();
        progress?.Report(new MinecraftInstallProgress("Preparando perfil Fabric", 0, 0, 0, 0));

        string installedProfile;
        using (var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
        using (cancellationToken.Register(httpClient.CancelPendingRequests))
        {
            var fabricInstaller = new FabricInstaller(httpClient);
            installedProfile = await fabricInstaller.Install(
                minecraftVersion, fabricLoaderVersion, new MinecraftPath(fullPath));
        }

        cancellationToken.ThrowIfCancellationRequested();

        var launcher = new MinecraftLauncher(new MinecraftPath(fullPath));
        var fileProgress = new Progress<InstallerProgressChangedEventArgs>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                value.Name ?? "Instalando componentes de Fabric",
                value.ProgressedTasks,
                value.TotalTasks,
                0,
                0));
        });
        var byteProgress = new Progress<ByteProgress>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                "Descargando componentes de Fabric",
                0,
                0,
                value.ProgressedBytes,
                value.TotalBytes));
        });

        await launcher.InstallAsync(installedProfile, fileProgress, byteProgress, cancellationToken);

        string profileJson = Path.Combine(fullPath, "versions", installedProfile, $"{installedProfile}.json");
        if (!File.Exists(profileJson))
            throw new IOException($"Fabric terminó sin crear el perfil esperado: {installedProfile}");

        _ = await GetJavaRuntimePathAsync(fullPath, installedProfile, cancellationToken);
        return installedProfile;
    }

    public async Task<IReadOnlyList<NeoForgeVersionOption>> GetNeoForgeVersionsAsync(
        string minecraftVersion)
    {
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));

        var installer = new NeoForgeInstaller(new MinecraftLauncher());
        IEnumerable<NeoForgeVersion> versions =
            await installer.GetForgeVersions(minecraftVersion);

        return versions
            .Select(version => new NeoForgeVersionOption(version.MinecraftVersion, version.VersionName))
            .ToList();
    }

    public async Task<string> InstallNeoForgeVersionAsync(
        string gameDirectory,
        string minecraftVersion,
        string neoForgeVersion,
        IProgress<MinecraftInstallProgress>? progress = null,
        CancellationToken cancellationToken = default,
        string? preferredJavaPath = null)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));
        if (string.IsNullOrWhiteSpace(minecraftVersion))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(minecraftVersion));
        if (string.IsNullOrWhiteSpace(neoForgeVersion))
            throw new ArgumentException("Selecciona una versión de NeoForge.", nameof(neoForgeVersion));

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        cancellationToken.ThrowIfCancellationRequested();
        var minecraftPath = new MinecraftPath(fullPath);
        var launcher = new MinecraftLauncher(minecraftPath);
        var fileProgress = new Progress<InstallerProgressChangedEventArgs>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                value.Name ?? "Instalando componentes de NeoForge",
                value.ProgressedTasks, value.TotalTasks, 0, 0));
        });
        var byteProgress = new Progress<ByteProgress>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                "Descargando componentes de NeoForge", 0, 0, value.ProgressedBytes, value.TotalBytes));
        });

        progress?.Report(new MinecraftInstallProgress("Preparando Minecraft base para NeoForge", 0, 0, 0, 0));
        await launcher.InstallAsync(minecraftVersion, fileProgress, byteProgress, cancellationToken);
        string javaPath = await GetJavaRuntimePathAsync(fullPath, minecraftVersion, cancellationToken, preferredJavaPath);

        var installer = new NeoForgeInstaller(launcher);
        var options = new NeoForgeInstallOptions
        {
            JavaPath = javaPath,
            FileProgress = fileProgress,
            ByteProgress = byteProgress,
            InstallerOutput = new Progress<string>(message =>
                progress?.Report(new MinecraftInstallProgress(message, 0, 0, 0, 0))),
            CancellationToken = cancellationToken,
            SkipIfAlreadyInstalled = true
        };

        string installedProfile = await installer.Install(minecraftVersion, neoForgeVersion, options);
        cancellationToken.ThrowIfCancellationRequested();
        await launcher.InstallAsync(installedProfile, fileProgress, byteProgress, cancellationToken);

        string profileJson = Path.Combine(fullPath, "versions", installedProfile, $"{installedProfile}.json");
        if (!File.Exists(profileJson))
            throw new IOException($"NeoForge terminó sin crear el perfil esperado: {installedProfile}");

        _ = await GetJavaRuntimePathAsync(fullPath, installedProfile, cancellationToken, preferredJavaPath);
        return installedProfile;
    }
    public async Task<string> GetJavaRuntimePathAsync(
        string gameDirectory,
        string versionId,
        CancellationToken cancellationToken = default,
        string? preferredJavaPath = null)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));

        if (string.IsNullOrWhiteSpace(versionId))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(versionId));

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        int? requiredMajor = ReadRequiredJavaMajor(fullPath, versionId);
        var javaRuntimeService = new JavaRuntimeService();

        if (!string.IsNullOrWhiteSpace(preferredJavaPath))
            return (await javaRuntimeService.ValidateAsync(
                preferredJavaPath, requiredMajor, cancellationToken)).ExecutablePath;

        var launcher = new MinecraftLauncher(new MinecraftPath(fullPath));
        var version = await launcher.GetVersionAsync(versionId, cancellationToken);
        string? javaPath = launcher.GetJavaPath(version);

        if (string.IsNullOrWhiteSpace(javaPath))
            throw new FileNotFoundException($"No se encontró una instalación de Java compatible con Minecraft {versionId}.");

        string fullJavaPath = Path.GetFullPath(javaPath);
        if (!File.Exists(fullJavaPath))
            throw new FileNotFoundException(
                $"La ruta de Java indicada para Minecraft {versionId} no existe.",
                fullJavaPath);

        JavaRuntimeInfo validatedRuntime = await javaRuntimeService.ValidateAsync(
            fullJavaPath, requiredMajor, cancellationToken);
        return validatedRuntime.ExecutablePath;
    }

    private static int? ReadRequiredJavaMajor(string gameDirectory, string versionId)
    {
        string profileJson = Path.Combine(gameDirectory, "versions", versionId, $"{versionId}.json");
        if (!File.Exists(profileJson))
            return null;

        using JsonDocument profile = JsonDocument.Parse(File.ReadAllText(profileJson));
        JsonElement root = profile.RootElement;
        if (TryReadJavaMajor(root, out int major))
            return major;

        string? inheritedVersion = root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("inheritsFrom", out JsonElement inherited) &&
            inherited.ValueKind == JsonValueKind.String
                ? inherited.GetString()
                : null;

        if (string.IsNullOrWhiteSpace(inheritedVersion))
            return null;

        string baseJson = Path.Combine(
            gameDirectory, "versions", inheritedVersion, $"{inheritedVersion}.json");
        if (!File.Exists(baseJson))
            return null;

        using JsonDocument baseProfile = JsonDocument.Parse(File.ReadAllText(baseJson));
        return TryReadJavaMajor(baseProfile.RootElement, out major) ? major : null;
    }

    private static bool TryReadJavaMajor(JsonElement root, out int major)
    {
        major = 0;
        return root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty("javaVersion", out JsonElement javaVersion) &&
            javaVersion.ValueKind == JsonValueKind.Object &&
            javaVersion.TryGetProperty("majorVersion", out JsonElement majorElement) &&
            majorElement.ValueKind == JsonValueKind.Number &&
            majorElement.TryGetInt32(out major);
    }

    internal async Task<Process> BuildGameProcessAsync(
        string gameDirectory,
        string versionId,
        MSession session,
        int maximumRamMb = 6656,
        CancellationToken cancellationToken = default,
        string? preferredJavaPath = null)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));
        if (string.IsNullOrWhiteSpace(versionId))
            throw new ArgumentException("Selecciona una versión instalada.", nameof(versionId));
        ArgumentNullException.ThrowIfNull(session);
        if (maximumRamMb < 1024 || maximumRamMb > 65536)
            throw new ArgumentOutOfRangeException(
                nameof(maximumRamMb),
                "La memoria asignada debe estar entre 1024 MB y 65536 MB.");

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        cancellationToken.ThrowIfCancellationRequested();

        string javaPath = await GetJavaRuntimePathAsync(fullPath, versionId, cancellationToken, preferredJavaPath);
        var launcher = new MinecraftLauncher(new MinecraftPath(fullPath));
        return await launcher.BuildProcessAsync(
            versionId,
            new MLaunchOption
            {
                Session = session,
                JavaPath = javaPath,
                MaximumRamMb = maximumRamMb
            },
            cancellationToken);
    }

    public async Task InstallVanillaVersionAsync(
        string gameDirectory,
        string versionId,
        IProgress<MinecraftInstallProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(gameDirectory))
            throw new ArgumentException("La carpeta de instalación no es válida.", nameof(gameDirectory));

        if (string.IsNullOrWhiteSpace(versionId))
            throw new ArgumentException("Selecciona una versión de Minecraft.", nameof(versionId));

        string fullPath = Path.GetFullPath(gameDirectory);
        if (!Directory.Exists(fullPath))
            throw new DirectoryNotFoundException("La carpeta de instalación ya no existe.");

        cancellationToken.ThrowIfCancellationRequested();

        var launcher = new MinecraftLauncher(new MinecraftPath(fullPath));
        var taskProgress = new Progress<InstallerProgressChangedEventArgs>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                value.Name ?? "Instalando archivos",
                value.ProgressedTasks,
                value.TotalTasks,
                0,
                0));
        });
        var byteProgressVanilla = new Progress<ByteProgress>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                "Descargando archivos",
                0,
                0,
                value.ProgressedBytes,
                value.TotalBytes));
        });

        await launcher.InstallAsync(versionId, taskProgress, byteProgressVanilla, cancellationToken);

        string installedVersionJson = Path.Combine(fullPath, "versions", versionId, $"{versionId}.json");
        if (!File.Exists(installedVersionJson))
            throw new IOException("La descarga terminó, pero no se encontró el archivo de versión esperado. La instalación debe revisarse.");

        _ = await GetJavaRuntimePathAsync(fullPath, versionId, cancellationToken);
    }
}
