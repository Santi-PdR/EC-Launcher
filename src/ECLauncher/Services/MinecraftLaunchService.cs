using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft.Sessions;
using ECLauncher.Models;

namespace ECLauncher.Services;

public enum LaunchSessionKind
{
    Microsoft,
    OfflineLocal
}

public sealed record MinecraftLaunchRequest(
    ServerInfo Server,
    MinecraftInstallation Installation,
    MSession Session,
    LaunchSessionKind SessionKind,
    JEGameAccount? MicrosoftAccount,
    int MaximumRamMb);

public sealed class LaunchBlockedException(string message) : InvalidOperationException(message);

/// <summary>
/// The only application-level path for preparing a Minecraft process.
/// Enforces server authentication policy before delegating to CmlLib.
/// </summary>
public sealed class MinecraftLaunchService(MinecraftInstallationService installationService)
{
    private static readonly Regex SafeVersionId = new(
        @"^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);
    public async Task<Process> PrepareGameProcessAsync(
        MinecraftLaunchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Server);
        ArgumentNullException.ThrowIfNull(request.Installation);
        ArgumentNullException.ThrowIfNull(request.Session);

        if (!request.Server.CanSelect || request.Server.IsSecret)
            throw new LaunchBlockedException("Este servidor todavía no se puede seleccionar.");

        if (!Enum.IsDefined(request.SessionKind))
            throw new LaunchBlockedException("El tipo de sesión no es válido.");

        if (string.IsNullOrWhiteSpace(request.Server.Host))
            throw new LaunchBlockedException("Este servidor todavía no tiene una dirección configurada.");

        if (request.SessionKind == LaunchSessionKind.OfflineLocal && request.MicrosoftAccount is not null)
            throw new LaunchBlockedException("La sesión local y la cuenta Microsoft no coinciden. Vuelve a conectar tu cuenta.");

        if (request.SessionKind == LaunchSessionKind.Microsoft)
        {
            if (request.MicrosoftAccount is null)
                throw new LaunchBlockedException("No hay una cuenta Microsoft válida asociada a esta sesión.");

            MSession accountSession = request.MicrosoftAccount.ToLauncherSession();
            bool hasCompleteAccountSession =
                !string.IsNullOrWhiteSpace(accountSession.Username) &&
                !string.IsNullOrWhiteSpace(accountSession.UUID) &&
                !string.IsNullOrWhiteSpace(accountSession.AccessToken);

            bool sessionMatchesAccount =
                string.Equals(request.Session.Username, accountSession.Username, StringComparison.Ordinal) &&
                string.Equals(request.Session.UUID, accountSession.UUID, StringComparison.Ordinal) &&
                string.Equals(request.Session.AccessToken, accountSession.AccessToken, StringComparison.Ordinal) &&
                string.Equals(request.Session.UserType, accountSession.UserType, StringComparison.Ordinal) &&
                string.Equals(request.Session.Xuid, accountSession.Xuid, StringComparison.Ordinal);

            if (!hasCompleteAccountSession || !sessionMatchesAccount)
                throw new LaunchBlockedException("La sesión de Minecraft no corresponde a la cuenta Microsoft seleccionada. Vuelve a iniciar sesión.");
        }

        if (request.Server.RequiresMicrosoftAuthentication &&
            request.SessionKind != LaunchSessionKind.Microsoft)
            throw new LaunchBlockedException("Este servidor requiere una cuenta Microsoft. El modo offline no permite entrar.");

        if (string.IsNullOrWhiteSpace(request.Installation.GameDirectory) ||
            !Directory.Exists(request.Installation.GameDirectory))
            throw new LaunchBlockedException("La carpeta de Minecraft seleccionada no existe.");

        ServerLaunchProfile? profile = request.Server.LaunchProfile;
        if (profile is null)
            throw new LaunchBlockedException("Este servidor todavía no tiene una versión y un loader configurados.");

        if (!Enum.IsDefined(profile.Loader))
            throw new LaunchBlockedException("El loader configurado para este servidor no es válido.");

        if (string.IsNullOrWhiteSpace(profile.MinecraftVersion) ||
            !SafeVersionId.IsMatch(profile.MinecraftVersion))
            throw new LaunchBlockedException("La versión de Minecraft configurada no tiene un formato válido.");

        if (profile.Loader == MinecraftLoader.Vanilla)
        {
            if (!string.IsNullOrWhiteSpace(profile.LoaderVersion) ||
                !string.Equals(profile.InstalledProfileId, profile.MinecraftVersion, StringComparison.Ordinal))
                throw new LaunchBlockedException("El perfil Vanilla de este servidor no coincide con su versión de Minecraft.");
        }
        else if (string.IsNullOrWhiteSpace(profile.LoaderVersion) ||
                 !SafeVersionId.IsMatch(profile.LoaderVersion))
        {
            throw new LaunchBlockedException("La versión del loader no está configurada o no tiene un formato válido.");
        }

        if (string.IsNullOrWhiteSpace(profile.InstalledProfileId) ||
            !SafeVersionId.IsMatch(profile.InstalledProfileId))
            throw new LaunchBlockedException("El identificador del perfil instalado no tiene un formato válido.");

        if (request.MaximumRamMb < 1024 || request.MaximumRamMb > 65536)
            throw new LaunchBlockedException("La memoria asignada debe estar entre 1024 MB y 65536 MB.");

        string fullDirectory = Path.GetFullPath(request.Installation.GameDirectory);
        string versionsDirectory = Path.GetFullPath(Path.Combine(fullDirectory, "versions"));
        string profileDirectory = Path.GetFullPath(Path.Combine(versionsDirectory, profile.InstalledProfileId));
        string expectedPrefix = versionsDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!profileDirectory.StartsWith(expectedPrefix, StringComparison.OrdinalIgnoreCase))
            throw new LaunchBlockedException("La ruta del perfil queda fuera de la carpeta de versiones.");

