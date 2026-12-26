using System.IO;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class InstallationDiscoveryService
{
    private const string ManagedMarkerFile = ".ec-launcher-instance";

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
        string fullPath = Path.GetFullPath(directory);
        if (!IsMinecraftDirectory(fullPath))
            throw new InvalidDataException("La carpeta seleccionada no parece contener una instalación de Minecraft Java.");

        string name = Path.GetFileName(fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return new MinecraftInstallation(name, fullPath, false);
    }

    public MinecraftInstallation CreateNewInstallation(string name)
    {
        string safeName = SanitizeInstallationName(name);
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string instancesRoot = Path.Combine(localAppData, "EternalCraft", "Instances");
        string instanceDirectory = Path.Combine(instancesRoot, safeName);
        string markerPath = Path.Combine(instanceDirectory, ManagedMarkerFile);

        Directory.CreateDirectory(instancesRoot);

        if (Directory.Exists(instanceDirectory))
        {
            if (!File.Exists(markerPath))
                throw new IOException("Ya existe una carpeta con ese nombre y no pertenece al launcher. Elige otro nombre para no modificarla.");

            return new MinecraftInstallation(safeName, instanceDirectory, false, true);
        }

        Directory.CreateDirectory(instanceDirectory);
        File.WriteAllText(markerPath, "Eternal Craft Launcher managed game directory");
        return new MinecraftInstallation(safeName, instanceDirectory, false, true);
    }

    public bool IsManagedInstallation(string directory) =>
        Directory.Exists(directory) && File.Exists(Path.Combine(directory, ManagedMarkerFile));

    private static string SanitizeInstallationName(string name)
    {
        string trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed is "." or "..")
            throw new ArgumentException("Escribe un nombre válido para la instalación.", nameof(name));

        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        string safeName = new(trimmed.Select(character =>
            invalidCharacters.Contains(character) || character is '/' or '\\' ? '-' : character).ToArray());

        safeName = safeName.Trim().TrimEnd('.');
        if (string.IsNullOrWhiteSpace(safeName) || safeName is "." or "..")
            throw new ArgumentException("Ese nombre no se puede usar como carpeta.", nameof(name));

        return safeName;
    }
}
