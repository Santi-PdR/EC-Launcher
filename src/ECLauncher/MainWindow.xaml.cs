using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using System.Windows.Resources;
using System.Windows.Threading;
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
    private readonly PlayerStatisticsService _playerStatistics = new();
    private MinecraftInstallation? _selectedInstallation;
    private ServerInfo? _selectedServer;
    private JEGameAccount? _authenticatedAccount;
    private MSession? _authenticatedSession;
    private bool _authenticationInProgress;
    private bool _isSidebarCollapsed = true;
    private bool _isOfflineSession;
    private string? _selectedJavaPath;
    private MinecraftExecutionSettings _executionSettings = new();
    private Process? _gameProcess;
    private string _accentColor = "#258BFF";
    private bool _reduceMotion;
    private string? _playerAvatarUsername;
    private readonly bool _allowRemotePlayerAvatar;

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
        HomeRamSlider.Value = _executionSettings.MaximumRamMb;
        UpdateHomeRamLabel();
        _accentColor = savedSettings.AccentColor;
        _reduceMotion = savedSettings.ReduceMotion;
        ApplyTheme();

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
        UpdateInstanceDetails();
        _ = LoadServerHeroImageAsync();
        _ = LoadExperienceCardArtworksAsync();
        UpdateInstallationReadinessLabel();
        UpdateRecoveryButtonReadiness();
        UpdateModpackButtonReadiness();
        UpdateAccountLabel();
        // Start with readable navigation labels, like SKlauncher 4's modern layout.
        SidebarToggleButton_Click(this, new RoutedEventArgs());
        Loaded += MainWindow_Loaded;
        Closing += MainWindow_Closing;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        _ = LoadServerHeroImageAsync();
        _ = LoadExperienceCardArtworksAsync();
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

    private int _heroImageRequestId;

    private async Task LoadExperienceCardArtworksAsync()
    {
        var sources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["siege"] = "https://tr.rbxcdn.com/180DAY-7dfaac86ba73f94ba298a0bb6000f2e8/768/432/Image/Jpeg/noFilter",
            ["ghouls"] = "https://i.ytimg.com/vi/MHwirLp-tF4/maxresdefault.jpg"
        };

        foreach (ServerInfo server in PublicServers)
        {
            if (!sources.TryGetValue(server.Id, out string? imageUrl))
                continue;

            try
            {
                byte[] bytes = await _modpackHttpClient.GetByteArrayAsync(
                    imageUrl, _launcherUpdateCancellation.Token);
                using var stream = new MemoryStream(bytes);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.DecodePixelWidth = 240;
                bitmap.EndInit();
                bitmap.Freeze();
                server.SetCardArtwork(bitmap);
            }
            catch (Exception exception) when (
                exception is HttpRequestException or TaskCanceledException or
                IOException or InvalidOperationException)
            {
                // Si el arte remoto no está disponible, se conserva la tarjeta tipográfica.
            }
        }
    }

    private async Task LoadServerHeroImageAsync()
    {
        int requestId = Interlocked.Increment(ref _heroImageRequestId);
        string[] imageSources = _selectedServer?.Id switch
        {
            "siege" =>
            [
                "https://tr.rbxcdn.com/180DAY-7dfaac86ba73f94ba298a0bb6000f2e8/768/432/Image/Jpeg/noFilter",
                "https://tr.rbxcdn.com/180DAY-d76bd43f57b5b6d3f9fab022d1fdf084/768/432/Image/Jpeg/noFilter"
            ],
            "ghouls" =>
            [
                "https://i.ytimg.com/vi/MHwirLp-tF4/maxresdefault.jpg"
            ],
            _ => []
        };

        if (imageSources.Length == 0)
        {
            ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, null);
            ServerHeroImage.Source = null;
            ServerHeroImage.Opacity = 0;
            return;
        }

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        foreach (string imageUrl in imageSources)
        {
            try
            {
                byte[] imageBytes = await _modpackHttpClient.GetByteArrayAsync(imageUrl, timeout.Token);
                using var stream = new MemoryStream(imageBytes);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();

                if (Dispatcher.HasShutdownStarted || requestId != Volatile.Read(ref _heroImageRequestId))
                    return;

                ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, null);
                ServerHeroImage.Source = bitmap;
                if (_reduceMotion)
                {
                    ServerHeroImage.Opacity = 0.88;
                    return;
                }

                ServerHeroImage.BeginAnimation(
                    UIElement.OpacityProperty,
                    new DoubleAnimation(0.12, 0.88, TimeSpan.FromMilliseconds(520))
                    {
                        EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                    });
                return;
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception)
            {
                // Try the next official game image; the hero gradient remains a safe fallback.
            }
        }

        if (!Dispatcher.HasShutdownStarted && requestId == Volatile.Read(ref _heroImageRequestId))
        {
            ServerHeroImage.Source = null;
            ServerHeroImage.Opacity = 0;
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

        PlayerNameText.Text = string.IsNullOrWhiteSpace(playerName) ? "Santi PDR" : playerName;
        PlayerProfileStatusText.Text = _authenticatedSession is null
            ? "Perfil local · Sin sesión"
            : _isOfflineSession ? "Sesión local" : "Cuenta Microsoft";
        if (string.IsNullOrWhiteSpace(playerName))
        {
            _playerAvatarUsername = null;
            PlayerHeadImage.Source = null;
            PlayerHeadImage.Visibility = Visibility.Collapsed;
            PlayerHeadFallbackText.Text = "S";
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
            string url = $"https://minotar.net/helm/{Uri.EscapeDataString(playerName)}/128.png";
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
        SidebarColumn.Width = new GridLength(_isSidebarCollapsed ? 68 : 208);
        SidebarContent.Margin = _isSidebarCollapsed
            ? new Thickness(8, 14, 8, 12)
            : new Thickness(14, 14, 14, 12);
        BrandHeaderGrid.ColumnDefinitions[0].Width = new GridLength(_isSidebarCollapsed ? 34 : 42);
        BrandHeaderGrid.ColumnDefinitions[1].Width = new GridLength(_isSidebarCollapsed ? 0 : 1, GridUnitType.Star);
        BrandHeaderGrid.ColumnDefinitions[2].Width = new GridLength(28);
        LauncherLogoMark.Width = _isSidebarCollapsed ? 32 : 40;
        LauncherLogoMark.Height = _isSidebarCollapsed ? 34 : 44;
        BrandTextPanel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        SidebarToggleButton.Content = _isSidebarCollapsed ? "›" : "‹";
        SidebarToggleButton.ToolTip = _isSidebarCollapsed ? "Expandir panel lateral" : "Contraer panel lateral";
        SidebarToggleButton.Width = 28;
        SidebarActiveIndicator.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        LibrarySectionLabel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        LauncherSectionLabel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;

        SetSidebarNavigationCollapsed(ServersNavLabel, ServersNavGlyph, ServersNavigationButton);
        SetSidebarNavigationCollapsed(InstallationsNavLabel, InstallationsNavGlyph, InstallationsNavigationButton);
        SetSidebarNavigationCollapsed(AppearanceNavLabel, AppearanceNavGlyph, AppearanceNavigationButton);
        SetSidebarNavigationCollapsed(ExecutionNavLabel, ExecutionNavGlyph, ExecutionNavigationButton);
        SetSidebarNavigationCollapsed(UpdateNavLabel, UpdateNavGlyph, LauncherUpdateButton);
        SetSidebarNavigationCollapsed(RecoveryNavLabel, RecoveryNavGlyph, RecoveryButton);
        SidebarVersionPanel.Visibility = Visibility.Visible;
        PlayerNameText.Visibility = Visibility.Visible;
        PlayerProfileStatusText.Visibility = Visibility.Collapsed;
        SidebarVersionLabel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        LauncherVersionText.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        if (_isSidebarCollapsed)
            SidebarServerChoicesPanel.Visibility = Visibility.Collapsed;
    }

    private void SetSidebarNavigationCollapsed(
        FrameworkElement label,
        FrameworkElement glyph,
        Button button)
    {
        label.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        glyph.Visibility = _isSidebarCollapsed ? Visibility.Visible : Visibility.Collapsed;
        button.Padding = _isSidebarCollapsed ? new Thickness(0) : new Thickness(10, 5, 10, 5);
        if (label.Parent is Grid navigationGrid)
            navigationGrid.Width = _isSidebarCollapsed ? 40 : 164;
        button.HorizontalContentAlignment = _isSidebarCollapsed
            ? HorizontalAlignment.Center
            : HorizontalAlignment.Stretch;
    }

    private bool? ShowDialogWithTransition(Window dialog)
    {
        if (!_reduceMotion)
        {
            dialog.Opacity = 0;
            dialog.Loaded += (_, _) => dialog.BeginAnimation(
                Window.OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(170))
                { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
        }
        return dialog.ShowDialog();
    }

    private void SetExperiencePickerVisible(bool visible)
    {
        if (!visible)
        {
            SidebarServerChoicesPanel.BeginAnimation(UIElement.OpacityProperty, null);
            SidebarServerChoicesPanel.Visibility = Visibility.Collapsed;
            SidebarServerChoicesPanel.Opacity = 1;
            return;
        }

        SidebarServerChoicesPanel.Visibility = Visibility.Visible;
        if (_reduceMotion)
        {
            SidebarServerChoicesPanel.Opacity = 1;
            return;
        }
        SidebarServerChoicesPanel.Opacity = 0;
        SidebarServerChoicesPanel.BeginAnimation(
            UIElement.OpacityProperty,
            new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150))
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
    }

    private void ServersNavigationButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isSidebarCollapsed)
            SidebarToggleButton_Click(sender, e);
        // The home screen is now the experience library; do not open a second floating list.
        SetExperiencePickerVisible(false);
    }

    private void ChangeExperience_Click(object sender, RoutedEventArgs e)
    {
        if (_isSidebarCollapsed)
            SidebarToggleButton_Click(sender, e);
        SetExperiencePickerVisible(true);
    }

    private void SelectServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ServerInfo server } || !server.CanSelect)
            return;

        _selectedServer?.SetSelected(false);
        _selectedServer = server;
        _selectedServer.SetSelected(true);
        SetExperiencePickerVisible(false);
        UpdateSelectedServerLabel();
        UpdateServerHero();
        UpdateInstanceDetails();
        _ = LoadServerHeroImageAsync();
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

        if (ShowDialogWithTransition(dialog) != true || dialog.SelectedInstallation is null)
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
                _accentColor, _executionSettings, _reduceMotion);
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
        SelectedInstallationNameText.Text = _selectedInstallation?.Name ?? "Aún no hay una instalación lista";
        RamSummaryText.Text = $"{_executionSettings.MaximumRamMb / 1024d:0.#} GB";
        OpenInstallationFolderButton.IsEnabled = _selectedInstallation is not null &&
            Directory.Exists(_selectedInstallation.GameDirectory);
        UpdateInstanceDetails();
    }

    private void OpenInstallationFolderButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedInstallation is null || !Directory.Exists(_selectedInstallation.GameDirectory))
        {
            MessageBox.Show(
                "Selecciona una instalación cuya carpeta exista.",
                "Carpeta no disponible",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = _selectedInstallation.GameDirectory,
            UseShellExecute = true
        });
    }

    private void LauncherUpdateButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new LauncherUpdateWindow(_launcherUpdateService) { Owner = this };
        ShowDialogWithTransition(dialog);
    }

    private void HomeRamSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (HomeRamValueText is null)
            return;
        UpdateHomeRamLabel();
    }

    private void UpdateHomeRamLabel()
    {
        if (HomeRamValueText is null)
            return;
        double gigabytes = HomeRamSlider.Value / 1024d;
        HomeRamValueText.Text = $"{gigabytes:0.#} GB";
    }

    private void HomeRamSlider_Commit(object sender, RoutedEventArgs e)
    {
        if (!IsInitialized)
            return;
        int ram = (int)Math.Round(HomeRamSlider.Value / 512d) * 512;
        ram = Math.Clamp(ram, 1024, 12288);
        _executionSettings = new MinecraftExecutionSettings(ram, _executionSettings.MinimizeOnGameStart);
        SaveSettings();
    }

    private void ExecutionButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExecutionSettingsWindow(_executionSettings) { Owner = this };
        if (ShowDialogWithTransition(dialog) != true)
            return;

        _executionSettings = dialog.SelectedSettings;
        HomeRamSlider.Value = _executionSettings.MaximumRamMb;
        UpdateHomeRamLabel();
        UpdateInstallationLabel();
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

            _playerStatistics.BeginSession(_selectedServer.Id);
            UpdateInstanceDetails();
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
        PlayButton.Content = processRunning ? "JUGANDO" : _authenticationInProgress ? "CONECTANDO…" : "JUGAR  ›";
        string reason = processRunning ? "Minecraft está en ejecución."
            : _authenticationInProgress ? "Esperando la autenticación de la cuenta."
            : !serverReady ? "Esta experiencia todavía no tiene un perfil de juego y conexión confirmados."
            : !installationReady ? "Selecciona o prepara una instalación compatible."
            : !accountReady ? "Conecta una cuenta Microsoft para iniciar."
            : "Iniciar Minecraft con la configuración seleccionada.";
        PlayButton.ToolTip = reason;
        InstanceStatusText.Text = processRunning ? "Minecraft en ejecución"
            : _authenticationInProgress ? "Conectando cuenta"
            : !serverReady ? "Servidor sin configurar"
            : !installationReady ? "Instalación pendiente"
            : !accountReady ? "Cuenta necesaria"
            : "Listo para jugar";
    }

    private void GameProcess_Exited(object? sender, EventArgs e)
    {
        Dispatcher.BeginInvoke(new Action(() =>
        {
            _playerStatistics.CompleteSession();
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
        ShowDialogWithTransition(dialog);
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
        ShowDialogWithTransition(dialog);
    }

    private void AppearanceButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AppearanceWindow(_accentColor, _reduceMotion) { Owner = this };
        ApplyAppearanceDialogResult(dialog, ShowDialogWithTransition(dialog) == true);
    }

    private void ApplyAppearanceDialogResult(AppearanceWindow dialog, bool accepted)
    {
        if (!accepted)
            return;

        _accentColor = dialog.SelectedAccentColor;
        _reduceMotion = dialog.ReduceMotion;
        ApplyTheme();
        SaveSettings();
    }

    private void ApplyTheme()
    {
        var colors = new Dictionary<string, string>
        {
            ["WindowBrush"] = "#0A111B",
            ["PanelBrush"] = "#111B27",
            ["PanelSoftBrush"] = "#172432",
            ["TextBrush"] = "#F2F5F8",
            ["MutedBrush"] = "#92A0AE",
            ["SidebarBrush"] = "#0D1722",
            ["BorderBrush"] = "#243342",
            ["InputBrush"] = "#101923",
            ["InputBorderBrush"] = "#314454",
            ["SelectedBrush"] = "#18394A",
            ["HeroBrush"] = "#111B27",
            ["HeroBorderBrush"] = "#304655",
            ["HeroTextBrush"] = "#C3D2DC",
            ["ButtonPressedBrush"] = "#24475A",
            ["WarningBrush"] = "#E5C47E",
            ["AccentBrush"] = _accentColor
        };
        foreach ((string key, string value) in colors)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));
            brush.Freeze();
            Application.Current.Resources[key] = brush;
        }
    }

    private void OpenPlayerProfileButton_Click(object sender, RoutedEventArgs e)
    {
        string username = _authenticatedSession?.Username ?? OfflineUsernameTextBox.Text.Trim();
        var names = Servers.Where(server => !server.IsSecret)
            .ToDictionary(server => server.Id, server => server.Name, StringComparer.OrdinalIgnoreCase);
        var dialog = new PlayerProfileWindow(username, _playerStatistics, names, _isOfflineSession ? null : _authenticatedSession) { Owner = this };
        ShowDialogWithTransition(dialog);
        UpdateInstanceDetails();
    }

    private void UpdateInstanceDetails()
    {
        if (!IsInitialized)
            return;

        string profile = _selectedServer?.LaunchProfile is { } launchProfile
            ? $"Minecraft {launchProfile.MinecraftVersion} · {launchProfile.Loader}"
            : "Perfil Minecraft pendiente";
        InstanceVersionText.Text = string.Empty;
        InstancePlaytimeText.Text = string.Empty;
        ModpackStatusText.Text = string.Empty;
        RamSummaryText.Text = $"{_executionSettings.MaximumRamMb / 1024d:0.#} GB";
        OpenInstallationFolderButton.IsEnabled = _selectedInstallation is not null &&
            Directory.Exists(_selectedInstallation.GameDirectory);
        UpdateModpackButtonReadiness();
    }
    private void UpdateServerHero()
    {
        ServerHeroTitleText.Text = _selectedServer?.Name ?? "Experiencias";
        ServerHeroDescriptionText.Text = _selectedServer?.Id switch
        {
            "siege" => "Godspeed, Stronghold 5-5. May the gods bless you in the afterlife.",
            "ghouls" => "Hold the line. The dead are coming.",
            _ => _selectedServer?.Description ?? "Elige una experiencia para empezar."
        };
        ServerHeroUniverseText.Text = _selectedServer?.Id switch
        {
            "siege" => "DUMMIES VS NOOBS",
            "ghouls" => "GUTS & BLACKPOWDER",
            _ => "ETERNAL CRAFT"
        };
        ServerStatusNameText.Text = _selectedServer?.Name ?? "Sin experiencia seleccionada";
        ServerStatusDetailsText.Text = _selectedServer?.Description ?? "Elige una experiencia pública de Eternal Craft.";
        ServerHeroTitleText.Foreground = (Brush)Application.Current.Resources["TextBrush"];
        ServerHeroBorder.BorderBrush = (Brush)Application.Current.Resources["HeroBorderBrush"];
    }
}
