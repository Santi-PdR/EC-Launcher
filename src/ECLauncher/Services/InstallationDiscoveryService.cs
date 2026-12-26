using System.IO;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class InstallationDiscoveryService
{
    public MinecraftInstallation? FindDefaultInstallation()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string defaultDirectory = Path.Combine(appData, ".minecraft");

        return IsMinecraftDirectory(defaultDirectory)
            ? new MinecraftInstallation("Minecraft (predeterminada)", defaultDirectory, true)
            : null;
    }

    public bool IsMinecraftDirectory(string directory)
    {
        if (!Directory.Exists(directory))
            return false;

        return Directory.Exists(Path.Combine(directory, "versions"))
            || Directory.Exists(Path.Combine(directory, "libraries"))
            || Directory.Exists(Path.Combine(directory, "assets"));
    }

    public MinecraftInstallation CreateSelectedInstallation(string directory)
    {
        if (!IsMinecraftDirectory(directory))
            throw new InvalidDataException("La carpeta seleccionada no parece contener una instalación de Minecraft Java.");

        return new MinecraftInstallation(
            Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
            Path.GetFullPath(directory),
            false);
    }
}
