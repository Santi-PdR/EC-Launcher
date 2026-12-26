using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class MainWindow : Window
{
    private readonly MinecraftStatusService _statusService = new();
    private readonly InstallationDiscoveryService _installationService = new();
    private MinecraftInstallation? _selectedInstallation;

    public ObservableCollection<ServerInfo> Servers { get; } =
        new(ServerCatalog.CreateDefault());

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        Loaded += MainWindow_Loaded;
        _selectedInstallation = _installationService.FindDefaultInstallation();
        UpdateInstallationLabel();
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

    private void InstallationsButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Selecciona la carpeta de una instalación de Minecraft Java",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            _selectedInstallation = _installationService.CreateSelectedInstallation(dialog.FolderName);
            UpdateInstallationLabel();
        }
        catch (InvalidDataException exception)
        {
            MessageBox.Show(exception.Message, "Carpeta no válida", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void UpdateInstallationLabel()
    {
        InstallationPathText.Text = _selectedInstallation is null
            ? "No se detectó una instalación. Puedes elegir una carpeta existente desde Instalaciones."
            : $"Instalación seleccionada: {_selectedInstallation.Name} · {_selectedInstallation.GameDirectory}";
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(
            "Los ajustes se habilitarán cuando conectemos las instalaciones y preferencias.",
            "Ajustes",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
}
