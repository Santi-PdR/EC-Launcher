using ECLauncher.Models;

namespace ECLauncher.Services;

public static class ServerCatalog
{
    // Only publish connection details that the owner has explicitly supplied.
    // The fourth entry intentionally contains no identifying name or connection metadata.
    public static IReadOnlyList<ServerInfo> CreateDefault() =>
    [
        new ServerInfo(
            "siege",
            "SIEGE",
            "Supervivencia táctica · Dummies vs Noobs",
            "SiegeTercero.exaroton.me",
            18736),
        new ServerInfo(
            "ghouls",
            "GHOULS",
            "Una experiencia por descubrir"),
        new ServerInfo(
            "eternal-season-3",
            "ETERNAL · SEASON 3",
            "La tercera temporada de Eternal Craft"),
        new ServerInfo(
            "jobs",
            "JOBS",
            "Construye tu propio camino"),
        new ServerInfo(
            "mystery",
            "??????",
            "Hay algo más en camino.",
            isSecret: true)
    ];
}
