using System.Text.Json;
using System.Text.Json.Serialization;

namespace ECLauncher.Models;

/// <summary>
/// Shared wire format for the launcher and the owner publisher.
/// Property names are camelCase and conflict policies are stable string values.
/// </summary>
public static class ModpackManifestJson
{
    public static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };
        options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
        return options;
    }
}
