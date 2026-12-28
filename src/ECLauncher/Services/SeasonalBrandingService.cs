namespace ECLauncher.Services;

public enum LauncherEdition
{
    Standard,
    Spring,
    Summer,
    Autumn,
    Winter,
    Winters,
    Halloween,
    EndOfYear
}

/// <summary>
/// Resolves seasonal identity using the southern-hemisphere calendar by default,
/// while allowing the player to preview or pin a season from Appearance settings.
/// </summary>
public static class SeasonalBrandingService
{
    public static LauncherEdition GetEdition(DateOnly date, string themeMode = "auto")
    {
        return themeMode.Trim().ToLowerInvariant() switch
        {
            "spring" or "primavera" => LauncherEdition.Spring,
            "summer" or "verano" => LauncherEdition.Summer,
            "autumn" or "otoño" or "otono" => LauncherEdition.Autumn,
            "winter" or "invierno" => LauncherEdition.Winter,
            "christmas" or "navidad" or "winters" => LauncherEdition.Winters,
            "halloween" => LauncherEdition.Halloween,
            "endofyear" or "fin de año" or "fin de ano" => LauncherEdition.EndOfYear,
            _ => GetAutomaticEdition(date)
        };
    }

    private static LauncherEdition GetAutomaticEdition(DateOnly date)
    {
        if (date.Month == 10 && date.Day >= 25)
            return LauncherEdition.Halloween;

        if (date.Month == 12)
        {
            if (date.Day >= 29)
                return LauncherEdition.EndOfYear;
            if (date.Day >= 20)
                return LauncherEdition.Winters;
        }

        // Uruguay and the southern hemisphere: seasons follow the local calendar.
        return date.Month switch
        {
            3 or 4 or 5 => LauncherEdition.Autumn,
            6 or 7 or 8 => LauncherEdition.Winter,
            9 or 10 or 11 => LauncherEdition.Spring,
            _ => LauncherEdition.Summer
        };
    }

    public static string GetBrandLabel(DateOnly date, string themeMode = "auto") =>
        GetEdition(date, themeMode) switch
        {
            LauncherEdition.Spring => "PRIMAVERA",
            LauncherEdition.Summer => "VERANO",
            LauncherEdition.Autumn => "OTOÑO",
            LauncherEdition.Winter => "INVIERNO",
            LauncherEdition.Winters => "WINTERS · LAUNCHER",
            LauncherEdition.Halloween => "HALLOWEEN",
            LauncherEdition.EndOfYear => $"FIN DE AÑO · {date.Year}",
            _ => "LAUNCHER"
        };

    public static string GetWelcomeSubtitle(DateOnly date, string themeMode = "auto") =>
        GetEdition(date, themeMode) switch
        {
            LauncherEdition.Winters => "Una temporada para compartir nuevas aventuras.",
            LauncherEdition.Halloween => "La noche trae nuevas aventuras.",
            LauncherEdition.EndOfYear => "Cerramos el año con nuevas aventuras.",
            LauncherEdition.Spring => "Una nueva temporada comienza.",
            LauncherEdition.Summer => "Que empiecen las aventuras de verano.",
            LauncherEdition.Autumn => "Un nuevo capítulo toma forma.",
            LauncherEdition.Winter => "Es tiempo de volver a la aventura.",
            _ => "Tus experiencias de Eternal Craft, en un solo lugar."
        };

    public static string GetBrandColor(DateOnly date, string accentColor, string themeMode = "auto") =>
        GetEdition(date, themeMode) switch
        {
            LauncherEdition.Spring => "#75A982",
            LauncherEdition.Summer => "#D6A34A",
            LauncherEdition.Autumn => "#C87945",
            LauncherEdition.Winter or LauncherEdition.Winters => "#8CCFFF",
            LauncherEdition.Halloween => "#C66BE0",
            LauncherEdition.EndOfYear => "#D7A85A",
            _ => accentColor
        };
}
