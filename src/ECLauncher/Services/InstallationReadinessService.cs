using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class InstallationReadinessService(InstallationDiscoveryService discoveryService)
{
    private static readonly Regex SafeProfileId = new(
        @"^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public InstallationReadiness Check(MinecraftInstallation? installation, ServerInfo? selectedServer)
    {
        if (installation is null)
            return new(false, false, "No hay una instalación seleccionada.");

        string directory;
        try { directory = Path.GetFullPath(installation.GameDirectory); }
        catch (Exception) { return new(false, false, "La ruta de la instalación no es válida."); }

        if (!Directory.Exists(directory))
            return new(false, false, "La carpeta seleccionada ya no existe.");
        if (!discoveryService.IsMinecraftDirectory(directory))
            return new(false, false, "La carpeta no contiene una estructura reconocible de Minecraft Java.");

        string versionsDirectory = Path.Combine(directory, "versions");
        if (!Directory.Exists(versionsDirectory))
            return new(true, false, "Carpeta reconocida, pero falta la carpeta de versiones de Minecraft.");
        if (!ContainsValidVersionMetadata(versionsDirectory))
            return new(true, false, "Carpeta reconocida, pero no se encontró ningún perfil de Minecraft válido.");

        if (selectedServer is null)
            return new(true, false, "Instalación reconocida y perfiles detectados. Selecciona un servidor para comprobar sus requisitos.");
        if (selectedServer.LaunchProfile is null)
            return new(true, false, $"Minecraft está instalado, pero {selectedServer.Name} todavía no tiene versión y loader confirmados.");

        ServerLaunchProfile profile = selectedServer.LaunchProfile;
        if (!Enum.IsDefined(profile.Loader) ||
            !SafeProfileId.IsMatch(profile.MinecraftVersion) ||
            !SafeProfileId.IsMatch(profile.InstalledProfileId))
            return new(true, false, "La versión, el loader o el identificador del perfil requerido no son válidos.");
        if (profile.Loader == MinecraftLoader.Vanilla)
        {
            if (!string.IsNullOrWhiteSpace(profile.LoaderVersion) ||
                !string.Equals(profile.InstalledProfileId, profile.MinecraftVersion, StringComparison.Ordinal))
                return new(true, false, "El perfil Vanilla no coincide con la versión requerida.");
        }
        else if (string.IsNullOrWhiteSpace(profile.LoaderVersion) || !SafeProfileId.IsMatch(profile.LoaderVersion))
            return new(true, false, "La versión del loader no está configurada correctamente.");

        string profileDirectory = Path.GetFullPath(Path.Combine(versionsDirectory, profile.InstalledProfileId));
        string prefix = Path.GetFullPath(versionsDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!profileDirectory.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return new(true, false, "La ruta del perfil requerido no es segura.");

        string profileJson = Path.Combine(profileDirectory, $"{profile.InstalledProfileId}.json");
        if (!File.Exists(profileJson))
            return new(true, false, $"Minecraft está instalado, pero falta el perfil {profile.InstalledProfileId} requerido por {selectedServer.Name}.");

        string? error = MinecraftProfileValidator.GetError(profileJson, directory, profile);
        return error is null
            ? new(true, true, $"Perfil de {selectedServer.Name} encontrado y metadatos correctos. Aún no se han comprobado todos los archivos ni el inicio real del juego.")
            : new(true, false, $"El perfil de {selectedServer.Name} está incompleto: {error}");
    }

    private static bool ContainsValidVersionMetadata(string versionsDirectory)
    {
        try
        {
            foreach (string profileDirectory in Directory.EnumerateDirectories(versionsDirectory))
            {
                string id = Path.GetFileName(profileDirectory);
                if (!SafeProfileId.IsMatch(id)) continue;
                string path = Path.Combine(profileDirectory, $"{id}.json");
                if (!File.Exists(path)) continue;
                try
                {
                    using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
                    JsonElement root = document.RootElement;
                    if (root.ValueKind == JsonValueKind.Object &&
                        string.Equals(ReadString(root, "id"), id, StringComparison.Ordinal) &&
                        !string.IsNullOrWhiteSpace(ReadString(root, "mainClass")) &&
                        root.TryGetProperty("libraries", out JsonElement libraries) &&
                        libraries.ValueKind == JsonValueKind.Array)
                        return true;
                }
                catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
                {
                    // A damaged profile must not hide other valid profiles in the same installation.
                }
            }
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return false;
        }
        return false;
    }

    private static string? ReadString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out JsonElement value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
