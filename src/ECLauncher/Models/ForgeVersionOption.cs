namespace ECLauncher.Models;

public sealed record ForgeVersionOption(
    string MinecraftVersionId,
    string ForgeVersionId,
    bool IsRecommended,
    bool IsLatest,
    string? PublishedAt)
{
    public string DisplayName =>
        $"{ForgeVersionId}{(IsRecommended ? " · Recomendada" : IsLatest ? " · Más reciente" : string.Empty)}";
}
