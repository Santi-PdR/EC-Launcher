using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Windows;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public sealed record ModpackUpdateActionDisplay(string Path, string KindLabel, string Reason);

public partial class ModpackUpdateWindow : Window
{
    private readonly string _installationDirectory;
    private readonly string _serverId;
    private readonly Uri _manifestUri;
    private readonly ModpackUpdateCoordinator _coordinator;
    private CancellationTokenSource? _operationCancellation;
    private ModpackUpdatePreview? _preview;
    private bool _isBusy;
    private bool _isClosed;

    public ObservableCollection<ModpackUpdateActionDisplay> Actions { get; } = [];

    public ModpackUpdateWindow(
        string installationDirectory,
        string serverId,
        string serverName,
        Uri manifestUri,
        ModpackUpdateCoordinator coordinator)
    {
        InitializeComponent();
        _installationDirectory = Path.GetFullPath(installationDirectory);
        _serverId = serverId;
        _manifestUri = manifestUri;
        _coordinator = coordinator;
        ServerNameText.Text = $"{serverName} · {_installationDirectory}";
        ActionList.ItemsSource = Actions;
        Loaded += async (_, _) => await RefreshPreviewAsync();
        Closing += (_, _) =>
        {
            _isClosed = true;
            _operationCancellation?.Cancel();
        };
    }

