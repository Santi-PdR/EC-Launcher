using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using CmlLib.Core.Auth;
using ECLauncher.Models;
using ECLauncher.Services;
using CmlLib.Core.Auth.Microsoft.Sessions;

namespace ECLauncher;

public partial class MainWindow : Window
{
    private readonly MinecraftStatusService _statusService = new();
    private readonly InstallationDiscoveryService _installationService = new();
    private readonly InstallationReadinessService _readinessService;
    private readonly MicrosoftAuthenticationService _authenticationService = new();
    private readonly OfflineSessionService _offlineSessionService = new();
    private readonly WebView2RuntimeService _webView2RuntimeService = new();
    private WebView2RuntimeStatus _webView2Status = new(false, null, null);
    private readonly InstallationSettingsService _settingsService;
    private MinecraftInstallation? _selectedInstallation;
    private ServerInfo? _selectedServer;
    private JEGameAccount? _authenticatedAccount;
    private MSession? _authenticatedSession;
    private bool _authenticationInProgress;
    private bool _isOfflineSession;
    private string? _selectedJavaPath;

    public ObservableCollection<ServerInfo> Servers { get; } =
        new(ServerCatalog.CreateDefault());

    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];

    public MainWindow(string? settingsPathOverride = null)
    {
        InitializeComponent();
        DataContext = this;

        _settingsService = new InstallationSettingsService(_installationService, settingsPathOverride);
        _readinessService = new InstallationReadinessService(_installationService);
        LauncherSettings savedSettings = _settingsService.Load();
        _selectedJavaPath = savedSettings.SelectedJavaPath;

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

        _selectedServer = Servers.FirstOrDefault(server =>
            server.CanSelect && string.Equals(server.Id, savedSettings.SelectedServerId, StringComparison.Ordinal));
        _selectedServer?.SetSelected(true);

        UpdateInstallationLabel();
        UpdateSelectedServerLabel();
        UpdateInstallationReadinessLabel();
        UpdateAccountLabel();
        UpdateWebView2Status();
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateWebView2Status();
        JEGameAccount? savedAccount = _authenticationService.GetMostRecentAccount();
        if (savedAccount is not null)
        {
            AccountStatusText.Text = "Comprobando sesión guardada…";
            try
            {
                _authenticatedSession = await _authenticationService.AuthenticateSilentlyAsync(savedAccount);
                _authenticatedAccount = savedAccount;
                _isOfflineSession = false;
                UpdateAccountLabel();
            }
            catch (Exception)
            {
                _authenticatedAccount = savedAccount;
                _authenticatedSession = null;
                _isOfflineSession = false;
                AccountStatusText.Text = "La sesión necesita reconectarse";
                MicrosoftAccountButton.Content = "Conectar de nuevo";
                SignOutButton.IsEnabled = true;
            }
        }

        var siege = Servers.First(server => server.Id == "siege");
        if (siege.Host is null)
            return;

        var status = await _statusService.QueryAsync(siege.Host, siege.Port);
        siege.SetStatus(status.IsOnline, status.OnlinePlayers, status.MaxPlayers);
    }

    private async void MicrosoftAccountButton_Click(object sender, RoutedEventArgs e)
    {
        if (_authenticationInProgress)
            return;

        UpdateWebView2Status();
        if (!_webView2Status.IsAvailable)
        {
            MessageBox.Show(
                "Para conectar una cuenta Microsoft se necesita Microsoft Edge WebView2 Runtime. Instala el componente con el botón que aparece debajo y vuelve a intentarlo.",
                "Falta WebView2 Runtime",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        SetAuthenticationBusy(true);
        try
        {
            _authenticatedSession = await _authenticationService.AuthenticateInteractivelyAsync();
            _authenticatedAccount = _authenticationService.GetMostRecentAccount();
            _isOfflineSession = false;
            UpdateAccountLabel();
        }
        catch (OperationCanceledException)
        {
            if (_authenticatedSession is null)
                AccountStatusText.Text = "Inicio de sesión cancelado";
            else
                UpdateAccountLabel();
        }
        catch (Exception exception)
        {
            if (_authenticatedSession is null)
                AccountStatusText.Text = "No se pudo conectar";
            else
                UpdateAccountLabel();
            MessageBox.Show(
                "No se pudo completar el inicio de sesión Microsoft. Comprueba la conexión y que la cuenta tenga acceso a Minecraft Java. Este flujo necesita Microsoft Edge WebView2 Runtime instalado.\n\nDetalle: " + exception.Message,
                "Error de inicio de sesión",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        finally
        {
            SetAuthenticationBusy(false);
        }
    }

    private async void SignOutButton_Click(object sender, RoutedEventArgs e)
    {
        if (_authenticationInProgress)
            return;

        if (_isOfflineSession)
        {
            _authenticatedSession = null;
            _authenticatedAccount = null;
            _isOfflineSession = false;
            UpdateAccountLabel();
            return;
        }

        if (_authenticatedAccount is null)
            return;

        SetAuthenticationBusy(true);
        try
        {
            await _authenticationService.SignOutAsync(_authenticatedAccount);
            _authenticatedAccount = null;
            _authenticatedSession = null;
            _isOfflineSession = false;
            UpdateAccountLabel();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "No se pudo cerrar la sesión guardada.\n\nDetalle: " + exception.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        finally
        {
            SetAuthenticationBusy(false);
        }
    }

    private void OfflineSessionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_authenticationInProgress)
            return;

        try
        {
            _authenticatedSession = _offlineSessionService.CreateSession(OfflineUsernameTextBox.Text);
            _authenticatedAccount = null;
            _isOfflineSession = true;
            UpdateAccountLabel();
        }
        catch (ArgumentException exception)
        {
            MessageBox.Show(
                exception.Message,
                "Nombre offline no válido",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            OfflineUsernameTextBox.Focus();
            OfflineUsernameTextBox.SelectAll();
        }
    }

    private void UpdateWebView2Status()
    {
        _webView2Status = _webView2RuntimeService.Check();
        if (_webView2Status.IsAvailable)
        {
            WebView2StatusText.Text = $"Componente Microsoft listo · {_webView2Status.Version}";
            InstallWebView2Button.Visibility = Visibility.Collapsed;
        }
        else
        {
            WebView2StatusText.Text = "Falta Microsoft Edge WebView2 Runtime para iniciar sesión.";
            InstallWebView2Button.Visibility = Visibility.Visible;
        }
    }

    private void InstallWebView2Button_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo(
                "https://developer.microsoft.com/microsoft-edge/webview2/")
            {
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "No se pudo abrir la página oficial de WebView2. Puedes abrirla manualmente desde el navegador.\n\n" + exception.Message,
                "No se pudo abrir el enlace",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void SetAuthenticationBusy(bool busy)
    {
        _authenticationInProgress = busy;
        MicrosoftAccountButton.IsEnabled = !busy;
        SignOutButton.IsEnabled = !busy && (_authenticatedAccount is not null || _isOfflineSession);
        MicrosoftAccountButton.Content = busy
            ? "Conectando…"
            : _authenticatedSession is null || _isOfflineSession ? "Conectar Microsoft" : "Cambiar cuenta";
    }

    private void UpdateAccountLabel()
    {
        if (_isOfflineSession && _authenticatedSession is not null)
        {
            AccountStatusText.Text = $"Offline (local) · {_authenticatedSession.Username}";
            MicrosoftAccountButton.Content = "Conectar Microsoft";
            SignOutButton.Content = "Salir";
            SignOutButton.IsEnabled = true;
        }
        else if (_authenticatedSession is not null && _authenticatedAccount is not null)
        {
            AccountStatusText.Text = _authenticatedSession.Username;
            MicrosoftAccountButton.Content = "Cambiar cuenta";
            SignOutButton.Content = "Salir";
            SignOutButton.IsEnabled = true;
        }
        else
        {
            AccountStatusText.Text = _authenticatedAccount is null ? "Sin iniciar sesión" : "La sesión necesita reconectarse";
            MicrosoftAccountButton.Content = _authenticatedAccount is null ? "Conectar cuenta" : "Conectar de nuevo";
            SignOutButton.Content = "Salir";
            SignOutButton.IsEnabled = _authenticatedAccount is not null;
        }
    }

    private void SelectServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ServerInfo server } || !server.CanSelect)
            return;

        _selectedServer?.SetSelected(false);
        _selectedServer = server;
        _selectedServer.SetSelected(true);
        UpdateSelectedServerLabel();
        UpdateInstallationReadinessLabel();
        SaveSettings();
    }

    private void InstallationsButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InstallationsWindow(Installations, _selectedInstallation, _installationService, _selectedServer, _selectedJavaPath)
        {
            Owner = this
        };

        if (dialog.ShowDialog() != true || dialog.SelectedInstallation is null)
            return;

        ApplyInstallationSelection(dialog.Installations, dialog.SelectedInstallation, dialog.SelectedJavaPath);
    }

    private void ApplyInstallationSelection(
        IEnumerable<MinecraftInstallation> dialogInstallations,
        MinecraftInstallation selectedInstallation,
        string? selectedJavaPath)
    {
        foreach (MinecraftInstallation installation in dialogInstallations)
        {
            if (!Installations.Any(item => string.Equals(
                    item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase)))
            {
                Installations.Add(installation);
            }
        }

        _selectedInstallation = Installations.FirstOrDefault(item => string.Equals(
            item.GameDirectory, selectedInstallation.GameDirectory, StringComparison.OrdinalIgnoreCase));
        _selectedJavaPath = string.IsNullOrWhiteSpace(selectedJavaPath) ? null : selectedJavaPath;
        UpdateInstallationLabel();
        UpdateInstallationReadinessLabel();
        SaveSettings();
    }

    private void UpdateSelectedServerLabel()
    {
        if (_selectedServer is null)
        {
            SelectedServerText.Text = "Ningún servidor seleccionado";
            SelectedServerDetailsText.Text = "Selecciona un servidor para consultar sus requisitos.";
            return;
        }

        SelectedServerText.Text = $"{_selectedServer.Name} seleccionado";
        if (string.IsNullOrWhiteSpace(_selectedServer.Host))
        {
            SelectedServerDetailsText.Text = "La dirección de este servidor todavía no está configurada.";
        }
        else if (_selectedServer.LaunchProfile is null)
        {
            SelectedServerDetailsText.Text =
                $"Dirección: {_selectedServer.Host}:{_selectedServer.Port} · Versión y loader pendientes de confirmar.";
        }
        else
        {
            SelectedServerDetailsText.Text =
                $"Dirección: {_selectedServer.Host}:{_selectedServer.Port} · Perfil configurado; inicio todavía no habilitado.";
        }
    }

    private void UpdateInstallationReadinessLabel()
    {
        InstallationReadiness readiness = _readinessService.Check(_selectedInstallation, _selectedServer);
        InstallationReadinessText.Text = readiness.Message;
        InstallationReadinessText.Foreground = readiness.IsReadyForSelectedServer
            ? System.Windows.Media.Brushes.LightGreen
            : readiness.IsRecognized
                ? System.Windows.Media.Brushes.Khaki
                : System.Windows.Media.Brushes.Salmon;
    }

    private void SaveSettings()
    {
        try
        {
            _settingsService.Save(Installations, _selectedInstallation, _selectedServer?.Id, _selectedJavaPath);
        }
        catch (IOException)
        {
            MessageBox.Show(
                "La selección se aplicó, pero no se pudieron guardar las preferencias.",
                "No se pudo guardar",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show(
                "Windows no permitió guardar las preferencias. La selección solo se conservará durante esta sesión.",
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
