namespace ECLauncher.Models;

public sealed record JavaRuntimeCandidate(string ExecutablePath, string Source)
{
    public string DisplayName
    {
        get
        {
            string? binDirectory = System.IO.Path.GetDirectoryName(ExecutablePath);
            string? runtimeDirectory = binDirectory is null ? null : System.IO.Path.GetDirectoryName(binDirectory);
            string runtimeName = string.IsNullOrWhiteSpace(runtimeDirectory)
                ? System.IO.Path.GetFileName(binDirectory) ?? "Java"
                : System.IO.Path.GetFileName(runtimeDirectory);
            return $"{runtimeName} · {Source} · {ExecutablePath}";
        }
    }
}
