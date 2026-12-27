using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed record LauncherReleaseInfo(
    Version Version,
    string TagName,
    string Name,
    string Notes,
    Uri ReleasePage,
    DateTimeOffset? PublishedAt,
    Uri? PackageDownloadUrl,
    Uri? ChecksumDownloadUrl)
{
    public bool HasWindowsPackage => PackageDownloadUrl is not null && ChecksumDownloadUrl is not null;
}

public sealed class LauncherUpdateService
{
    private const string LatestReleaseUrl = "https://api.github.com/repos/Santi-PdR/EC-Launcher/releases/latest";
    private const int MaximumReleaseJsonBytes = 1024 * 1024;
    private const long MaximumPackageBytes = 500L * 1024 * 1024;
    private const long MaximumExpandedBytes = 1024L * 1024 * 1024;
    private const long MaximumEntryBytes = 250L * 1024 * 1024;
    private const int MaximumArchiveEntries = 10000;
    private readonly HttpClient _httpClient;
    private readonly string _updateRoot;

    public static Version CurrentVersion =>
        typeof(LauncherUpdateService).Assembly.GetName().Version is Version version
            ? new Version(version.Major, version.Minor, Math.Max(0, version.Build))
            : new Version(0, 1, 0);

    public LauncherUpdateService(HttpClient? httpClient = null, string? updateRootOverride = null)
    {
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _updateRoot = Path.GetFullPath(updateRootOverride ??
            Path.Combine(localAppData, "EternalCraft", "Updates"));
    }

