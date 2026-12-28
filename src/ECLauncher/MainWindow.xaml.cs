using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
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
    private readonly InstallationSettingsService _settingsService;
    private readonly HttpClient _modpackHttpClient = new();
    private readonly HttpClient _launcherUpdateHttpClient = new() { Timeout = TimeSpan.FromMinutes(15) };
    private readonly CancellationTokenSource _launcherUpdateCancellation = new();
    private readonly LauncherUpdateService _launcherUpdateService;
    private readonly ModpackSyncService _modpackSyncService;
    private readonly ModpackUpdateCoordinator _modpackUpdateCoordinator;
    private MinecraftInstallation? _selectedInstallation;
    private ServerInfo? _selectedServer;
    private JEGameAccount? _authenticatedAccount;
    private MSession? _authenticatedSession;
    private bool _authenticationInProgress;
    private bool _isSidebarCollapsed;
    private bool _isOfflineSession;
    private string? _selectedJavaPath;
    private MinecraftExecutionSettings _executionSettings = new();
    private Process? _gameProcess;
    private string _themeMode = "dark";
    private string _accentColor = "#258BFF";
    private string? _playerAvatarUsername;
    private readonly bool _allowRemotePlayerAvatar;
    private Dictionary<string, string> _serverBackgroundPaths = new(StringComparer.OrdinalIgnoreCase);

    public ObservableCollection<ServerInfo> Servers { get; } =
        new(ServerCatalog.CreateDefault());

    public IReadOnlyList<ServerInfo> PublicServers { get; }

    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];

    public MainWindow(string? settingsPathOverride = null)
    {
        _allowRemotePlayerAvatar = settingsPathOverride is null;
        InitializeComponent();
        PublicServers = Servers.Where(server => !server.IsSecret).ToArray();
        DataContext = this;

        _settingsService = new InstallationSettingsService(_installationService, settingsPathOverride);
        _launcherUpdateService = new LauncherUpdateService(_launcherUpdateHttpClient);
        _modpackSyncService = new ModpackSyncService(_modpackHttpClient);
        _modpackUpdateCoordinator = new ModpackUpdateCoordinator(
            new ModpackManifestClient(_modpackHttpClient),
            new ModpackUpdatePlanner(),
            _modpackSyncService);
        _readinessService = new InstallationReadinessService(_installationService);
        LauncherSettings savedSettings = _settingsService.Load();
        _selectedJavaPath = savedSettings.SelectedJavaPath;
        _executionSettings = new MinecraftExecutionSettings(
            savedSettings.MaximumRamMb, savedSettings.MinimizeOnGameStart);
        _themeMode = savedSettings.ThemeMode;
        _accentColor = savedSettings.AccentColor;
        _serverBackgroundPaths = new Dictionary<string, string>(savedSettings.ServerBackgroundPaths, StringComparer.OrdinalIgnoreCase);
        ApplyTheme();
        UpdateEditionBranding();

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
            server.CanSelect && string.Equals(server.Id, savedSettings.SelectedServerId, StringComparison.Ordinal))
            ?? Servers.FirstOrDefault(server => server.Id == "siege" && server.CanSelect);
        _selectedServer?.SetSelected(true);

        UpdateInstallationLabel();
        UpdateSelectedServerLabel();
        UpdateServerHero();
        UpdateInstallationReadinessLabel();
        UpdateRecoveryButtonReadiness();
        UpdateModpackButtonReadiness();
        UpdateAccountLabel();
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _ = CheckForLauncherUpdateQuietlyAsync();
        JEGameAccount? savedAccount = ReadSavedAccountSafely(
            () => _authenticationService.GetMostRecentAccount(),
            () =>
            {
                AccountStatusText.Text = "No se pudo leer la sesión guardada";
                MicrosoftAccountButton.Content = "Conectar de nuevo";
            });
        if (savedAccount is not null)
        {
            // Prevent a second interactive login from racing the silent token refresh.
            SetAuthenticationBusy(true);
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
            finally
            {
                SetAuthenticationBusy(false);
            }
        }

        var siege = Servers.First(server => server.Id == "siege");
        if (siege.Host is null)
            return;

        try
        {
            var status = await _statusService.QueryAsync(siege.Host, siege.Port);
            siege.SetStatus(status.IsOnline, status.OnlinePlayers, status.MaxPlayers);
        }
        catch (Exception)
        {
            // A status lookup must never prevent the launcher window from finishing startup.
            siege.SetStatus(false);
        }
    }

    private async Task CheckForLauncherUpdateQuietlyAsync()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_launcherUpdateCancellation.Token);
        timeout.CancelAfter(TimeSpan.FromSeconds(12));
        try
        {
            LauncherReleaseInfo? release = await _launcherUpdateService.GetLatestStableReleaseAsync(timeout.Token);
            if (release is not null && release.Version > LauncherUpdateService.CurrentVersion &&
                !Dispatcher.HasShutdownStarted)
            {
                LauncherUpdateButton.Content = "  Actualización disponible";
                LauncherUpdateButton.ToolTip = $"Nueva versión {release.TagName}. Haz clic para descargarla.";
            }
        }
        catch (OperationCanceledException)
        {
            // Closing the launcher cancels the background request without showing an error.
        }
        catch (Exception)
        {
            // Offline startup or a temporary GitHub outage must not affect launcher startup.
        }
    }

    private static T? ReadSavedAccountSafely<T>(
        Func<T?> readAccount,
        Action onReadFailure) where T : class
    {
        try
        {
            return readAccount();
        }
        catch (Exception)
        {
            // A damaged or inaccessible account cache must not prevent the launcher from opening.
            onReadFailure();
            return null;
        }
    }

    private async void MicrosoftAccountButton_Click(object sender, RoutedEventArgs e)
    {
        if (_authenticationInProgress)
            return;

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
        catch (Exception)
        {
            if (_authenticatedSession is null)
                AccountStatusText.Text = "No se pudo conectar";
            else
                UpdateAccountLabel();
            MessageBox.Show(
                "No se pudo completar el inicio de sesión Microsoft. Comprueba la conexión, la configuración de la aplicación y que la cuenta tenga acceso a Minecraft Java. El acceso se realiza mediante el navegador predeterminado de Windows.",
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
        catch (Exception)
        {
            MessageBox.Show(
                "No se pudo cerrar la sesión guardada. Comprueba la conexión e inténtalo de nuevo.",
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

    private void SetAuthenticationBusy(bool busy)
    {
        _authenticationInProgress = busy;
        MicrosoftAccountButton.IsEnabled = !busy;
        SignOutButton.IsEnabled = !busy && (_authenticatedAccount is not null || _isOfflineSession);
        UpdatePlayButtonReadiness();
        if (busy)
            MicrosoftAccountButton.Content = "Conectando…";
        else
            UpdateAccountLabel();
    }

    private void UpdateAccountLabel()
    {
        string? playerName = _authenticatedSession?.Username;
        if (_isOfflineSession && _authenticatedSession is not null)
        {
            AccountStatusText.Text = $"Offline (local) · {_authenticatedSession.Username}";
            MicrosoftAccountButton.Content = "Conectar Microsoft";
            SignOutButton.Content = "Salir";
            SignOutButton.IsEnabled = true;
        }
        else if (_authenticatedSession is not null && _authenticatedAccount is not null)
        {
            AccountStatusText.Text = $"Conectado como {_authenticatedSession.Username}";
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

        PlayerNameText.Text = string.IsNullOrWhiteSpace(playerName) ? "Invitado" : playerName;
        if (string.IsNullOrWhiteSpace(playerName))
        {
            _playerAvatarUsername = null;
            PlayerHeadImage.Source = null;
            PlayerHeadImage.Visibility = Visibility.Collapsed;
            PlayerHeadFallbackText.Text = "?";
            PlayerHeadFallbackText.Visibility = Visibility.Visible;
        }
        else if (!_allowRemotePlayerAvatar)
        {
            _playerAvatarUsername = playerName;
            PlayerHeadImage.Source = null;
            PlayerHeadImage.Visibility = Visibility.Collapsed;
            PlayerHeadFallbackText.Text = playerName[..1].ToUpperInvariant();
            PlayerHeadFallbackText.Visibility = Visibility.Visible;
        }
        else if (!string.Equals(_playerAvatarUsername, playerName, StringComparison.OrdinalIgnoreCase))
        {
            _playerAvatarUsername = playerName;
            PlayerHeadImage.Source = null;
            PlayerHeadImage.Visibility = Visibility.Collapsed;
            PlayerHeadFallbackText.Text = playerName[..1].ToUpperInvariant();
            PlayerHeadFallbackText.Visibility = Visibility.Visible;
            _ = LoadPlayerHeadAsync(playerName);
        }

        UpdatePlayButtonReadiness();
    }

    private async Task LoadPlayerHeadAsync(string playerName)
    {
        try
        {
            string url = $"https://minotar.net/helm/{Uri.EscapeDataString(playerName)}/64.png";
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
            byte[] imageBytes = await _modpackHttpClient.GetByteArrayAsync(url, timeout.Token);
            using var stream = new MemoryStream(imageBytes);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();

            if (!string.Equals(_playerAvatarUsername, playerName, StringComparison.OrdinalIgnoreCase))
                return;

            PlayerHeadImage.Source = bitmap;
            PlayerHeadImage.Visibility = Visibility.Visible;
            PlayerHeadFallbackText.Visibility = Visibility.Collapsed;
        }
        catch (Exception)
        {
            if (!string.Equals(_playerAvatarUsername, playerName, StringComparison.OrdinalIgnoreCase))
                return;

            PlayerHeadImage.Source = null;
            PlayerHeadImage.Visibility = Visibility.Collapsed;
            PlayerHeadFallbackText.Visibility = Visibility.Visible;
        }
    }

    private void AccountButton_Click(object sender, RoutedEventArgs e)
    {
        AccountPopup.IsOpen = !AccountPopup.IsOpen;
    }

    private void SidebarToggleButton_Click(object sender, RoutedEventArgs e)
    {
        _isSidebarCollapsed = !_isSidebarCollapsed;
        SidebarColumn.Width = new GridLength(_isSidebarCollapsed ? 76 : 220);
        SidebarContent.Margin = _isSidebarCollapsed
            ? new Thickness(8, 24, 8, 18)
            : new Thickness(18, 24, 18, 18);
        BrandHeaderGrid.ColumnDefinitions[0].Width = new GridLength(_isSidebarCollapsed ? 40 : 48);
        BrandHeaderGrid.ColumnDefinitions[1].Width = new GridLength(_isSidebarCollapsed ? 0 : 1, GridUnitType.Star);
        BrandHeaderGrid.ColumnDefinitions[2].Width = new GridLength(_isSidebarCollapsed ? 24 : 28);
        LauncherLogoMark.Width = _isSidebarCollapsed ? 36 : 44;
        LauncherLogoMark.Height = _isSidebarCollapsed ? 36 : 44;
        BrandTextPanel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        SidebarToggleButton.Content = _isSidebarCollapsed ? "›" : "‹";
        SidebarToggleButton.ToolTip = _isSidebarCollapsed ? "Expandir panel lateral" : "Contraer panel lateral";
        SidebarToggleButton.Width = _isSidebarCollapsed ? 24 : 26;
        SidebarActiveIndicator.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;

        SetSidebarNavigationCollapsed(ServersNavLabel, ServersNavGlyph, ServersNavigationButton);
        SetSidebarNavigationCollapsed(InstallationsNavLabel, InstallationsNavGlyph, InstallationsNavigationButton);
        SetSidebarNavigationCollapsed(AppearanceNavLabel, AppearanceNavGlyph, AppearanceNavigationButton);
        SetSidebarNavigationCollapsed(ExecutionNavLabel, ExecutionNavGlyph, ExecutionNavigationButton);
        SetSidebarNavigationCollapsed(UpdateNavLabel, UpdateNavGlyph, LauncherUpdateButton);
        SetSidebarNavigationCollapsed(RecoveryNavLabel, RecoveryNavGlyph, RecoveryButton);
        SidebarVersionPanel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
    }

    private void SetSidebarNavigationCollapsed(
        FrameworkElement label,
        FrameworkElement glyph,
        Button button)
    {
        label.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        glyph.Visibility = _isSidebarCollapsed ? Visibility.Visible : Visibility.Collapsed;
        button.Padding = _isSidebarCollapsed ? new Thickness(0) : new Thickness(14, 7, 14, 7);
        button.HorizontalContentAlignment = _isSidebarCollapsed
            ? HorizontalAlignment.Center
            : HorizontalAlignment.Stretch;
    }

    private void SelectServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ServerInfo server } || !server.CanSelect)
            return;

        _selectedServer?.SetSelected(false);
        _selectedServer = server;
        _selectedServer.SetSelected(true);
        UpdateSelectedServerLabel();
        UpdateServerHero();
        UpdateInstallationReadinessLabel();
        UpdateRecoveryButtonReadiness();
        UpdateModpackButtonReadiness();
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
        UpdateRecoveryButtonReadiness();
        UpdateModpackButtonReadiness();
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

        SelectedServerText.Text = $"{_selectedServer.Name} · PREPARACIÓN PENDIENTE";
        if (string.IsNullOrWhiteSpace(_selectedServer.Host))
        {
            SelectedServerDetailsText.Text = "Todavía estamos preparando esta experiencia.";
        }
        else if (_selectedServer.LaunchProfile is null)
        {
            SelectedServerDetailsText.Text =
                "La dirección está configurada. Falta confirmar la versión y el modpack.";
        }
        else
        {
            SelectedServerDetailsText.Text =
                "El perfil está configurado, pero el inicio todavía no está disponible.";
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
        UpdatePlayButtonReadiness();
    }

    private void SaveSettings()
    {
        try
        {
            _settingsService.Save(
                Installations, _selectedInstallation, _selectedServer?.Id, _selectedJavaPath,
                _themeMode, _accentColor, _serverBackgroundPaths, _executionSettings);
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

    private void LauncherUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new LauncherUpdateWindow(_launcherUpdateService) { Owner = this };
        dialog.ShowDialog();
    }

    private void ExecutionButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExecutionSettingsWindow(_executionSettings) { Owner = this };
        if (dialog.ShowDialog() != true)
            return;

        _executionSettings = dialog.SelectedSettings;
        SaveSettings();
    }

    private async void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (!PlayButton.IsEnabled || _selectedServer is null ||
            _selectedInstallation is null || _authenticatedSession is null)
            return;

        var request = new MinecraftLaunchRequest(
            _selectedServer,
            _selectedInstallation,
            _authenticatedSession,
            _isOfflineSession ? LaunchSessionKind.OfflineLocal : LaunchSessionKind.Microsoft,
            _authenticatedAccount,
            _executionSettings.MaximumRamMb,
            _selectedJavaPath);

        try
        {
            PlayButton.IsEnabled = false;
            var coordinator = new MinecraftLaunchCoordinator(
                new MinecraftLaunchService(new MinecraftInstallationService()),
                new MinecraftProcessRunner());
            _gameProcess = await coordinator.LaunchAsync(
                request,
                _executionSettings,
                () => WindowState = WindowState.Minimized);

            _gameProcess.EnableRaisingEvents = true;
            _gameProcess.Exited += GameProcess_Exited;
            if (_gameProcess.HasExited)
                GameProcess_Exited(_gameProcess, EventArgs.Empty);
        }
        catch (LaunchBlockedException exception)
        {
            MessageBox.Show(exception.Message, "No se puede iniciar Minecraft",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"No se pudo iniciar Minecraft. {exception.Message}",
                "Error al iniciar",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
        finally
        {
            UpdatePlayButtonReadiness();
        }
    }

    private void UpdatePlayButtonReadiness()
    {
        bool serverReady = _selectedServer is
            { CanSelect: true, IsSecret: false, LaunchProfile: not null } &&
            !string.IsNullOrWhiteSpace(_selectedServer.Host) &&
            _selectedServer.Port > 0;
        bool installationReady = _selectedServer is not null &&
            _selectedInstallation is not null &&
            _readinessService.Check(_selectedInstallation, _selectedServer).IsReadyForSelectedServer;
        bool accountReady = _authenticatedSession is not null &&
            (_selectedServer?.RequiresMicrosoftAuthentication != true ||
             (!_isOfflineSession && _authenticatedAccount is not null));
        bool processRunning = _gameProcess is not null && !_gameProcess.HasExited;

        PlayButton.IsEnabled = serverReady && installationReady && accountReady &&
            !_authenticationInProgress && !processRunning;
        PlayButton.ToolTip = PlayButton.IsEnabled
            ? "Iniciar Minecraft con la configuración seleccionada."
            : "Falta una cuenta válida, una instalación lista o un perfil de servidor verificado.";
    }

    private void GameProcess_Exited(object? sender, EventArgs e)
    {
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (_gameProcess is not null)
            {
                _gameProcess.Exited -= GameProcess_Exited;
                _gameProcess.Dispose();
                _gameProcess = null;
            }

            if (WindowState == WindowState.Minimized)
                WindowState = WindowState.Normal;
            UpdatePlayButtonReadiness();
        }));
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_gameProcess is not null)
        {
            _gameProcess.Exited -= GameProcess_Exited;
            _gameProcess.Dispose();
            _gameProcess = null;
        }

        _launcherUpdateCancellation.Cancel();
        _launcherUpdateCancellation.Dispose();
        _launcherUpdateHttpClient.Dispose();
        _modpackHttpClient.Dispose();
    }

    private void UpdateModpackButtonReadiness()
    {
        bool hasEndpoint = _selectedServer is
            { CanSelect: true, IsSecret: false, ManifestUri: not null };
        bool hasInstallation = _selectedInstallation is not null &&
            Directory.Exists(_selectedInstallation.GameDirectory);

        UpdateModpackButton.Visibility = hasEndpoint ? Visibility.Visible : Visibility.Collapsed;
        UpdateModpackButton.IsEnabled = hasEndpoint && hasInstallation;
        UpdateModpackButton.ToolTip = hasEndpoint
            ? "Consultar la versión publicada y revisar los cambios antes de aplicarlos."
            : "El owner todavía no ha publicado una dirección de manifiesto para este servidor.";
    }

    private void UpdateModpackButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedServer?.ManifestUri is not Uri manifestUri ||
            _selectedInstallation is null ||
            !Directory.Exists(_selectedInstallation.GameDirectory))
            return;

        var dialog = new ModpackUpdateWindow(
            _selectedInstallation.GameDirectory,
            _selectedServer.Id,
            _selectedServer.Name,
            manifestUri,
            _modpackUpdateCoordinator)
        {
            Owner = this
        };
        dialog.ShowDialog();
    }

    private void UpdateRecoveryButtonReadiness()
    {
        RecoveryButton.IsEnabled = _selectedServer is { CanSelect: true, IsSecret: false } &&
            _selectedInstallation is not null &&
            Directory.Exists(_selectedInstallation.GameDirectory);
    }

    private void RecoveryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedServer is null || _selectedInstallation is null)
            return;

        var dialog = new ModpackRecoveryWindow(
            _selectedInstallation.GameDirectory,
            _selectedServer.Id,
            _selectedServer.Name,
            _modpackSyncService)
        {
            Owner = this
        };
        dialog.ShowDialog();
    }

    private void AppearanceButton_Click(object sender, RoutedEventArgs e)
    {
        string? backgroundPath = _selectedServer is not null &&
            _serverBackgroundPaths.TryGetValue(_selectedServer.Id, out string? savedPath)
                ? savedPath
                : null;
        var dialog = new AppearanceWindow(
            _themeMode,
            _accentColor,
            _selectedServer?.Id,
            _selectedServer?.Name,
            backgroundPath)
        {
            Owner = this
        };

        ApplyAppearanceDialogResult(dialog, dialog.ShowDialog() == true);
    }

    private void ApplyAppearanceDialogResult(AppearanceWindow dialog, bool accepted)
    {
        if (!accepted)
            return;

        _themeMode = dialog.SelectedThemeMode;
        _accentColor = dialog.SelectedAccentColor;
        if (_selectedServer is not null)
        {
            if (dialog.ResetBackground)
                _serverBackgroundPaths.Remove(_selectedServer.Id);
            else if (!string.IsNullOrWhiteSpace(dialog.SelectedBackgroundPath))
                _serverBackgroundPaths[_selectedServer.Id] = dialog.SelectedBackgroundPath;
        }

        ApplyTheme();
        UpdateServerHero();
        SaveSettings();
    }

    private void ApplyTheme()
    {
        bool light = _themeMode == "light";
        var colors = new Dictionary<string, string>
        {
            ["WindowBrush"] = light ? "#EAF1F8" : "#071321",
            ["PanelBrush"] = light ? "#FFFFFF" : "#101F32",
            ["PanelSoftBrush"] = light ? "#E1EAF4" : "#172B43",
            ["TextBrush"] = light ? "#172333" : "#F4F8FF",
            ["MutedBrush"] = light ? "#5D6B7A" : "#9DB0C7",
            ["SidebarBrush"] = light ? "#DCEAF7" : "#0A2038",
            ["BorderBrush"] = light ? "#C3D2E1" : "#203A56",
            ["InputBrush"] = light ? "#FFFFFF" : "#0D1B2B",
            ["InputBorderBrush"] = light ? "#B8C9DA" : "#294A6A",
            ["SelectedBrush"] = light ? "#D6E8F8" : "#153B60",
            ["HeroBrush"] = light ? "#DCEAF7" : "#102C49",
            ["HeroBorderBrush"] = light ? "#B3CBE0" : "#23669A",
            ["HeroTextBrush"] = light ? "#31475B" : "#BBD4EB",
            ["ButtonPressedBrush"] = light ? "#C6DDED" : "#1C4770",
            ["WarningBrush"] = light ? "#986A1B" : "#F0C879",
            ["AccentBrush"] = _accentColor,
            ["EditionBrush"] = SeasonalBrandingService.GetBrandColor(DateOnly.FromDateTime(DateTime.Now), _accentColor)
        };
        foreach ((string key, string value) in colors)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));
            brush.Freeze();
            Application.Current.Resources[key] = brush;
        }
    }

    private void UpdateEditionBranding()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        BrandEditionText.Text = SeasonalBrandingService.GetBrandLabel(today);
        WelcomeSubtitleText.Text = SeasonalBrandingService.GetWelcomeSubtitle(today);
    }

    private void UpdateServerHero()
    {
        bool isSiege = _selectedServer?.Id == "siege";
        ServerHeroEyebrowText.Text = isSiege
            ? "EXPERIENCIA  /  SUPERVIVENCIA TÁCTICA"
            : _selectedServer is null ? "BIENVENIDO A ETERNAL CRAFT" : $"ETERNAL CRAFT  //  {_selectedServer.Name}";
        ServerHeroTitleText.Text = isSiege
            ? "SIEGE"
            : _selectedServer?.Name ?? "Una comunidad. Distintas aventuras.";
        ServerHeroDescriptionText.Text = isSiege
            ? "Sobrevive, coordina a tu equipo y resiste en Dummies vs Noobs."
            : _selectedServer?.Description ?? "Selecciona tu experiencia y continúa donde quieras.";
        ServerHeroMarkText.Text = isSiege ? "S" : _selectedServer?.Name.FirstOrDefault().ToString() ?? "EC";
        ServerHeroTitleText.Foreground = isSiege
            ? new SolidColorBrush(Color.FromRgb(230, 198, 132))
            : (Brush)Application.Current.Resources["TextBrush"];

        ImageSource? background = null;
        if (_selectedServer is not null &&
            _serverBackgroundPaths.TryGetValue(_selectedServer.Id, out string? customPath) &&
            !string.IsNullOrWhiteSpace(customPath))
        {
            if (customPath.StartsWith("pack://application:,,,/", StringComparison.OrdinalIgnoreCase))
                background = LoadBackgroundImage(new Uri(customPath, UriKind.Absolute));
            else if (File.Exists(customPath))
                background = LoadBackgroundImage(new Uri(Path.GetFullPath(customPath), UriKind.Absolute));
        }

        if (background is null && isSiege)
        {
            background = LoadBackgroundImage(new Uri(
                "pack://application:,,,/ECLauncher;component/Resources/ServerBackgrounds/Dvn/night_operation.png",
                UriKind.Absolute));
        }

        ServerHeroImage.Source = background;
        ServerHeroImage.Visibility = background is null ? Visibility.Collapsed : Visibility.Visible;
        ServerHeroImage.Opacity = _themeMode == "light" ? 0.78 : 0.94;
        ServerHeroScrim.Background = new SolidColorBrush(_themeMode == "light"
            ? Color.FromArgb(105, 238, 244, 249)
            : Color.FromArgb(82, 7, 14, 24));
        ServerHeroMark.Background = (Brush)Application.Current.Resources["SelectedBrush"];
        ServerHeroBorder.BorderBrush = (Brush)Application.Current.Resources["HeroBorderBrush"];
    }

    private static BitmapImage? LoadBackgroundImage(Uri uri)
    {
        try
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.DecodePixelWidth = 1600;
            image.UriSource = uri;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or NotSupportedException or
                FormatException or InvalidOperationException or ArgumentException or System.Security.SecurityException)
        {
            // A damaged or inaccessible custom image must not prevent the launcher from opening.
            return null;
        }
    }
}
