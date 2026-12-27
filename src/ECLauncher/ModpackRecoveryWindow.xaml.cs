using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class ModpackRecoveryWindow : Window
{
    private readonly string _installationDirectory;
    private readonly string _serverId;
    private readonly ModpackSyncService _syncService;
    private bool _isBusy;

    public ObservableCollection<ModpackRollbackPoint> RollbackPoints { get; } = [];

    public ModpackRecoveryWindow(
        string installationDirectory,
        string serverId,
        string serverName,
        ModpackSyncService syncService)
    {
        InitializeComponent();
        _installationDirectory = Path.GetFullPath(installationDirectory);
        _serverId = serverId;
        _syncService = syncService;
        ServerNameText.Text = $"{serverName} · {_installationDirectory}";
        RollbackList.ItemsSource = RollbackPoints;
        Loaded += async (_, _) => await RefreshRollbackPointsAsync();
    }

    private async Task RefreshRollbackPointsAsync()
    {
        if (_isBusy)
            return;

        _isBusy = true;
        RefreshButton.IsEnabled = false;
        RestoreButton.IsEnabled = false;
        StatusText.Text = "Buscando copias de recuperación…";
        try
        {
            IReadOnlyList<ModpackRollbackPoint> points =
                await _syncService.ListRollbackPointsAsync(_installationDirectory, _serverId);
            RollbackPoints.Clear();
            foreach (ModpackRollbackPoint point in points)
                RollbackPoints.Add(point);

            StatusText.Text = points.Count == 0
                ? "Todavía no hay versiones anteriores disponibles para este servidor."
                : $"Se encontraron {points.Count} versión(es) que puedes recuperar.";
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            RollbackPoints.Clear();
            StatusText.Text = "No se pudieron leer las copias de recuperación de esta instalación.";
        }
        finally
        {
            _isBusy = false;
            RefreshButton.IsEnabled = true;
            RestoreButton.IsEnabled = RollbackList.SelectedItem is ModpackRollbackPoint;
        }
    }

    private void RollbackList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RestoreButton.IsEnabled = !_isBusy && RollbackList.SelectedItem is ModpackRollbackPoint;
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) =>
        await RefreshRollbackPointsAsync();

    private async void RestoreButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy || RollbackList.SelectedItem is not ModpackRollbackPoint point)
            return;

        MessageBoxResult confirmation = MessageBox.Show(
            this,
            $"Vas a volver de la versión {point.TargetVersion} a {point.PreviousVersion ?? "la instalación anterior sin manifiesto"} de {ServerNameText.Text}. ¿Quieres continuar?",
            "Confirmar recuperación",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes)
            return;

        _isBusy = true;
        RestoreButton.IsEnabled = false;
        RefreshButton.IsEnabled = false;
        StatusText.Text = "Restaurando los archivos anteriores…";
        try
        {
            await _syncService.RollbackAsync(_installationDirectory, point.BackupId, _serverId);
            StatusText.Text = "La versión anterior se restauró correctamente.";
            _isBusy = false;
            await RefreshRollbackPointsAsync();
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            StatusText.Text = "No se pudo completar la recuperación. Los archivos de respaldo se han conservado para revisar el problema.";
        }
        finally
        {
            _isBusy = false;
            RefreshButton.IsEnabled = true;
            RestoreButton.IsEnabled = RollbackList.SelectedItem is ModpackRollbackPoint;
        }
    }
}
