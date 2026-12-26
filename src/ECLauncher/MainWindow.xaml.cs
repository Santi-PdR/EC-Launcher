using System.Windows;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class MainWindow : Window
{
    private readonly MinecraftStatusService _statusService = new();
    private readonly ServerInfo _siege = new(
        "siege",
        "Siege",
        "Supervivencia táctica · Dummies vs Noobs",
        "SiegeTercero.exaroton.me",
        18736);

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var status = await _statusService.QueryAsync(_siege.Host, _siege.Port);
        SiegeStatusText.Text = status.IsOnline ? "● En línea" : "● Sin respuesta";
        SiegeStatusText.Foreground = status.IsOnline
            ? System.Windows.Media.Brushes.LightGreen
            : System.Windows.Media.Brushes.Salmon;
        SiegePlayersText.Text = status.IsOnline && status.OnlinePlayers.HasValue && status.MaxPlayers.HasValue
            ? $"Jugadores: {status.OnlinePlayers}/{status.MaxPlayers}"
            : "Jugadores: no disponibles";
    }

    private void SelectSiege_Click(object sender, RoutedEventArgs e) =>
        SelectedServerText.Text = "Siege seleccionado · SiegeTercero.exaroton.me:18736";

    private void SelectGhouls_Click(object sender, RoutedEventArgs e) =>
        SelectedServerText.Text = "Ghouls seleccionado · configuración pendiente";

    private void SelectJobs_Click(object sender, RoutedEventArgs e) =>
        SelectedServerText.Text = "Jobs seleccionado · configuración pendiente";

    private void SettingsButton_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show("Los ajustes se habilitarán cuando conectemos las instalaciones y preferencias.", "Ajustes", MessageBoxButton.OK, MessageBoxImage.Information);
}