        string profileJson = Path.Combine(profileDirectory, $"{profile.InstalledProfileId}.json");
        if (!File.Exists(profileJson))
            throw new LaunchBlockedException($"El perfil {profile.InstalledProfileId} no está instalado en la carpeta seleccionada.");

        ValidateInstalledProfile(
            profileJson,
            fullDirectory,
            profile);

        try
        {
            return await installationService.BuildGameProcessAsync(
                fullDirectory,
                profile.InstalledProfileId,
                request.Session,
                request.MaximumRamMb,
                cancellationToken);
        }
        catch (FileNotFoundException exception)
        {
            throw new LaunchBlockedException($"No se encontró Java para esta versión. {exception.Message}");
        }
        catch (DirectoryNotFoundException exception)
        {
            throw new LaunchBlockedException($"La instalación está incompleta. {exception.Message}");
        }
    }

    private static void ValidateInstalledProfile(
        string profileJsonPath,
        string gameDirectory,
        ServerLaunchProfile profile)
    {
        try
        {
            using JsonDocument profileDocument = JsonDocument.Parse(File.ReadAllText(profileJsonPath));
            JsonElement profileRoot = profileDocument.RootElement;
            if (profileRoot.ValueKind != JsonValueKind.Object)
                throw new LaunchBlockedException("El archivo del perfil no contiene un objeto JSON válido.");

            string? profileId = ReadString(profileRoot, "id");
            string? mainClass = ReadString(profileRoot, "mainClass");
            if (!string.Equals(profileId, profile.InstalledProfileId, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(mainClass))
            {
                throw new LaunchBlockedException("El archivo del perfil no coincide con su identificador o no contiene una clase principal.");
            }

            if (!profileRoot.TryGetProperty("libraries", out JsonElement libraries) ||
                libraries.ValueKind != JsonValueKind.Array)
            {
                throw new LaunchBlockedException("El perfil no contiene una lista válida de bibliotecas.");
            }

            if (profile.Loader == MinecraftLoader.Vanilla)
            {
                if (!profileRoot.TryGetProperty("downloads", out JsonElement downloads) ||
                    downloads.ValueKind != JsonValueKind.Object ||
                    !downloads.TryGetProperty("client", out JsonElement client) ||
                    client.ValueKind != JsonValueKind.Object ||
                    string.IsNullOrWhiteSpace(ReadString(client, "url")))
                {
                    throw new LaunchBlockedException("El perfil Vanilla no contiene la descarga del cliente oficial.");
                }

                return;
            }

            string baseVersionJson = Path.Combine(
                gameDirectory,
                "versions",
                profile.MinecraftVersion,
                $"{profile.MinecraftVersion}.json");
            if (!File.Exists(baseVersionJson))
                throw new LaunchBlockedException($"Falta la versión base de Minecraft {profile.MinecraftVersion} para este loader.");

            using JsonDocument baseDocument = JsonDocument.Parse(File.ReadAllText(baseVersionJson));
            if (!string.Equals(
                    ReadString(baseDocument.RootElement, "id"),
                    profile.MinecraftVersion,
                    StringComparison.Ordinal))
            {
                throw new LaunchBlockedException("La versión base instalada no coincide con la versión de Minecraft requerida.");
            }

            if (!string.Equals(
                    ReadString(profileRoot, "inheritsFrom"),
                    profile.MinecraftVersion,
                    StringComparison.Ordinal))
            {
                throw new LaunchBlockedException("El perfil del loader no hereda de la versión de Minecraft requerida.");
            }

            string expectedLibraryPrefix = profile.Loader switch
            {
                MinecraftLoader.Forge => $"net.minecraftforge:fmlloader:{profile.MinecraftVersion}-{profile.LoaderVersion}",
                MinecraftLoader.Fabric => $"net.fabricmc:fabric-loader:{profile.LoaderVersion}",
                MinecraftLoader.NeoForge => $"net.neoforged:neoforge:{profile.LoaderVersion}",
                _ => throw new LaunchBlockedException("El loader configurado no tiene una validación compatible.")
            };

            bool hasExpectedLoader = libraries.EnumerateArray().Any(library =>
                string.Equals(
                    ReadString(library, "name"),
                    expectedLibraryPrefix,
                    StringComparison.Ordinal));
            if (!hasExpectedLoader)
                throw new LaunchBlockedException("El perfil instalado no contiene la biblioteca de la versión de loader solicitada.");
        }
        catch (JsonException exception)
        {
            throw new LaunchBlockedException($"El archivo del perfil está dañado o no es JSON válido. {exception.Message}");
        }
        catch (IOException exception)
        {
            throw new LaunchBlockedException($"No se pudo leer la configuración del perfil instalado. {exception.Message}");
        }
    }

    private static string? ReadString(JsonElement element, string propertyName)
    {
        return element.ValueKind == JsonValueKind.Object &&
               element.TryGetProperty(propertyName, out JsonElement value) &&
               value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }
}
