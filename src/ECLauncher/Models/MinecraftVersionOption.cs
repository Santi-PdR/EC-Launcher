namespace ECLauncher.Models;

public sealed record MinecraftVersionOption(
    string Id,
    string Type,
    DateTimeOffset ReleaseTime)
{
    public string DisplayName => $"{Id} · Versión estable";
}
