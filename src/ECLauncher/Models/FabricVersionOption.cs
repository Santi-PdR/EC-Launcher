namespace ECLauncher.Models;

public sealed record FabricVersionOption(string LoaderVersion, int Build, bool IsStable)
{
    public string DisplayName => $"{LoaderVersion}{(IsStable ? " · Estable" : string.Empty)} · build {Build}";
}
