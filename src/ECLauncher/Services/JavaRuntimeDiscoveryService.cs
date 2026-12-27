using System.IO;
using ECLauncher.Models;

namespace ECLauncher.Services;

public sealed class JavaRuntimeDiscoveryService
{
    public IReadOnlyList<JavaRuntimeCandidate> Discover(
        string? pathEnvironment = null,
        string? javaHome = null,
        IEnumerable<string>? additionalDirectories = null)
    {
        var candidates = new Dictionary<string, JavaRuntimeCandidate>(StringComparer.OrdinalIgnoreCase);

        void AddExecutable(string? executablePath, string source)
        {
            if (string.IsNullOrWhiteSpace(executablePath))
                return;

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(executablePath.Trim().Trim('"'));
            }
            catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
            {
                return;
            }

            if (!File.Exists(fullPath) ||
                !string.Equals(Path.GetFileName(fullPath), "java.exe", StringComparison.OrdinalIgnoreCase))
                return;

            if (!candidates.ContainsKey(fullPath))
                candidates.Add(fullPath, new JavaRuntimeCandidate(fullPath, source));
        }

        void AddDirectory(string? directory, string source)
        {
            if (string.IsNullOrWhiteSpace(directory))
                return;

            string fullDirectory;
            try
            {
                fullDirectory = Path.GetFullPath(directory.Trim().Trim('"'));
            }
            catch (Exception exception) when (exception is ArgumentException or IOException or NotSupportedException)
            {
                return;
            }

            if (string.Equals(Path.GetFileName(fullDirectory), "bin", StringComparison.OrdinalIgnoreCase))
                AddExecutable(Path.Combine(fullDirectory, "java.exe"), source);
            else
                AddExecutable(Path.Combine(fullDirectory, "bin", "java.exe"), source);
        }

        AddDirectory(javaHome ?? Environment.GetEnvironmentVariable("JAVA_HOME"), "JAVA_HOME");

        string pathValue = pathEnvironment ?? Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        foreach (string directory in pathValue.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            AddDirectory(directory, "PATH");

        foreach (string directory in additionalDirectories ?? GetCommonInstallDirectories())
        {
            if (!Directory.Exists(directory))
                continue;

            AddDirectory(directory, "Carpeta habitual");
            try
            {
                foreach (string child in Directory.EnumerateDirectories(directory))
                    AddDirectory(child, "Carpeta habitual");
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // A protected vendor directory should not prevent discovery elsewhere.
            }
        }

        return candidates.Values
            .OrderBy(candidate => candidate.Source == "JAVA_HOME" ? 0 : candidate.Source == "PATH" ? 1 : 2)
            .ThenBy(candidate => candidate.ExecutablePath, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static IEnumerable<string> GetCommonInstallDirectories()
    {
        string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        string localPrograms = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs");

        foreach (string root in new[] { programFiles, programFilesX86, localPrograms }.Where(Directory.Exists))
        {
            foreach (string vendor in new[]
            {
                "Java", "Eclipse Adoptium", "Microsoft", "Zulu", "Amazon Corretto",
                "BellSoft", "Semeru", "Oracle", "AdoptOpenJDK"
            })
                yield return Path.Combine(root, vendor);
        }
    }
}
