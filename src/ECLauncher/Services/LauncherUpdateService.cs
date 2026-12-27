using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed record LauncherReleaseInfo(
    Version Version,
    string TagName,
    string Name,
    string Notes,
    Uri ReleasePage,
    DateTimeOffset? PublishedAt,
    bool HasWindowsPackage);

public sealed class LauncherUpdateService
{
    private const string LatestReleaseUrl = "https://api.github.com/repos/Santi-PdR/EC-Launcher/releases/latest";
    private const int MaximumReleaseJsonBytes = 1024 * 1024;
    private readonly HttpClient _httpClient;

    public static Version CurrentVersion =>
        typeof(LauncherUpdateService).Assembly.GetName().Version is Version version
            ? new Version(version.Major, version.Minor, Math.Max(0, version.Build))
            : new Version(0, 1, 0);

    public LauncherUpdateService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    public async Task<LauncherReleaseInfo?> GetLatestStableReleaseAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseUrl);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("EternalCraftLauncher", CurrentVersion.ToString(3)));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length > MaximumReleaseJsonBytes)
            throw new InvalidDataException("La respuesta de GitHub supera el tamaño permitido.");
        byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        if (bytes.Length > MaximumReleaseJsonBytes)
            throw new InvalidDataException("La respuesta de GitHub supera el tamaño permitido.");
        return ParseLatestRelease(System.Text.Encoding.UTF8.GetString(bytes));
    }

    public static LauncherReleaseInfo? ParseLatestRelease(string json)
    {
        using JsonDocument document = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 16 });
        JsonElement root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || GetBoolean(root, "draft") || GetBoolean(root, "prerelease"))
            return null;
        string? tag = GetString(root, "tag_name");
        if (string.IsNullOrWhiteSpace(tag))
            return null;
        string versionText = tag.StartsWith('v') || tag.StartsWith('V') ? tag[1..] : tag;
        if (!Version.TryParse(versionText, out Version? parsed) || parsed.Build < 0)
            return null;
        string? releaseUrl = GetString(root, "html_url");
        if (!Uri.TryCreate(releaseUrl, UriKind.Absolute, out Uri? uri) ||
            uri.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase) ||
            !uri.AbsolutePath.StartsWith("/Santi-PdR/EC-Launcher/releases/tag/", StringComparison.OrdinalIgnoreCase))
            return null;
        string? notes = GetString(root, "body");
        if (notes?.Length > 20000) notes = notes[..20000];
        bool hasPackage = false;
        if (root.TryGetProperty("assets", out JsonElement assets) && assets.ValueKind == JsonValueKind.Array)
            foreach (JsonElement asset in assets.EnumerateArray())
                if (string.Equals(GetString(asset, "name"), "EternalCraftLauncher-win-x64.zip", StringComparison.Ordinal))
                { hasPackage = true; break; }
        DateTimeOffset? published = DateTimeOffset.TryParse(GetString(root, "published_at"), out DateTimeOffset date) ? date : null;
        var version = new Version(parsed.Major, parsed.Minor, parsed.Build);
        return new LauncherReleaseInfo(version, tag, GetString(root, "name") is { Length: > 0 } name ? name : tag,
            notes ?? string.Empty, uri, published, hasPackage);
    }

    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static bool GetBoolean(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.True;
}