    private async Task RefreshPreviewAsync()
    {
        if (_isBusy || _isClosed)
            return;

        _isBusy = true;
        ApplyButton.IsEnabled = false;
        RefreshButton.IsEnabled = false;
        StatusText.Text = "Consultando la publicación…";
        _operationCancellation?.Dispose();
        _operationCancellation = new CancellationTokenSource();
        try
        {
            ModpackUpdatePreview preview = await _coordinator.PreviewAsync(
                _installationDirectory, _manifestUri, _serverId, _operationCancellation.Token);
            if (_isClosed)
                return;

            _preview = preview;
            InstalledVersionText.Text = preview.InstalledManifest?.Version ?? "Primera instalación";
            PublishedVersionText.Text = preview.PublishedManifest.Version;
            ChangelogText.Text = string.IsNullOrWhiteSpace(preview.PublishedManifest.Changelog)
                ? "El owner no agregó notas para esta publicación."
                : preview.PublishedManifest.Changelog;

            Actions.Clear();
            foreach (ModpackSyncAction action in preview.Plan.Actions)
            {
                Actions.Add(new ModpackUpdateActionDisplay(
                    action.Path,
                    GetActionLabel(action.Kind),
                    action.Reason));
            }

            int downloads = preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.Download);
            int required = preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.ReplaceRequired);
            int removals = preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.Remove);
            int preserved = preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.PreserveLocal);
            SummaryText.Text = $"Descargas: {downloads} · Reemplazos obligatorios: {required} · Retiradas: {removals} · Cambios personales conservados: {preserved}";
            bool hasChanges = downloads + required + removals > 0;
            ApplyButton.IsEnabled = hasChanges;
            StatusText.Text = hasChanges
                ? "Revisa los cambios antes de aplicarlos. No se modificó ningún archivo."
                : "Tu instalación ya coincide con la publicación.";
        }
        catch (OperationCanceledException)
        {
            if (!_isClosed)
                StatusText.Text = "Consulta cancelada. Puedes volver a intentarlo.";
        }
        catch (Exception exception) when (
            exception is HttpRequestException or IOException or UnauthorizedAccessException or
                InvalidDataException or ArgumentException or NotSupportedException)
        {
            if (!_isClosed)
                StatusText.Text = "No se pudo consultar una publicación válida. Comprueba la conexión o avisa al owner.";
            _preview = null;
            Actions.Clear();
            ApplyButton.IsEnabled = false;
        }
        catch (Exception)
        {
            if (!_isClosed)
                StatusText.Text = "Ocurrió un problema inesperado al consultar la publicación.";
            _preview = null;
            Actions.Clear();
            ApplyButton.IsEnabled = false;
        }
        finally
        {
            _isBusy = false;
            _operationCancellation?.Dispose();
            _operationCancellation = null;
            if (!_isClosed)
            {
                RefreshButton.IsEnabled = true;
                CancelButton.IsEnabled = true;
            }
        }
    }

    private async void ApplyButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy || _preview is null)
            return;

        int required = _preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.ReplaceRequired);
        int removals = _preview.Plan.Actions.Count(action => action.Kind == ModpackSyncActionKind.Remove);
        string warning = required > 0 || removals > 0
            ? $"\n\nSe reemplazarán {required} archivo(s) obligatorios y se retirarán {removals} archivo(s)."
            : string.Empty;
        if (MessageBox.Show(
                this,
                $"Se aplicará la versión {_preview.PublishedManifest.Version}.{warning}\n\nLos mods que agregaste tú y los archivos personales se conservarán. Los mods oficiales que hayas modificado también se protegerán; solo se actualizarán o retirarán automáticamente los archivos oficiales que sigan intactos. ¿Continuar?",
                "Confirmar actualización",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        _isBusy = true;
        ApplyButton.IsEnabled = false;
        RefreshButton.IsEnabled = false;
        CancelButton.Content = "Cancelar descarga";
        StatusText.Text = "Preparando archivos…";
        _operationCancellation?.Dispose();
        _operationCancellation = new CancellationTokenSource();
        try
        {
            var progress = new Progress<ModpackSyncProgress>(value =>
            {
                if (!_isClosed)
                    StatusText.Text = $"Descargando {value.CompletedFiles}/{value.TotalFiles}: {value.CurrentPath}";
            });
            ModpackSyncResult result = await _coordinator.ApplyAsync(
                _installationDirectory, _preview, progress, _operationCancellation.Token);
            if (!_isClosed)
            {
                StatusText.Text = $"Actualización completada. Se descargaron {result.DownloadedFiles} archivo(s) y se retiraron {result.RemovedFiles}. Copia de recuperación: {result.BackupId}.";
                ApplyButton.IsEnabled = false;
            }
        }
        catch (OperationCanceledException)
        {
            if (!_isClosed)
                StatusText.Text = "La actualización se canceló. El sincronizador intentó restaurar los archivos anteriores.";
        }
        catch (ModpackPlanChangedException)
        {
            if (!_isClosed)
                StatusText.Text = "Los archivos locales cambiaron desde la revisión. Vuelve a consultar antes de aplicar.";
        }
        catch (Exception exception) when (
            exception is HttpRequestException or IOException or UnauthorizedAccessException or
                InvalidDataException or ArgumentException or NotSupportedException)
        {
            if (!_isClosed)
                StatusText.Text = "No se pudo completar la actualización. El launcher intentó conservar o restaurar los archivos anteriores.";
        }
        catch (Exception)
        {
            if (!_isClosed)
                StatusText.Text = "Ocurrió un problema inesperado. Comprueba si la actualización quedó aplicada antes de volver a intentarlo.";
        }
        finally
        {
            _isBusy = false;
            _operationCancellation?.Dispose();
            _operationCancellation = null;
            if (!_isClosed)
            {
                ApplyButton.IsEnabled = false;
                RefreshButton.IsEnabled = true;
                CancelButton.Content = "Cerrar";
                CancelButton.IsEnabled = true;
            }
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e) =>
        _ = RefreshPreviewAsync();

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isBusy)
        {
            _operationCancellation?.Cancel();
            CancelButton.IsEnabled = false;
            StatusText.Text = "Cancelando de forma segura…";
            return;
        }

        Close();
    }

    private static string GetActionLabel(ModpackSyncActionKind kind) => kind switch
    {
        ModpackSyncActionKind.Download => "Descargar / actualizar",
        ModpackSyncActionKind.ReplaceRequired => "Reemplazo obligatorio",
        ModpackSyncActionKind.PreserveLocal => "Conservar cambio personal",
        ModpackSyncActionKind.Remove => "Retirar archivo",
        ModpackSyncActionKind.Keep => "Sin cambios",
        _ => "Acción no reconocida"
    };
}
