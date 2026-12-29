using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace ECLauncher.Models;

public sealed class ServerInfo : INotifyPropertyChanged
{
    private string _statusText;
    private string _playersText = "Jugadores: —";
    private Brush _statusBrush = Brushes.Gray;
    private bool _isSelected;
    private ImageSource? _cardArtwork;

    public ServerInfo(string id, string name, string description, string? host = null, ushort port = 25565, bool isSecret = false, bool requiresMicrosoftAuthentication = true, ServerLaunchProfile? launchProfile = null, Uri? manifestUri = null)
    {
        Id = id;
        Name = name;
        Description = description;
        Host = host;
        Port = port;
        IsSecret = isSecret;
        RequiresMicrosoftAuthentication = requiresMicrosoftAuthentication;
        LaunchProfile = launchProfile;
        ManifestUri = manifestUri;
        _statusText = isSecret ? "Próximamente" : host is null ? "Configuración pendiente" : "Estado sin comprobar";
    }

    public string Id { get; }
    public string Name { get; }
    public string Description { get; }
    public string Monogram => Id switch
    {
        "siege" => "S",
        "ghouls" => "G",
        "eternal-season-3" => "E",
        "jobs" => "J",
        _ => "?"
    };
    public ImageSource? CardArtwork
    {
        get => _cardArtwork;
        private set
        {
            if (ReferenceEquals(_cardArtwork, value)) return;
            _cardArtwork = value;
            OnPropertyChanged();
        }
    }

    public void SetCardArtwork(ImageSource? artwork) => CardArtwork = artwork;

    public string? Host { get; }
    public ushort Port { get; }
    public bool IsSecret { get; }
    public bool RequiresMicrosoftAuthentication { get; }
    public ServerLaunchProfile? LaunchProfile { get; }
    public Uri? ManifestUri { get; }
    public bool CanSelect => !IsSecret;
    public bool IsSelected
    {
        get => _isSelected;
        private set
        {
            if (_isSelected == value)
                return;
            _isSelected = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectButtonText));
        }
    }
    public string SelectButtonText => IsSecret ? "Próximamente" : IsSelected ? "Seleccionada" : "Elegir";

    public void SetSelected(bool selected)
    {
        if (IsSecret && selected)
            return;
        IsSelected = selected;
    }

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
