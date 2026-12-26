using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace ECLauncher.Models;

public sealed class ServerInfo : INotifyPropertyChanged
{
    private string _statusText;
    private string _playersText = "Jugadores: —";
    private Brush _statusBrush = Brushes.Gray;

    public ServerInfo(string id, string name, string description, string? host = null, ushort port = 25565, bool isSecret = false, bool requiresMicrosoftAuthentication = true, ServerLaunchProfile? launchProfile = null)
    {
        Id = id;
        Name = name;
        Description = description;
        Host = host;
        Port = port;
        IsSecret = isSecret;
        RequiresMicrosoftAuthentication = requiresMicrosoftAuthentication;
        LaunchProfile = launchProfile;
        _statusText = isSecret ? "Próximamente" : host is null ? "Configuración pendiente" : "Estado sin comprobar";
    }

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string? Host { get; }
    public ushort Port { get; }
    public bool IsSecret { get; }
    public bool RequiresMicrosoftAuthentication { get; }
    public ServerLaunchProfile? LaunchProfile { get; }
    public bool CanSelect => !IsSecret;
    public string SelectButtonText => IsSecret ? "Próximamente" : $"Seleccionar {Name}";

    public string StatusText
    {
        get => _statusText;
        private set { _statusText = value; OnPropertyChanged(); }
    }

    public string PlayersText
    {
        get => _playersText;
        private set { _playersText = value; OnPropertyChanged(); }
    }

    public Brush StatusBrush
    {
        get => _statusBrush;
        private set { _statusBrush = value; OnPropertyChanged(); }
    }

    public void SetStatus(bool online, int? onlinePlayers = null, int? maxPlayers = null)
    {
        StatusText = online ? "● En línea" : "● Sin respuesta";
        StatusBrush = online ? Brushes.LightGreen : Brushes.Salmon;
        PlayersText = online && onlinePlayers.HasValue && maxPlayers.HasValue
            ? $"Jugadores: {onlinePlayers}/{maxPlayers}"
            : "Jugadores: no disponibles";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
