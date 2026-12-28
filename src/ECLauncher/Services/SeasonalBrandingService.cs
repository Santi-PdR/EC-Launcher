namespace ECLauncher.Services;

public enum LauncherEdition
{
    Standard,
    Winters,
    EndOfYear
}

/// <summary>
/// Resolves the launcher's seasonal identity from the local calendar date.
/// The user's selected accent remains in control of the rest of the interface.
/// </summary>
public static class SeasonalBrandingService
{
    public static LauncherEdition GetEdition(DateOnly date)
    {
        if (date.Month != 12)
            return LauncherEdition.Standard;

        if (date.Day is >= 29 and <= 31)
            return LauncherEdition.EndOfYear;

        return LauncherEdition.Winters;
    }

    public static string GetBrandLabel(DateOnly date) =>
        GetEdition(date) switch
        {
            LauncherEdition.Winters => "WINTERS · LAUNCHER",
            LauncherEdition.EndOfYear => $"FIN DE AÑO · {date.Year}",
            _ => "LAUNCHER"
        };

    public static string GetWelcomeSubtitle(DateOnly date) =>
        GetEdition(date) == LauncherEdition.EndOfYear
            ? "Cerramos el año con nuevas aventuras."
            : "Tus experiencias de Eternal Craft, en un solo lugar.";

    public static string GetBrandColor(DateOnly date, string accentColor) =>
        GetEdition(date) switch
        {
            LauncherEdition.Winters => "#8CCFFF",
            LauncherEdition.EndOfYear => "#D7A85A",
            _ => accentColor
        };
}
