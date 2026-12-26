using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class InstallationsWindow : Window
{
    private readonly InstallationDiscoveryService _discoveryService;
    private readonly MinecraftInstallationService _minecraftService = new();
    private CancellationTokenSource? _installCancellation;
    private bool _isInstalling;

    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];
    public ObservableCollection<MinecraftVersionOption> AvailableVersions { get; } = [];

    public MinecraftInstallation? SelectedInstallation { get; private set; }

    public InstallationsWindow(
        IEnumerable<MinecraftInstallation> installations,
        MinecraftInstallation? selectedInstallation,
        InstallationDiscoveryService discoveryService)
    {
        InitializeComponent();
        _discoveryService = discoveryService;
        VersionComboBox.ItemsSource = AvailableVersions;

        foreach (MinecraftInstallation installation in installations)
            Installations.Add(installation);

        InstallationsList.ItemsSource = Installations;

        if (selectedInstallation is not null)
            InstallationsList.SelectedValue = selectedInstallation.GameDirectory;
        else if (Installations.Count > 0)
            InstallationsList.SelectedIndex = 0;

        Loaded += InstallationsWindow_Loaded;
        Closing += InstallationsWindow_Closing;
    }

    private async void InstallationsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadVersionsAsync();
    }

    private async Task LoadVersionsAsync()
    {
        if (_isInstalling)
            return;

        RefreshVersionsButton.IsEnabled = false;
        VersionComboBox.IsEnabled = false;
        InstallVersionButton.IsEnabled = false;
        InstallStatusText.Text = "Consultando versiones oficiales de Minecraft...";
        try
        {
            IReadOnlyList<MinecraftVersionOption> versions =
                await _minecraftService.GetReleaseVersionsAsync();

            AvailableVersions.Clear();
            foreach (MinecraftVersionOption version in versions)
                AvailableVersions.Add(version);

            if (AvailableVersions.Count > 0)
            {
                VersionComboBox.SelectedIndex = 0;
                VersionComboBox.IsEnabled = true;
                InstallStatusText.Text = $"{AvailableVersions.Count} versiones oficiales disponibles. Se muestran versiones estables.";
            }
            else
            {
                InstallStatusText.Text = "No se encontraron versiones estables.";
            }

            UpdateInstallButtonState();
        }
        catch (HttpRequestException)
        {
            InstallStatusText.Text = "No se pudo consultar la lista oficial. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (TaskCanceledException)
        {
            InstallStatusText.Text = "La consulta tardó demasiado. Puedes volver a intentarlo.";
        }
        catch (Exception exception)
        {
            InstallStatusText.Text = $"No se pudo cargar la lista: {exception.Message}";
        }
        finally
        {
            RefreshVersionsButton.IsEnabled = true;
        }
    }

    private void InstallationsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateInstallButtonState();
    }

    private void UpdateInstallButtonState()
    {
        InstallVersionButton.IsEnabled =
            !_isInstalling &&
            InstallationsList.SelectedItem is MinecraftInstallation &&
            VersionComboBox.SelectedItem is MinecraftVersionOption;
    }

    private async void RefreshVersionsButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadVersionsAsync();
    }

    private async void InstallVersionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isInstalling ||
            InstallationsList.SelectedItem is not MinecraftInstallation installation ||
            VersionComboBox.SelectedItem is not MinecraftVersionOption version)
            return;

        if (!installation.IsManaged)
        {
            MessageBoxResult confirmation = MessageBox.Show(
                $"Vas a instalar Minecraft {version.Id} dentro de esta carpeta:\n\n{installation.GameDirectory}\n\n" +
                "Esto añadirá o actualizará archivos de Minecraft en esa ubicación. Tus mundos y configuraciones no se borrarán intencionalmente. ¿Quieres continuar?",
                "Confirmar instalación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;
        }

        _isInstalling = true;
        _installCancellation = new CancellationTokenSource();
        SetInstallationControlsEnabled(false);
        InstallProgressBar.Visibility = Visibility.Visible;
        InstallProgressBar.IsIndeterminate = true;
        InstallProgressBar.Value = 0;
        CancelInstallButton.Visibility = Visibility.Visible;
        InstallStatusText.Text = $"Preparando Minecraft {version.Id}...";

        var progress = new Progress<MinecraftInstallProgress>(value =>
        {
            if (value.TotalTasks > 0)
            {
                InstallProgressBar.IsIndeterminate = false;
                InstallProgressBar.Value = Math.Clamp(
                    value.CompletedTasks * 100d / value.TotalTasks, 0, 100);
                InstallStatusText.Text = $"{value.Message} ({value.CompletedTasks}/{value.TotalTasks})";
            }
            else if (value.TotalBytes > 0)
            {
                InstallProgressBar.IsIndeterminate = false;
                InstallProgressBar.Value = Math.Clamp(
                    value.CompletedBytes * 100d / value.TotalBytes, 0, 100);
                InstallStatusText.Text = $"{value.Message} ({FormatBytes(value.CompletedBytes)} / {FormatBytes(value.TotalBytes)})";
            }
            else
            {
                InstallStatusText.Text = value.Message;
            }
        });

        try
        {
            await _minecraftService.InstallVanillaVersionAsync(
                installation.GameDirectory,
                version.Id,
                progress,
                _installCancellation.Token);

            InstallProgressBar.IsIndeterminate = false;
            InstallProgressBar.Value = 100;
            InstallStatusText.Text = $"Minecraft {version.Id} se instaló correctamente en {installation.Name}.";
        }
        catch (OperationCanceledException)
        {
            InstallStatusText.Text = "Instalación cancelada. Los archivos que ya se descargaron pueden permanecer en la carpeta.";
        }
        catch (HttpRequestException)
        {
            InstallStatusText.Text = "Falló la descarga desde los servidores oficiales. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (Exception exception)
        {
            InstallStatusText.Text = $"No se pudo completar la instalación: {exception.Message}";
        }
        finally
        {
            _installCancellation.Dispose();
            _installCancellation = null;
            _isInstalling = false;
            CancelInstallButton.Visibility = Visibility.Collapsed;
            CancelInstallButton.IsEnabled = true;
            SetInstallationControlsEnabled(true);
            UpdateInstallButtonState();
        }
    }

    private void InstallationsWindow_Closing(object? sender, CancelEventArgs e)
    {
        if (!_isInstalling)
            return;

        e.Cancel = true;
        MessageBox.Show(
            "La instalación sigue en curso. Pulsa «Cancelar» y espera a que termine la cancelación antes de cerrar.",
            "Instalación en curso",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void CancelInstallButton_Click(object sender, RoutedEventArgs e)
    {
        CancelInstallButton.IsEnabled = false;
        _installCancellation?.Cancel();
        InstallStatusText.Text = "Cancelando de forma segura...";
    }

    private static string FormatBytes(long bytes)
    {
        const double megabyte = 1024d * 1024d;
        return bytes >= megabyte
            ? $"{bytes / megabyte:0.0} MB"
            : $"{bytes / 1024d:0} KB";
    }

    private void SetInstallationControlsEnabled(bool enabled)
    {
        InstallationsList.IsEnabled = enabled;
        VersionComboBox.IsEnabled = enabled && AvailableVersions.Count > 0;
        RefreshVersionsButton.IsEnabled = enabled;
        InstallVersionButton.IsEnabled = enabled;
        NewInstallationName.IsEnabled = enabled;
    }

    private void CreateNewButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            MinecraftInstallation installation = _discoveryService.CreateNewInstallation(NewInstallationName.Text);
            MinecraftInstallation? existing = Installations.FirstOrDefault(item =>
                string.Equals(item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                Installations.Add(installation);
                existing = installation;
            }

            InstallationsList.SelectedItem = existing;
            FeedbackText.Text = "Carpeta independiente creada. Ahora puedes instalar una versión estable de Minecraft.";
        }
        catch (ArgumentException exception)
        {
            FeedbackText.Text = exception.Message;
        }
        catch (IOException exception)
        {
            FeedbackText.Text = exception.Message;
        }
        catch (UnauthorizedAccessException)
        {
            FeedbackText.Text = "Windows no permitió crear la carpeta. Comprueba los permisos de esa ubicación.";
        }
    }

    private void AddExistingButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Selecciona una instalación existente de Minecraft Java",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            MinecraftInstallation installation = _discoveryService.CreateSelectedInstallation(dialog.FolderName);
            MinecraftInstallation? existing = Installations.FirstOrDefault(item =>
                string.Equals(item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                Installations.Add(installation);
                existing = installation;
            }

            InstallationsList.SelectedItem = existing;
            FeedbackText.Text = "Instalación añadida. No se modificará hasta que confirmes una instalación.";
        }
        catch (InvalidDataException exception)
        {
            FeedbackText.Text = exception.Message;
        }
    }

    private void UseSelectedButton_Click(object sender, RoutedEventArgs e)
    {
        if (InstallationsList.SelectedItem is not MinecraftInstallation installation)
        {
            FeedbackText.Text = "Selecciona una instalación de la lista.";
            return;
        }

        SelectedInstallation = installation;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isInstalling)
        {
            MessageBox.Show(
                "Cancela primero la descarga para cerrar esta ventana.",
                "Instalación en curso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        DialogResult = false;
    }
}
