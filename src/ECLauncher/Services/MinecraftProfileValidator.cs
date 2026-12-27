using System.IO;
using System.Text.Json;
using ECLauncher.Models;

namespace ECLauncher.Services;

internal static class MinecraftProfileValidator
{
    public static string? GetError(string profileJsonPath, string gameDirectory, ServerLaunchProfile profile)
    {
        try
        {
            using JsonDocument profileDocument = JsonDocument.Parse(File.ReadAllText(profileJsonPath));
            JsonElement root = profileDocument.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return "El archivo del perfil no contiene un objeto JSON válido.";

            if (!string.Equals(ReadString(root, "id"), profile.InstalledProfileId, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(ReadString(root, "mainClass")))
                return "El archivo del perfil no coincide con su identificador o no contiene una clase principal.";

            if (!root.TryGetProperty("libraries", out JsonElement libraries) ||
                libraries.ValueKind != JsonValueKind.Array)
                return "El perfil no contiene una lista válida de bibliotecas.";

            if (profile.Loader == MinecraftLoader.Vanilla)
            {
                if (!root.TryGetProperty("downloads", out JsonElement downloads) ||
                    downloads.ValueKind != JsonValueKind.Object ||
                    !downloads.TryGetProperty("client", out JsonElement client) ||
                    client.ValueKind != JsonValueKind.Object ||
                    string.IsNullOrWhiteSpace(ReadString(client, "url")))
                    return "El perfil Vanilla no contiene la descarga del cliente oficial.";
                return null;
            }

            string baseJson = Path.Combine(gameDirectory, "versions", profile.MinecraftVersion, $"{profile.MinecraftVersion}.json");
            if (!File.Exists(baseJson))
                return $"Falta la versión base de Minecraft {profile.MinecraftVersion} para este loader.";

            using JsonDocument baseDocument = JsonDocument.Parse(File.ReadAllText(baseJson));
            if (baseDocument.RootElement.ValueKind != JsonValueKind.Object ||
                !string.Equals(ReadString(baseDocument.RootElement, "id"), profile.MinecraftVersion, StringComparison.Ordinal))
                return "La versión base instalada no coincide con la versión de Minecraft requerida.";

            if (!string.Equals(ReadString(root, "inheritsFrom"), profile.MinecraftVersion, StringComparison.Ordinal))
                return "El perfil del loader no hereda de la versión de Minecraft requerida.";

            if (profile.Loader == MinecraftLoader.NeoForge)
            {
                string expectedProfileId = $"neoforge-{profile.LoaderVersion}";
                if (!string.Equals(profile.InstalledProfileId, expectedProfileId, StringComparison.Ordinal))
                    return "El identificador del perfil NeoForge no coincide con la versión solicitada.";

                bool hasNeoForgeLoaderLibrary = libraries.EnumerateArray().Any(item =>
                    ReadString(item, "name")?.StartsWith(
                        "net.neoforged.fancymodloader:loader:", StringComparison.Ordinal) == true);
                if (!hasNeoForgeLoaderLibrary)
                    return "El perfil no contiene la biblioteca principal del cargador NeoForge.";
                return null;
            }

            string expectedLibrary = profile.Loader switch
            {
                MinecraftLoader.Forge => $"net.minecraftforge:fmlloader:{profile.MinecraftVersion}-{profile.LoaderVersion}",
                MinecraftLoader.Fabric => $"net.fabricmc:fabric-loader:{profile.LoaderVersion}",
                _ => string.Empty
            };
            if (string.IsNullOrEmpty(expectedLibrary) ||
                !libraries.EnumerateArray().Any(item => string.Equals(ReadString(item, "name"), expectedLibrary, StringComparison.Ordinal)))
                return "El perfil instalado no contiene la biblioteca de la versión de loader solicitada.";
            return null;
        }
        catch (JsonException)
        {
            return "El archivo del perfil está dañado o no es JSON válido.";
        }
        catch (IOException)
        {
            return "No se pudo leer la configuración del perfil instalado.";
        }
        catch (UnauthorizedAccessException)
        {
            return "Windows no permitió leer la configuración del perfil instalado.";
        }
    }

    private static string? ReadString(JsonElement element, string name) =>
        element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out JsonElement value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
