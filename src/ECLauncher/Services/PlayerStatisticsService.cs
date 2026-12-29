using System.IO;
using System.Text.Json;

namespace ECLauncher.Services;

public sealed class PlayerStatisticsService
{
    private sealed class StatisticsData
    {
        public StatisticsData() { }

        public Dictionary<string, long> SecondsByExperience { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        public ActivePlaySession? ActiveSession { get; set; }
    }

    private sealed record ActivePlaySession(string ServerId, DateTimeOffset StartedAtUtc);

    private readonly string _filePath;
    private readonly object _gate = new();
    private StatisticsData _data;

    public PlayerStatisticsService(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EternalCraftLauncher", "player-statistics.json");
        _data = Load();
        RecoverInterruptedSession();
    }

    public void BeginSession(string serverId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serverId);
        lock (_gate)
        {
            CompleteActiveSession(DateTimeOffset.UtcNow);
            _data.ActiveSession = new ActivePlaySession(serverId, DateTimeOffset.UtcNow);
            Save();
        }
    }

    public void CompleteSession()
    {
        lock (_gate)
        {
            CompleteActiveSession(DateTimeOffset.UtcNow);
            Save();
        }
    }

    public TimeSpan GetPlaytime(string serverId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serverId);
        lock (_gate)
        {
            long seconds = _data.SecondsByExperience.GetValueOrDefault(serverId);
            if (_data.ActiveSession?.ServerId.Equals(serverId, StringComparison.OrdinalIgnoreCase) == true)
                seconds += Math.Max(0, (long)(DateTimeOffset.UtcNow - _data.ActiveSession.StartedAtUtc).TotalSeconds);
            return TimeSpan.FromSeconds(seconds);
        }
    }

    public IReadOnlyDictionary<string, TimeSpan> GetAllPlaytime()
    {
        lock (_gate)
        {
            var result = _data.SecondsByExperience.ToDictionary(
                item => item.Key, item => TimeSpan.FromSeconds(Math.Max(0, item.Value)),
                StringComparer.OrdinalIgnoreCase);
            if (_data.ActiveSession is { } active)
            {
                long seconds = result.TryGetValue(active.ServerId, out TimeSpan current)
                    ? (long)current.TotalSeconds : 0;
                seconds += Math.Max(0, (long)(DateTimeOffset.UtcNow - active.StartedAtUtc).TotalSeconds);
                result[active.ServerId] = TimeSpan.FromSeconds(seconds);
            }
            return result;
        }
    }

    public static string Format(TimeSpan duration)
    {
        long minutes = Math.Max(0, (long)duration.TotalMinutes);
        long hours = minutes / 60;
        long remainingMinutes = minutes % 60;
        return hours > 0 ? $"{hours} h {remainingMinutes} min" : $"{remainingMinutes} min";
    }

    private void RecoverInterruptedSession()
    {
        lock (_gate)
        {
            if (_data.ActiveSession is null)
                return;
            CompleteActiveSession(DateTimeOffset.UtcNow);
            Save();
        }
    }

    private void CompleteActiveSession(DateTimeOffset endedAt)
    {
        if (_data.ActiveSession is not { } active)
            return;
        TimeSpan elapsed = endedAt - active.StartedAtUtc;
        // A launcher crash must not create an unbounded amount of fictitious playtime.
        long seconds = (long)Math.Clamp(elapsed.TotalSeconds, 0, TimeSpan.FromHours(12).TotalSeconds);
        _data.SecondsByExperience[active.ServerId] =
            _data.SecondsByExperience.GetValueOrDefault(active.ServerId) + seconds;
        _data.ActiveSession = null;
    }

    private StatisticsData Load()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new StatisticsData();
            string json = File.ReadAllText(_filePath);
            StatisticsData loaded = JsonSerializer.Deserialize<StatisticsData>(json) ?? new StatisticsData();
            loaded.SecondsByExperience = new Dictionary<string, long>(
                loaded.SecondsByExperience ?? new Dictionary<string, long>(),
                StringComparer.OrdinalIgnoreCase);
            return loaded;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return new StatisticsData();
        }
    }

    private void Save()
    {
        string directory = Path.GetDirectoryName(_filePath)!;
        Directory.CreateDirectory(directory);
        string temporary = _filePath + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(_data));
            File.Move(temporary, _filePath, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Statistics are helpful but must never prevent Minecraft from launching.
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }
}
