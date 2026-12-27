using System.IO;
using System.Net.Http;
using System.Text.Json;
using ECLauncher.Models;

namespace ECLauncher.Services;

/// <summary>
/// Downloads and validates the public manifest for one server.
/// </summary>
public sealed class ModpackManifestClient
{
    private const int MaximumManifestBytes = 5 * 1024 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = ModpackManifestJson.CreateOptions();
    private readonly HttpClient _httpClient;

    public ModpackManifestClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<ModpackManifest> FetchAsync(
        Uri manifestUri,
        string expectedServerId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(manifestUri);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedServerId);
        if (!manifestUri.IsAbsoluteUri || manifestUri.Scheme != Uri.UriSchemeHttps ||
            !string.IsNullOrEmpty(manifestUri.UserInfo))
            throw new InvalidDataException("La dirección del manifiesto debe ser HTTPS y no contener credenciales.");

        using HttpResponseMessage response = await _httpClient.GetAsync(
            manifestUri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        if (response.RequestMessage?.RequestUri is Uri finalUri && finalUri.Scheme != Uri.UriSchemeHttps)
            throw new InvalidDataException("La consulta del manifiesto fue redirigida fuera de HTTPS.");
        if (response.Content.Headers.ContentLength is long length && length > MaximumManifestBytes)
            throw new InvalidDataException("El manifiesto supera el tamaño máximo permitido.");

        await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var memory = new MemoryStream();
        byte[] buffer = new byte[32 * 1024];
        while (true)
        {
            int read = await input.ReadAsync(buffer.AsMemory(), cancellationToken);
            if (read == 0)
                break;
            if (memory.Length + read > MaximumManifestBytes)
                throw new InvalidDataException("El manifiesto supera el tamaño máximo permitido.");
            await memory.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
        }

        ModpackManifest? manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<ModpackManifest>(memory.ToArray(), JsonOptions);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("El servidor devolvió un manifiesto JSON no válido.", exception);
        }

        if (manifest is null)
            throw new InvalidDataException("El servidor devolvió un manifiesto vacío.");
        ModpackManifestValidator.Validate(manifest, expectedServerId);
        return manifest;
    }
}
