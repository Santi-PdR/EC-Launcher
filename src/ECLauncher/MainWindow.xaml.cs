using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class MainWindow : Window
{
    private readonly MinecraftStatusService _statusService = new();
    private readonly InstallationDiscoveryService _installationService = new();
    private readonly InstallationSettingsService _settingsService;
    private MinecraftInstallation? _selectedInstallation;

    public ObservableCollection<ServerInfo> Servers { get; } =
        new(ServerCatalog.CreateDefault());

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        _settingsService = new InstallationSettingsService(_installationService);
        LauncherSettings savedSettings = _settingsService.Load();

        foreach (MinecraftInstallation installation in savedSettings.Installations)
            Installations.Add(installation);

        _selectedInstallation = Installations.FirstOrDefault(installation =>
            string.Equals(installation.GameDirectory, savedSettings.SelectedGameDirectory, StringComparison.OrdinalIgnoreCase));

        if (_selectedInstallation is null)
        {
            _selectedInstallation = _installationService.FindDefaultInstallation();
            if (_selectedInstallation is not null && !Installations.Any(installation =>
                    string.Equals(installation.GameDirectory, _selectedInstallation.GameDirectory, StringComparison.OrdinalIgnoreCase)))
            {
                Installations.Add(_selectedInstallation);
            }
        }

        UpdateInstallationLabel();
        Loaded += MainWindow_Loaded;
    }

    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];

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

    private void InstallationsButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InstallationsWindow(Installations, _selectedInstallation, _installationService)
        {
            Owner = this
        };

        if (dialog.ShowDialog() != true || dialog.SelectedInstallation is null)
            return;

        foreach (MinecraftInstallation installation in dialog.Installations)
        {
            if (!Installations.Any(item => string.Equals(
                    item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase)))
            {
                Installations.Add(installation);
            }
        }

        _selectedInstallation = dialog.SelectedInstallation;
        UpdateInstallationLabel();

        try
        {
            _settingsService.Save(Installations, _selectedInstallation);
        }
        catch (IOException)
        {
            MessageBox.Show(
                "La instalación se seleccionó, pero no se pudieron guardar los cambios. Se perderá la selección al cerrar el launcher.",
                "No se pudo guardar",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(
                "La instalación se seleccionó, pero Windows no permitió guardar las preferencias.",
                "No se pudo guardar",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void UpdateInstallationLabel()
    {
        InstallationPathText.Text = _selectedInstallation is null
            ? "No se detectó una instalación. Puedes elegir una carpeta existente o crear una nueva."
            : $"Instalación seleccionada: {_selectedInstallation.Name} · {_selectedInstallation.GameDirectory}";
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(
            "Los ajustes se habilitarán cuando conectemos la ejecución de Minecraft y las preferencias.",
            "Ajustes",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
}
