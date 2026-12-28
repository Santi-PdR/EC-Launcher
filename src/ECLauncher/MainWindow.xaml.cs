using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Resources;
using System.Windows.Media.Animation;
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
    private string _themeMode = "dark";
    private string _accentColor = "#258BFF";
    private string _seasonThemeMode = "auto";
    private bool _reduceMotion;
    private string? _playerAvatarUsername;
    private readonly bool _allowRemotePlayerAvatar;
    private Dictionary<string, string> _serverBackgroundPaths = new(StringComparer.OrdinalIgnoreCase);
    private readonly DispatcherTimer _siegeBackgroundTimer = new() { Interval = TimeSpan.FromSeconds(14) };
    private static readonly HttpClient BackgroundHttpClient = CreateBackgroundHttpClient();

    private static HttpClient CreateBackgroundHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(9) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/120 Safari/537.36");
        return client;
    }
    private int _siegeBackgroundIndex;
    private int _heroImageRequestVersion;
    private bool _hasCustomSiegeBackground;

    private static readonly (string Name, string Source, bool IsRemote)[] SiegeBackgrounds =
    [
        ("Operación nocturna", "night_operation.png", false),
        ("Última defensa", "last_stand.png", false),
        ("Asalto de Dummies", "dummies_assault.png", false),
        ("Combate en el cañón", "canyon_engagement.png", false),
        ("Dummies vs Noobs · portada oficial", "https://tr.rbxcdn.com/180DAY-6a17ee5959013e267311573792301e04/768/432/Image/Png/noFilter", true),
        ("Dummies vs Noobs · combate", "https://tr.rbxcdn.com/180DAY-436fbbe5a341fdb4293653da659ebe0a/768/432/Image/Jpeg/noFilter", true),
        ("Dummies vs Noobs · defensa", "https://tr.rbxcdn.com/180DAY-7dfaac86ba73f94ba298a0bb6000f2e8/768/432/Image/Webp/noFilter", true),
        ("Garden · Siege", "https://i.ytimg.com/vi/O7wMQSagXws/hqdefault.jpg", true),
        ("Siege · combate", "https://i.ytimg.com/vi/Wevv6M-CJR0/maxresdefault.jpg", true),
        ("Mapas de Siege", "https://i.ytimg.com/vi/WT5X134EBGY/maxresdefault.jpg", true)
    ];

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
        _siegeBackgroundTimer.Tick += async (_, _) => await NavigateSiegeBackgroundAsync(1);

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
        _seasonThemeMode = savedSettings.SeasonThemeMode;
        _reduceMotion = savedSettings.ReduceMotion;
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
        UpdateEditionBranding();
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
        SidebarColumn.Width = new GridLength(_isSidebarCollapsed ? 84 : 220);
        SidebarContent.Margin = _isSidebarCollapsed
            ? new Thickness(8, 16, 8, 14)
            : new Thickness(16, 16, 16, 14);
        BrandHeaderGrid.ColumnDefinitions[0].Width = new GridLength(_isSidebarCollapsed ? 38 : 48);
        BrandHeaderGrid.ColumnDefinitions[1].Width = new GridLength(_isSidebarCollapsed ? 0 : 1, GridUnitType.Star);
        BrandHeaderGrid.ColumnDefinitions[2].Width = new GridLength(28);
        SidebarAccountButton.HorizontalContentAlignment = _isSidebarCollapsed ? HorizontalAlignment.Center : HorizontalAlignment.Stretch;
        SidebarAccountButton.Padding = _isSidebarCollapsed ? new Thickness(5) : new Thickness(8);
        if (SidebarAccountButton.Content is Grid accountGrid && accountGrid.ColumnDefinitions.Count > 1)
            accountGrid.ColumnDefinitions[1].Width = new GridLength(_isSidebarCollapsed ? 0 : 1, GridUnitType.Star);
        LauncherLogoMark.Width = _isSidebarCollapsed ? 34 : 44;
        LauncherLogoMark.Height = _isSidebarCollapsed ? 34 : 44;
        BrandTextPanel.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        SidebarToggleButton.Content = _isSidebarCollapsed ? "›" : "‹";
        SidebarToggleButton.ToolTip = _isSidebarCollapsed ? "Expandir panel lateral" : "Contraer panel lateral";
        SidebarToggleButton.Width = 28;
        SidebarActiveIndicator.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;

        SetSidebarNavigationCollapsed(ServersNavLabel, ServersNavGlyph, ServersNavigationButton);
        SetSidebarNavigationCollapsed(InstallationsNavLabel, InstallationsNavGlyph, InstallationsNavigationButton);
        SetSidebarNavigationCollapsed(AppearanceNavLabel, AppearanceNavGlyph, AppearanceNavigationButton);
        SetSidebarNavigationCollapsed(ExecutionNavLabel, ExecutionNavGlyph, ExecutionNavigationButton);
        SetSidebarNavigationCollapsed(UpdateNavLabel, UpdateNavGlyph, LauncherUpdateButton);
        SetSidebarNavigationCollapsed(RecoveryNavLabel, RecoveryNavGlyph, RecoveryButton);
        SidebarVersionPanel.Visibility = Visibility.Visible;
        PlayerNameText.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
        PlayerProfileStatusText.Visibility = _isSidebarCollapsed ? Visibility.Collapsed : Visibility.Visible;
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
        button.Padding = _isSidebarCollapsed ? new Thickness(0) : new Thickness(12, 6, 12, 6);
        button.HorizontalContentAlignment = _isSidebarCollapsed
            ? HorizontalAlignment.Center
            : HorizontalAlignment.Stretch;
    }

    private void ServersNavigationButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isSidebarCollapsed)
            SidebarToggleButton_Click(sender, e);
        SidebarServerChoicesPanel.Visibility =
            SidebarServerChoicesPanel.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
    }

    private void ChangeExperience_Click(object sender, RoutedEventArgs e)
    {
        if (_isSidebarCollapsed)
            SidebarToggleButton_Click(sender, e);
        SidebarServerChoicesPanel.Visibility = Visibility.Visible;
    }

    private async void PreviousSiegeBackground_Click(object sender, RoutedEventArgs e) =>
        await NavigateSiegeBackgroundAsync(-1);

    private async void NextSiegeBackground_Click(object sender, RoutedEventArgs e) =>
        await NavigateSiegeBackgroundAsync(1);

    private async Task NavigateSiegeBackgroundAsync(int direction)
    {
        if (_selectedServer?.Id != "siege" || _hasCustomSiegeBackground)
            return;

        for (int attempt = 0; attempt < SiegeBackgrounds.Length; attempt++)
        {
            int next = (_siegeBackgroundIndex + direction + SiegeBackgrounds.Length) % SiegeBackgrounds.Length;
            if (await ShowSiegeBackgroundAsync(next))
                return;
            _siegeBackgroundIndex = next;
        }
    }

    private async Task<bool> ShowSiegeBackgroundAsync(int index)
    {
        if (_selectedServer?.Id != "siege")
            return false;

        int requestVersion = ++_heroImageRequestVersion;
        var item = SiegeBackgrounds[index];
        BitmapImage? image = await LoadSiegeBackgroundAsync(index, item);
        if (requestVersion != _heroImageRequestVersion || _selectedServer?.Id != "siege")
            return false;
        if (image is null)
            return false;

        _siegeBackgroundIndex = index;
        bool isSameBackground = ServerHeroImage.Source is BitmapImage currentImage &&
            currentImage.UriSource == image.UriSource;
        bool hasPreviousBackground = ServerHeroImage.Source is not null && !isSameBackground;
        ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, null);
        ServerHeroImage.Source = image;
        ServerHeroImage.Visibility = Visibility.Visible;
        if (hasPreviousBackground && !_reduceMotion)
        {
            var fade = new DoubleAnimation(0.35, 1, TimeSpan.FromMilliseconds(700))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, fade);
        }
        else
        {
            ServerHeroImage.Opacity = 1;
        }
        return true;
    }

    private static async Task<BitmapImage?> LoadSiegeBackgroundAsync(
        int index,
        (string Name, string Source, bool IsRemote) item)
    {
        if (!item.IsRemote)
            return LoadBundledSiegeBackground(item.Source);

        string cacheDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EternalCraft", "LauncherCache", "SiegeBackgrounds");
        string cachePath = Path.Combine(cacheDirectory, $"siege-{index + 1:00}.img");
        try
        {
            if (!File.Exists(cachePath))
            {
                byte[] bytes = await BackgroundHttpClient.GetByteArrayAsync(item.Source);
                Directory.CreateDirectory(cacheDirectory);
                await File.WriteAllBytesAsync(cachePath, bytes);
            }
            return LoadBackgroundImage(new Uri(Path.GetFullPath(cachePath), UriKind.Absolute));
        }
        catch (Exception exception) when (
            exception is HttpRequestException or TaskCanceledException or IOException or
                UnauthorizedAccessException or NotSupportedException or InvalidOperationException)
        {
            return null;
        }
    }

    private void SelectServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: ServerInfo server } || !server.CanSelect)
            return;

        _selectedServer?.SetSelected(false);
        _selectedServer = server;
        _selectedServer.SetSelected(true);
        SidebarServerChoicesPanel.Visibility = Visibility.Collapsed;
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
                _themeMode, _accentColor, _serverBackgroundPaths, _executionSettings, _seasonThemeMode, _reduceMotion);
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
        SelectedInstallationNameText.Text = _selectedInstallation?.Name ?? "Selecciona una instalación";
        RamQuickButton.Content = $"RAM · {_executionSettings.MaximumRamMb / 1024d:0.#} GB";
        OpenInstallationFolderButton.IsEnabled = _selectedInstallation is not null &&
            Directory.Exists(_selectedInstallation.GameDirectory);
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
        dialog.ShowDialog();
    }

    private void ExecutionButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ExecutionSettingsWindow(_executionSettings) { Owner = this };
        if (dialog.ShowDialog() != true)
            return;

        _executionSettings = dialog.SelectedSettings;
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
            backgroundPath,
            _seasonThemeMode,
            _reduceMotion)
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
        _seasonThemeMode = dialog.SelectedSeasonThemeMode;
        _reduceMotion = dialog.ReduceMotion;
        if (_selectedServer is not null)
        {
            if (dialog.ResetBackground)
                _serverBackgroundPaths.Remove(_selectedServer.Id);
            else if (!string.IsNullOrWhiteSpace(dialog.SelectedBackgroundPath))
                _serverBackgroundPaths[_selectedServer.Id] = dialog.SelectedBackgroundPath;
        }

        ApplyTheme();
        UpdateEditionBranding();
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
            ["HeroBorderBrush"] = light ? "#B3CBE0" : SeasonalBrandingService.GetBrandColor(DateOnly.FromDateTime(DateTime.Now), _accentColor, _seasonThemeMode),
            ["HeroTextBrush"] = light ? "#31475B" : "#BBD4EB",
            ["ButtonPressedBrush"] = light ? "#C6DDED" : "#1C4770",
            ["WarningBrush"] = light ? "#986A1B" : "#F0C879",
            ["AccentBrush"] = _accentColor,
            ["EditionBrush"] = SeasonalBrandingService.GetBrandColor(DateOnly.FromDateTime(DateTime.Now), _accentColor, _seasonThemeMode)
        };
        foreach ((string key, string value) in colors)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));
            brush.Freeze();
            Application.Current.Resources[key] = brush;
        }
    }

    private void UpdateEditionBranding(DateOnly? dateOverride = null)
    {
        DateOnly today = dateOverride ?? DateOnly.FromDateTime(DateTime.Now);
        LauncherEdition edition = SeasonalBrandingService.GetEdition(today, _seasonThemeMode);
        BrandEditionText.Text = SeasonalBrandingService.GetBrandLabel(today, _seasonThemeMode);

        bool winterEdition = edition is LauncherEdition.Winters or LauncherEdition.Winter;
        // Seasonal identity remains visible when reduced motion is enabled; only animation is suppressed.
        WinterSnowOverlay.Visibility = winterEdition ? Visibility.Visible : Visibility.Collapsed;
        WinterHolidayBadge.Visibility = edition == LauncherEdition.Winters ? Visibility.Visible : Visibility.Collapsed;
        SpringPetalsOverlay.Visibility = edition == LauncherEdition.Spring ? Visibility.Visible : Visibility.Collapsed;
        SummerSunOverlay.Visibility = edition == LauncherEdition.Summer ? Visibility.Visible : Visibility.Collapsed;
        AutumnLeavesOverlay.Visibility = edition == LauncherEdition.Autumn ? Visibility.Visible : Visibility.Collapsed;
        HalloweenAtmosphereOverlay.Visibility = edition == LauncherEdition.Halloween ? Visibility.Visible : Visibility.Collapsed;
        bool animateEffects = dateOverride is null && IsLoaded;

        bool showFireworks = edition == LauncherEdition.EndOfYear;
        YearEndFireworksOverlay.Visibility = showFireworks ? Visibility.Visible : Visibility.Collapsed;
        YearEndFireworksOverlay.BeginAnimation(
            UIElement.OpacityProperty,
            showFireworks && animateEffects && !_reduceMotion
                ? new DoubleAnimation(0.58, 0.92, TimeSpan.FromSeconds(1.9))
                {
                    AutoReverse = true,
                    RepeatBehavior = RepeatBehavior.Forever
                }
                : null);
    }

    private void UpdateServerHero()
    {
        bool isSiege = _selectedServer?.Id == "siege";
        ServerHeroTitleText.Text = _selectedServer?.Name ?? "Eternal Craft";
        ServerHeroDescriptionText.Text = _selectedServer?.Description ?? string.Empty;
        ServerHeroTitleText.Foreground = isSiege
            ? (Brush)Application.Current.Resources["EditionBrush"]
            : (Brush)Application.Current.Resources["TextBrush"];
        ServerHeroImage.Opacity = 1;
        ServerHeroScrim.Opacity = _themeMode == "light" ? 0.78 : 1;
        ServerHeroBorder.BorderBrush = (Brush)Application.Current.Resources["HeroBorderBrush"];

        _hasCustomSiegeBackground = false;
        if (_selectedServer is not null &&
            _serverBackgroundPaths.TryGetValue(_selectedServer.Id, out string? customPath) &&
            !string.IsNullOrWhiteSpace(customPath))
        {
            ImageSource? customBackground = null;
            if (customPath.StartsWith("pack://application:,,,/", StringComparison.OrdinalIgnoreCase))
                customBackground = LoadBackgroundImage(new Uri(customPath, UriKind.Absolute));
            else if (File.Exists(customPath))
                customBackground = LoadBackgroundImage(new Uri(Path.GetFullPath(customPath), UriKind.Absolute));

            if (customBackground is not null)
            {
                _hasCustomSiegeBackground = isSiege;
                _siegeBackgroundTimer.Stop();
                _heroImageRequestVersion++;
                ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, null);
                ServerHeroImage.Opacity = 1;
                ServerHeroImage.Source = customBackground;
                ServerHeroImage.Visibility = Visibility.Visible;
                return;
            }
        }

        if (isSiege)
        {
            if (!_siegeBackgroundTimer.IsEnabled)
            {
                _siegeBackgroundIndex = 0;
                if (SiegeBackgrounds[0] is { IsRemote: false } firstBackground)
                {
                    BitmapImage? fallbackImage = LoadBundledSiegeBackground(firstBackground.Source);
                    if (fallbackImage is not null)
                    {
                        ServerHeroImage.Source = fallbackImage;
                        ServerHeroImage.Visibility = Visibility.Visible;
                        ServerHeroImage.Opacity = 1;
                    }
                }

                _ = ShowSiegeBackgroundAsync(_siegeBackgroundIndex);
                _siegeBackgroundTimer.Start();
            }
        }
        else
        {
            _siegeBackgroundTimer.Stop();
            _heroImageRequestVersion++;
            ServerHeroImage.BeginAnimation(UIElement.OpacityProperty, null);
            ServerHeroImage.Opacity = 1;
            ServerHeroImage.Source = null;
            ServerHeroImage.Visibility = Visibility.Collapsed;
        }
    }

    private static BitmapImage? LoadBundledSiegeBackground(string resourceName)
    {
        string imagePath = Path.Combine(
            AppContext.BaseDirectory,
            "Resources",
            "ServerBackgrounds",
            "Dvn",
            resourceName);
        return File.Exists(imagePath)
            ? LoadBackgroundImage(new Uri(imagePath, UriKind.Absolute))
            : null;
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