    public async Task<LauncherReleaseInfo?> GetLatestStableReleaseAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LatestReleaseUrl);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("EternalCraftLauncher", CurrentVersion.ToString(3)));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        using HttpResponseMessage response = await _httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length > MaximumReleaseJsonBytes)
            throw new InvalidDataException("La respuesta de GitHub supera el tamaño permitido.");
        byte[] bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        if (bytes.Length > MaximumReleaseJsonBytes)
            throw new InvalidDataException("La respuesta de GitHub supera el tamaño permitido.");
        return ParseLatestRelease(Encoding.UTF8.GetString(bytes));
    }

    public async Task<string> DownloadAndStageAsync(
        LauncherReleaseInfo release,
        IProgress<long>? downloadProgress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(release);
        if (release.Version <= CurrentVersion || !release.HasWindowsPackage ||
            release.PackageDownloadUrl is null || release.ChecksumDownloadUrl is null)
            throw new InvalidOperationException("La publicación no contiene una actualización Windows válida.");

        Directory.CreateDirectory(_updateRoot);
        string stagingRoot = Path.Combine(_updateRoot, "staged");
        Directory.CreateDirectory(stagingRoot);
        string stageDirectory = Path.Combine(stagingRoot, release.Version.ToString(3));
        if (Directory.Exists(stageDirectory))
            Directory.Delete(stageDirectory, recursive: true);

        string packagePath = Path.Combine(_updateRoot, $"launcher-{Guid.NewGuid():N}.zip");
        string checksumPath = Path.Combine(_updateRoot, $"launcher-{Guid.NewGuid():N}.sha256");
        bool extracted = false;
        try
        {
            await DownloadToFileAsync(release.PackageDownloadUrl, packagePath, MaximumPackageBytes,
                downloadProgress, cancellationToken).ConfigureAwait(false);
            await DownloadToFileAsync(release.ChecksumDownloadUrl, checksumPath, 4096,
                null, cancellationToken).ConfigureAwait(false);

            string checksumText = await File.ReadAllTextAsync(checksumPath, cancellationToken).ConfigureAwait(false);
            Match checksumMatch = Regex.Match(checksumText, @"\b[0-9a-fA-F]{64}\b");
            if (!checksumMatch.Success)
                throw new InvalidDataException("El archivo SHA-256 de la publicación no contiene un hash válido.");

            await using (var packageStream = new FileStream(packagePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                byte[] actualHash = await SHA256.HashDataAsync(packageStream, cancellationToken).ConfigureAwait(false);
                string actualHex = Convert.ToHexString(actualHash);
                if (!CryptographicOperations.FixedTimeEquals(
                        Encoding.ASCII.GetBytes(actualHex.ToUpperInvariant()),
                        Encoding.ASCII.GetBytes(checksumMatch.Value.ToUpperInvariant())))
                    throw new InvalidDataException("El SHA-256 del paquete no coincide con la publicación.");
            }

            Directory.CreateDirectory(stageDirectory);
            ExtractArchiveSafely(packagePath, stageDirectory, cancellationToken);
            if (!File.Exists(Path.Combine(stageDirectory, "ECLauncher.exe")))
                throw new InvalidDataException("El paquete no contiene ECLauncher.exe en la carpeta principal.");
            extracted = true;
            return stageDirectory;
        }
        finally
        {
            TryDeleteFile(packagePath);
            TryDeleteFile(checksumPath);
            if (!extracted && Directory.Exists(stageDirectory))
                Directory.Delete(stageDirectory, recursive: true);
        }
    }

    public void ScheduleApplyOnExit(string stagedDirectory, string installDirectory, int processId)
    {
        string stage = Path.GetFullPath(stagedDirectory);
        string install = Path.GetFullPath(installDirectory);
        string updateRoot = Path.GetFullPath(_updateRoot);
        string rootPrefix = updateRoot.EndsWith(Path.DirectorySeparatorChar)
            ? updateRoot : updateRoot + Path.DirectorySeparatorChar;
        if (!stage.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(Path.Combine(stage, "ECLauncher.exe")))
            throw new InvalidOperationException("La carpeta preparada no pertenece a las actualizaciones verificadas.");
        if (!Directory.Exists(install) || !File.Exists(Path.Combine(install, "ECLauncher.exe")))
            throw new InvalidOperationException("No se encontró el launcher instalado en esta carpeta.");

        string probe = Path.Combine(install, $".ec-update-write-test-{Guid.NewGuid():N}");
        try
        {
            using (File.Create(probe)) { }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new UnauthorizedAccessException(
                "Windows no permite actualizar esta carpeta. Extrae el launcher en una carpeta donde tu usuario pueda escribir.", exception);
        }
        finally { TryDeleteFile(probe); }

        string backupDirectory = Path.Combine(_updateRoot, "rollback",
            DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fff"));
        string scriptPath = Path.Combine(_updateRoot, "apply-launcher-update.ps1");
        Directory.CreateDirectory(_updateRoot);
        File.WriteAllText(scriptPath, ApplyUpdateScript, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        var startInfo = new ProcessStartInfo("powershell.exe")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden
        };
        startInfo.ArgumentList.Add("-NoProfile");
        startInfo.ArgumentList.Add("-ExecutionPolicy");
        startInfo.ArgumentList.Add("Bypass");
        startInfo.ArgumentList.Add("-File");
        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add("-ProcessId");
        startInfo.ArgumentList.Add(processId.ToString(System.Globalization.CultureInfo.InvariantCulture));
        startInfo.ArgumentList.Add("-InstallDirectory");
        startInfo.ArgumentList.Add(install);
        startInfo.ArgumentList.Add("-StagedDirectory");
        startInfo.ArgumentList.Add(stage);
        startInfo.ArgumentList.Add("-BackupDirectory");
        startInfo.ArgumentList.Add(backupDirectory);
        startInfo.ArgumentList.Add("-ExecutableName");
        startInfo.ArgumentList.Add("ECLauncher.exe");

        if (Process.Start(startInfo) is null)
            throw new InvalidOperationException("No se pudo iniciar el proceso que aplicará la actualización.");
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
        if (!Uri.TryCreate(releaseUrl, UriKind.Absolute, out Uri? releasePage) ||
            releasePage.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(releasePage.Host, "github.com", StringComparison.OrdinalIgnoreCase) ||
            !releasePage.AbsolutePath.StartsWith("/Santi-PdR/EC-Launcher/releases/tag/", StringComparison.OrdinalIgnoreCase))
            return null;

        Uri? packageUrl = null;
        Uri? checksumUrl = null;
        if (root.TryGetProperty("assets", out JsonElement assets) && assets.ValueKind == JsonValueKind.Array)
        {
            foreach (JsonElement asset in assets.EnumerateArray())
            {
                string? assetName = GetString(asset, "name");
                string? downloadUrl = GetString(asset, "browser_download_url");
                if (!Uri.TryCreate(downloadUrl, UriKind.Absolute, out Uri? assetUri) ||
                    !IsAllowedReleaseAsset(assetUri, tag))
                    continue;
                if (string.Equals(assetName, "EternalCraftLauncher-win-x64.zip", StringComparison.Ordinal))
                    packageUrl = assetUri;
                else if (string.Equals(assetName, "EternalCraftLauncher-win-x64.zip.sha256", StringComparison.Ordinal))
                    checksumUrl = assetUri;
            }
        }

        string? notes = GetString(root, "body");
        if (notes?.Length > 20000) notes = notes[..20000];
        DateTimeOffset? published = DateTimeOffset.TryParse(GetString(root, "published_at"), out DateTimeOffset date) ? date : null;
        var version = new Version(parsed.Major, parsed.Minor, parsed.Build);
        return new LauncherReleaseInfo(version, tag,
            GetString(root, "name") is { Length: > 0 } name ? name : tag,
            notes ?? string.Empty, releasePage, published, packageUrl, checksumUrl);
    }

    private async Task DownloadToFileAsync(
        Uri uri, string destination, long maximumBytes, IProgress<long>? progress, CancellationToken cancellationToken)
    {
        if (!IsAllowedReleaseAsset(uri, expectedTag: null))
            throw new InvalidDataException("La descarga no apunta a un asset HTTPS permitido de GitHub Releases.");
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue("EternalCraftLauncher", CurrentVersion.ToString(3)));
        using HttpResponseMessage response = await _httpClient.SendAsync(
            request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        if (response.Content.Headers.ContentLength is long length && length > maximumBytes)
            throw new InvalidDataException("El archivo de actualización supera el tamaño permitido.");

        await using Stream input = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None,
            128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
        byte[] buffer = new byte[128 * 1024];
        long total = 0;
        while (true)
        {
            int read = await input.ReadAsync(buffer.AsMemory(), cancellationToken).ConfigureAwait(false);
            if (read == 0) break;
            total += read;
            if (total > maximumBytes)
                throw new InvalidDataException("El archivo de actualización supera el tamaño permitido.");
            await output.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
            progress?.Report(total);
        }
        if (total == 0)
            throw new InvalidDataException("GitHub devolvió un archivo de actualización vacío.");
    }

    private static void ExtractArchiveSafely(string archivePath, string destinationDirectory, CancellationToken cancellationToken)
    {
        string root = Path.GetFullPath(destinationDirectory);
        string rootPrefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        using ZipArchive archive = ZipFile.OpenRead(archivePath);
        if (archive.Entries.Count == 0 || archive.Entries.Count > MaximumArchiveEntries)
            throw new InvalidDataException("El paquete contiene una cantidad de archivos no permitida.");

        long expandedTotal = 0;
        foreach (ZipArchiveEntry entry in archive.Entries)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string normalized = entry.FullName.Replace('\\', '/');
            if (string.IsNullOrWhiteSpace(normalized) || normalized.StartsWith('/') ||
                Path.IsPathRooted(normalized) || normalized.Contains(':') || normalized.Contains('\0'))
                throw new InvalidDataException("El paquete contiene una ruta de archivo no segura.");

            string[] segments = normalized.TrimEnd('/').Split('/');
            if (segments.Any(segment => segment is "" or "." or ".."))
                throw new InvalidDataException("El paquete contiene una ruta que intenta salir de su carpeta.");
            int unixFileType = (entry.ExternalAttributes >> 16) & 0xF000;
            if (unixFileType == 0xA000)
                throw new InvalidDataException("El paquete contiene un enlace simbólico no permitido.");

            string relativePath = normalized.Replace('/', Path.DirectorySeparatorChar);
            string outputPath = Path.GetFullPath(Path.Combine(root, relativePath));
            if (!outputPath.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("El paquete contiene una ruta fuera de su carpeta.");

            if (entry.Name.Length == 0)
            {
                Directory.CreateDirectory(outputPath);
                continue;
            }
            if (entry.Length < 0 || entry.Length > MaximumEntryBytes)
                throw new InvalidDataException("Un archivo del paquete supera el tamaño permitido.");
            expandedTotal += entry.Length;
            if (expandedTotal > MaximumExpandedBytes)
                throw new InvalidDataException("El contenido extraído supera el tamaño permitido.");

            string? parent = Path.GetDirectoryName(outputPath);
            if (parent is not null) Directory.CreateDirectory(parent);
            using Stream input = entry.Open();
            using var output = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            byte[] buffer = new byte[64 * 1024];
            long written = 0;
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                int read = input.Read(buffer, 0, buffer.Length);
                if (read == 0) break;
                written += read;
                if (written > entry.Length || written > MaximumEntryBytes)
                    throw new InvalidDataException("Un archivo extraído no coincide con su tamaño declarado.");
                output.Write(buffer, 0, read);
            }
            if (written != entry.Length)
                throw new InvalidDataException("Un archivo extraído está incompleto.");
        }
    }

    private static bool IsAllowedReleaseAsset(Uri uri, string? expectedTag)
    {
        if (uri.Scheme != Uri.UriSchemeHttps ||
            !string.Equals(uri.Host, "github.com", StringComparison.OrdinalIgnoreCase))
            return false;
        string prefix = "/Santi-PdR/EC-Launcher/releases/download/";
        if (!uri.AbsolutePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            return false;
        if (expectedTag is null) return true;
        return uri.AbsolutePath.StartsWith(prefix + expectedTag + "/", StringComparison.OrdinalIgnoreCase);
    }

    private static string? GetString(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static bool GetBoolean(JsonElement element, string name) =>
        element.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.True;

    private static void TryDeleteFile(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private const string ApplyUpdateScript = """
param(
    [Parameter(Mandatory=$true)][int]$ProcessId,
    [Parameter(Mandatory=$true)][string]$InstallDirectory,
    [Parameter(Mandatory=$true)][string]$StagedDirectory,
    [Parameter(Mandatory=$true)][string]$BackupDirectory,
    [Parameter(Mandatory=$true)][string]$ExecutableName
)
$ErrorActionPreference = 'Stop'
$deadline = (Get-Date).AddSeconds(90)
while (Get-Process -Id $ProcessId -ErrorAction SilentlyContinue) {
    if ((Get-Date) -gt $deadline) { throw 'El launcher no se cerró a tiempo.' }
    Start-Sleep -Milliseconds 300
}
$executable = Join-Path $InstallDirectory $ExecutableName
if (!(Test-Path -LiteralPath $StagedDirectory -PathType Container)) { throw 'No existe la actualización preparada.' }
if (!(Test-Path -LiteralPath $InstallDirectory -PathType Container)) { throw 'No existe la carpeta de instalación.' }
$backupComplete = $false
New-Item -ItemType Directory -Path $BackupDirectory -Force | Out-Null
try {
    Get-ChildItem -LiteralPath $InstallDirectory -Force | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $BackupDirectory -Recurse -Force
    }
    $backupComplete = $true
    Get-ChildItem -LiteralPath $StagedDirectory -Force | Sort-Object Name | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $InstallDirectory -Recurse -Force
    }
    if (!(Test-Path -LiteralPath $executable -PathType Leaf)) { throw 'No se encontró el ejecutable después de actualizar.' }
    Start-Process -FilePath $executable
    'updated' | Set-Content -LiteralPath (Join-Path $BackupDirectory 'update-result.txt') -Encoding ascii
}
catch {
    $restored = !$backupComplete
    if ($backupComplete) {
        try {
            Get-ChildItem -LiteralPath $InstallDirectory -Force | ForEach-Object {
                Remove-Item -LiteralPath $_.FullName -Recurse -Force
            }
            Get-ChildItem -LiteralPath $BackupDirectory -Force | ForEach-Object {
                Copy-Item -LiteralPath $_.FullName -Destination $InstallDirectory -Recurse -Force
            }
            $restored = $true
        }
        catch {
            $_ | Out-File -LiteralPath (Join-Path $BackupDirectory 'restore-error.txt') -Encoding utf8
        }
    }
    if ($restored -and (Test-Path -LiteralPath $executable -PathType Leaf)) {
        Start-Process -FilePath $executable
        'rolled-back' | Set-Content -LiteralPath (Join-Path $BackupDirectory 'update-result.txt') -Encoding ascii
    }
    else {
        'restore-failed' | Set-Content -LiteralPath (Join-Path $BackupDirectory 'update-result.txt') -Encoding ascii
    }
    exit 1
}
""";
}