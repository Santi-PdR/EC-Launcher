namespace ECLauncher.Models;

public sealed record NeoForgeVersionOption(string MinecraftVersion, string VersionName)
{
    public string DisplayName => VersionName;
}
