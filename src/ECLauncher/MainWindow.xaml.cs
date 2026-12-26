using System.Collections.ObjectModel;
using System.Windows;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class MainWindow : Window
{
    private readonly MinecraftStatusService _statusService = new();

    public ObservableCollection<ServerInfo> Servers { get; } =
        new(ServerCatalog.CreateDefault());

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        var siege = Servers.First(server => server.Id == "siege");
        if (siege.Host is null)
            return;

        var status = await _statusService.QueryAsync(siege.Host, siege.Port);
        siege.SetStatus(status.IsOnline, status.OnlinePlayers, status.MaxPlayers);
    }

    private void SelectServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ServerInfo server } || !server.CanSelect)
            return;

        SelectedServerText.Text = server.Host is null
            ? $"{server.Name} seleccionado · Dirección todavía no configurada"
            : $"{server.Name} seleccionado · {server.Host}:{server.Port}";
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(
            "Los ajustes se habilitarán cuando conectemos las instalaciones y preferencias.",
            "Ajustes",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
}
