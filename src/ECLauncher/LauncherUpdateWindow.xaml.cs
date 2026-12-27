using System.Diagnostics;
using System.Windows;
using ECLauncher.Services;

namespace ECLauncher;

public partial class LauncherUpdateWindow : Window
{
    private readonly LauncherUpdateService _updateService;
    private LauncherReleaseInfo? _availableRelease;
    private Uri? _releasePage;
    private string? _stagedDirectory;

    public LauncherUpdateWindow(LauncherUpdateService? updateService = null)
    {
        InitializeComponent();
        _updateService = updateService ?? new LauncherUpdateService();
        InstalledVersionText.Text = $"Versión instalada: {LauncherUpdateService.CurrentVersion}";
    }

    private async void CheckButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckButton.IsEnabled) return;
        CheckButton.IsEnabled = false;
        OpenReleaseButton.IsEnabled = false;
        DownloadButton.IsEnabled = false;
        InstallUpdateButton.IsEnabled = false;
        _availableRelease = null;
        _releasePage = null;
        _stagedDirectory = null;
        UpdateStatusText.Text = "Buscando una versión estable…";
        ReleaseVersionText.Text = string.Empty;
        ReleaseNotesText.Text = string.Empty;
        try
        {
            LauncherReleaseInfo? release = await _updateService.GetLatestStableReleaseAsync();
            if (release is null)
            {
                UpdateStatusText.Text = "Todavía no hay una versión estable publicada.";
                ReleaseNotesText.Text = "Cuando se publique una versión oficial, aparecerá aquí su número y sus notas.";
                return;
            }
            _availableRelease = release;
            _releasePage = release.ReleasePage;
            ReleaseVersionText.Text = $"Última versión: {release.TagName}" +
                (release.PublishedAt is DateTimeOffset date ? $" · {date.ToLocalTime():dd/MM/yyyy}" : string.Empty);
            if (release.Version <= LauncherUpdateService.CurrentVersion)
                UpdateStatusText.Text = "Ya tienes la versión más reciente.";
            else if (release.HasWindowsPackage)
            {
                UpdateStatusText.Text = $"Hay una versión nueva: {release.Name}";
                DownloadButton.IsEnabled = true;
            }
            else
                UpdateStatusText.Text = $"Se publicó {release.Name}, pero no tiene el ZIP Windows y su SHA-256.";
            ReleaseNotesText.Text = string.IsNullOrWhiteSpace(release.Notes) ? "Esta publicación no incluye notas de cambios." : release.Notes;
            OpenReleaseButton.IsEnabled = true;
        }
        catch (Exception)
        {
            UpdateStatusText.Text = "No se pudo consultar GitHub.";
            ReleaseNotesText.Text = "Comprueba tu conexión e inténtalo de nuevo.";
        }
        finally { CheckButton.IsEnabled = true; }
    }

    private async void DownloadButton_Click(object sender, RoutedEventArgs e)
    {
        if (_availableRelease is null || !_availableRelease.HasWindowsPackage || !DownloadButton.IsEnabled)
            return;
        DownloadButton.IsEnabled = false;
        CheckButton.IsEnabled = false;
        UpdateStatusText.Text = "Descargando el paquete oficial…";
        try
        {
            var progress = new Progress<long>(bytes =>
                UpdateStatusText.Text = $"Descargando… {bytes / (1024d * 1024d):0.0} MB");
            _stagedDirectory = await _updateService.DownloadAndStageAsync(_availableRelease, progress);
            UpdateStatusText.Text = "Paquete descargado, SHA-256 verificado y archivos preparados.";
            InstallUpdateButton.IsEnabled = true;
        }
        catch (Exception)
        {
            _stagedDirectory = null;
            UpdateStatusText.Text = "No se pudo preparar la actualización.";
            ReleaseNotesText.Text += Environment.NewLine + Environment.NewLine +
                "La descarga, el hash o la estructura del ZIP no superaron la validación. No se modificó la instalación actual.";
            DownloadButton.IsEnabled = true;
        }
        finally { CheckButton.IsEnabled = true; }
    }

    private void InstallUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        if (_stagedDirectory is null || _availableRelease is null || !InstallUpdateButton.IsEnabled)
            return;
        MessageBoxResult confirmation = MessageBox.Show(
            $"Se instalará la versión {_availableRelease.TagName}. El launcher se cerrará y volverá a abrirse. Se guardará una copia de la versión actual para recuperación. ¿Continuar?",
            "Instalar actualización",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        if (confirmation != MessageBoxResult.Yes)
            return;
        try
        {
            _updateService.ScheduleApplyOnExit(_stagedDirectory, AppContext.BaseDirectory, Environment.ProcessId);
            UpdateStatusText.Text = "Actualización preparada. Cerrando para instalar…";
            MessageBox.Show("El launcher se cerrará. No apagues el equipo mientras se copian los archivos.",
                "Actualización preparada", MessageBoxButton.OK, MessageBoxImage.Information);
            Application.Current.Shutdown();
        }
        catch (Exception exception)
        {
            UpdateStatusText.Text = "No se pudo iniciar la instalación.";
            MessageBox.Show(exception.Message, "No se pudo actualizar", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenReleaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (_releasePage is null) return;
        try { Process.Start(new ProcessStartInfo(_releasePage.AbsoluteUri) { UseShellExecute = true }); }
        catch (Exception)
        {
            MessageBox.Show("No se pudo abrir el navegador. Puedes consultar las publicaciones en github.com/Santi-PdR/EC-Launcher/releases.",
                "No se pudo abrir la publicación", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}