using ECLauncher.Services;

internal static class PlayerStatisticsSmoke
{
    public static async Task RunAsync(string temporaryRoot)
    {
        string file = Path.Combine(temporaryRoot, "player-statistics.json");
        var statistics = new PlayerStatisticsService(file);
        statistics.BeginSession("siege");
        await Task.Delay(1100);
        statistics.CompleteSession();
        TimeSpan siege = statistics.GetPlaytime("siege");
        if (siege.TotalSeconds < 1)
            throw new InvalidOperationException("El tiempo de juego de SIEGE no se registró.");

        var restored = new PlayerStatisticsService(file);
        if (restored.GetPlaytime("siege") < TimeSpan.FromSeconds(1))
            throw new InvalidOperationException("El tiempo de juego no sobrevivió al reinicio del servicio.");
        restored.BeginSession("ghouls");
        await Task.Delay(1100);
        var recovered = new PlayerStatisticsService(file);
        if (recovered.GetPlaytime("ghouls") < TimeSpan.FromSeconds(1))
            throw new InvalidOperationException("La sesión interrumpida no se recuperó de forma segura.");

        Console.WriteLine("Estadísticas: tiempo por experiencia, persistencia y recuperación de sesión interrumpida comprobados.");
    }
}
