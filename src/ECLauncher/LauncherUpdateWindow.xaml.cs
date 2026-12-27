using System.Diagnostics;
using System.Windows;
using ECLauncher.Services;

namespace ECLauncher;

public partial class LauncherUpdateWindow : Window
{
    private readonly LauncherUpdateService _updateService;
    private Uri? _releasePage;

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
        _releasePage = null;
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
            _releasePage = release.ReleasePage;
            ReleaseVersionText.Text = $"Última versión: {release.TagName}" +
                (release.PublishedAt is DateTimeOffset date ? $" · {date.ToLocalTime():dd/MM/yyyy}" : string.Empty);
            if (release.Version <= LauncherUpdateService.CurrentVersion)
                UpdateStatusText.Text = "Ya tienes la versión más reciente.";
            else if (release.HasWindowsPackage)
                UpdateStatusText.Text = $"Hay una versión nueva: {release.Name}";
            else
                UpdateStatusText.Text = $"Se publicó {release.Name}, pero todavía no tiene el paquete Windows esperado.";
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