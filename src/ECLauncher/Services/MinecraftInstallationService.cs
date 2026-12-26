using System.IO;
using CmlLib.Core;
using CmlLib.Core.Installers;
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

    public async Task<string> GetJavaRuntimePathAsync(
        string gameDirectory,
        string versionId,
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
        var version = await launcher.GetVersionAsync(versionId, cancellationToken);
        string? javaPath = launcher.GetJavaPath(version);

        if (string.IsNullOrWhiteSpace(javaPath))
            throw new FileNotFoundException($"No se encontró una instalación de Java compatible con Minecraft {versionId}.");

        string fullJavaPath = Path.GetFullPath(javaPath);
        if (!File.Exists(fullJavaPath))
            throw new FileNotFoundException(
                $"La ruta de Java indicada para Minecraft {versionId} no existe.",
                fullJavaPath);

        return fullJavaPath;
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
        var byteProgress = new Progress<ByteProgress>(value =>
        {
            progress?.Report(new MinecraftInstallProgress(
                "Descargando archivos",
                0,
                0,
                value.ProgressedBytes,
                value.TotalBytes));
        });

        await launcher.InstallAsync(versionId, taskProgress, byteProgress, cancellationToken);

        string installedVersionJson = Path.Combine(fullPath, "versions", versionId, $"{versionId}.json");
        if (!File.Exists(installedVersionJson))
            throw new IOException("La descarga terminó, pero no se encontró el archivo de versión esperado. La instalación debe revisarse.");

        _ = await GetJavaRuntimePathAsync(fullPath, versionId, cancellationToken);
    }
}
