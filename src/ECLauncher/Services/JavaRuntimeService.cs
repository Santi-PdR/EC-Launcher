using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class JavaRuntimeService
{
    private static readonly Regex VersionPattern = new(
        @"version\s+""(?<version>[^""]+)""",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public async Task<JavaRuntimeInfo> ValidateAsync(
        string javaPath,
        int? requiredMajorVersion = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(javaPath))
            throw new ArgumentException("No se indicó la ruta de Java.", nameof(javaPath));

        string executablePath = Path.GetFullPath(javaPath);
        if (string.Equals(Path.GetFileName(executablePath), "javaw.exe", StringComparison.OrdinalIgnoreCase))
            executablePath = Path.Combine(Path.GetDirectoryName(executablePath)!, "java.exe");

        if (!File.Exists(executablePath))
            throw new FileNotFoundException("No se encontró el ejecutable de consola de Java para comprobar su versión.", executablePath);

        cancellationToken.ThrowIfCancellationRequested();

        using var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = executablePath,
                Arguments = "-version",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            }
        };

        if (!process.Start())
            throw new InvalidOperationException("Windows no pudo iniciar Java para comprobarlo.");

        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
        Task<string> standardError = process.StandardError.ReadToEndAsync();
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(15));

        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // The process exited between the check and Kill.
            }

            if (cancellationToken.IsCancellationRequested)
                throw;

            throw new TimeoutException("Java tardó demasiado en responder a la comprobación de versión.");
        }

        string output = await standardOutput;
        string error = await standardError;
        string versionText = string.IsNullOrWhiteSpace(error) ? output : error;

        if (process.ExitCode != 0)
            throw new InvalidOperationException(
                $"Java se encontró, pero no pudo ejecutarse. Código {process.ExitCode}: {versionText.Trim()}");

        Match match = VersionPattern.Match(versionText);
        if (!match.Success)
            throw new InvalidOperationException(
                $"Java respondió, pero no se pudo identificar su versión: {versionText.Trim()}");

        string[] components = match.Groups["version"].Value.Split('.');
        if (!int.TryParse(components[0], out int major))
            throw new InvalidOperationException("No se pudo interpretar la versión de Java.");
        if (major == 1 && components.Length > 1 && int.TryParse(components[1], out int legacyMajor))
            major = legacyMajor;

        if (requiredMajorVersion.HasValue && major != requiredMajorVersion.Value)
            throw new InvalidOperationException(
                $"Minecraft requiere Java {requiredMajorVersion.Value}, pero la instalación seleccionada es Java {major}.");

        return new JavaRuntimeInfo(executablePath, versionText.Trim(), major, requiredMajorVersion);
    }
}
