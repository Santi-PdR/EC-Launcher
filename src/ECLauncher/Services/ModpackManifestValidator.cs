using System.IO;
using System.Text.RegularExpressions;
using ECLauncher.Models;

namespace ECLauncher.Services;

public static class ModpackManifestValidator
{
    private static readonly Regex SafeServerId = new(
        @"^[a-z0-9][a-z0-9-]{0,31}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex SafeSha256 = new(
        @"^[A-Fa-f0-9]{64}$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public static void Validate(ModpackManifest manifest, string? expectedServerId = null)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        if (manifest.SchemaVersion != 1)
            throw new InvalidDataException($"La versión del manifiesto no es compatible: {manifest.SchemaVersion}.");
        if (string.IsNullOrWhiteSpace(manifest.ServerId) || !SafeServerId.IsMatch(manifest.ServerId))
            throw new InvalidDataException("El identificador del servidor no es válido.");
        if (expectedServerId is not null &&
            !string.Equals(manifest.ServerId, expectedServerId, StringComparison.Ordinal))
            throw new InvalidDataException("El manifiesto pertenece a otro servidor.");
        if (string.IsNullOrWhiteSpace(manifest.Version) || manifest.Version.Length > 64 ||
            manifest.Version.Any(char.IsControl))
            throw new InvalidDataException("La versión del modpack no es válida.");
        if (manifest.PublishedAt == default)
            throw new InvalidDataException("El manifiesto no contiene una fecha de publicación válida.");
        if (manifest.Changelog?.Length > 4000)
            throw new InvalidDataException("Las notas de versión superan el límite permitido.");
        if (manifest.Files is null)
            throw new InvalidDataException("El manifiesto no contiene una lista de archivos.");

        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (ModpackFileEntry file in manifest.Files)
        {
            ValidateRelativePath(file.Path);
            if (!paths.Add(file.Path))
                throw new InvalidDataException($"El manifiesto contiene una ruta duplicada: {file.Path}.");
            if (file.Size < 0 || file.Size > 2L * 1024 * 1024 * 1024)
                throw new InvalidDataException($"El tamaño no es válido para {file.Path}.");
            if (!SafeSha256.IsMatch(file.Sha256 ?? string.Empty))
                throw new InvalidDataException($"El SHA-256 no es válido para {file.Path}.");
            if (!Uri.TryCreate(file.DownloadUrl, UriKind.Absolute, out Uri? uri) ||
                uri.Scheme != Uri.UriSchemeHttps || !string.IsNullOrEmpty(uri.UserInfo))
                throw new InvalidDataException($"La dirección de descarga debe ser HTTPS y no contener credenciales: {file.Path}.");
            if (!Enum.IsDefined(file.ConflictPolicy))
                throw new InvalidDataException($"La política de conflicto no es válida para {file.Path}.");
        }
    }

    public static void ValidateRelativePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new InvalidDataException("El manifiesto contiene una ruta relativa no válida.");

        string relativePath = path;
        if (relativePath.Length > 240 ||
            !string.Equals(relativePath, relativePath.Trim(), StringComparison.Ordinal) ||
            relativePath.StartsWith('/') || relativePath.Contains('\\') || Path.IsPathRooted(relativePath) ||
            relativePath.Any(char.IsControl) || relativePath.Contains(':') ||
            relativePath.IndexOfAny(['<', '>', '"', '|', '?', '*']) >= 0)
            throw new InvalidDataException("El manifiesto contiene una ruta relativa no válida.");

        string[] segments = relativePath.Split('/');
        if (segments[0].Equals(".ec-launcher", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("La ruta está reservada para los datos internos del launcher.");
        if (segments.Any(segment => segment.Length == 0 || segment is "." or ".." ||
                                     segment.EndsWith(' ') || segment.EndsWith('.')))
            throw new InvalidDataException($"La ruta contiene un segmento no permitido: {relativePath}.");

        foreach (string segment in segments)
        {
            string deviceName = segment.Split('.')[0];
            if (deviceName.Equals("CON", StringComparison.OrdinalIgnoreCase) ||
                deviceName.Equals("PRN", StringComparison.OrdinalIgnoreCase) ||
                deviceName.Equals("AUX", StringComparison.OrdinalIgnoreCase) ||
                deviceName.Equals("NUL", StringComparison.OrdinalIgnoreCase) ||
                Regex.IsMatch(deviceName, @"^(COM|LPT)[1-9]$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                throw new InvalidDataException($"La ruta utiliza un nombre reservado de Windows: {relativePath}.");
        }
    }
}
