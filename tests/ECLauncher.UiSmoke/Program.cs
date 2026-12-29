using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Net.Http;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ECLauncher;
using ECLauncher.Models;
using ECLauncher.Services;
using Application = System.Windows.Application;
using Button = System.Windows.Controls.Button;
using ComboBox = System.Windows.Controls.ComboBox;
using ListBox = System.Windows.Controls.ListBox;
using CheckBox = System.Windows.Controls.CheckBox;
using Control = System.Windows.Controls.Control;
using Image = System.Windows.Controls.Image;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;

internal static class Program
{
    [DllImport("kernel32.dll")]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr handle, int command);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr handle);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr handle, System.Text.StringBuilder className, int maxCount);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr lParam);

    private delegate bool EnumWindowsCallback(IntPtr handle, IntPtr lParam);

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--schedule-update")
        {
            if (args.Length != 4)
                return 2;
            try
            {
                var updater = new LauncherUpdateService(updateRootOverride: args[3]);
                updater.ScheduleApplyOnExit(args[2], args[1], Environment.ProcessId);
                return 0;
            }
            catch (Exception)
            {
                return 3;
            }
        }

        IntPtr consoleWindow = GetConsoleWindow();
        if (consoleWindow != IntPtr.Zero)
            ShowWindow(consoleWindow, 0);

        var application = new App();
        application.InitializeComponent();
        application.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        AssertMicrosoftInteractiveLoginCancellation();
        ReportRemoteSiegeAssetAvailability();
        AssertSavedAccountCacheFailureRecovery();
        AssertButtonInteractionStyle(application);
        AssertAppearanceWindow();
        AssertExecutionSettingsWindow();
        AssertModpackRecoveryWindow();
        AssertModpackUpdateWindow();
        AssertLauncherUpdateWindow();

        string unavailableJavaPath = Path.Combine(Path.GetTempPath(), "ECLauncher-UiSmoke-missing-java.exe");
        string settingsDirectory = Path.Combine(
            Path.GetTempPath(), "ECLauncher-UiSmoke-" + Guid.NewGuid().ToString("N"));
        string settingsFile = Path.Combine(settingsDirectory, "launcher-settings.json");
        var window = new InstallationsWindow(
            Array.Empty<MinecraftInstallation>(),
            selectedInstallation: null,
            new InstallationDiscoveryService(),
            selectedServer: null,
            selectedJavaPath: unavailableJavaPath);

        try
        {
            ComboBox loader = Require<ComboBox>(window, "LoaderComboBox");
            ComboBox versions = Require<ComboBox>(window, "VersionComboBox");
            ComboBox forgeVersions = Require<ComboBox>(window, "ForgeVersionComboBox");
            ComboBox fabricVersions = Require<ComboBox>(window, "FabricVersionComboBox");
            ComboBox neoForgeVersions = Require<ComboBox>(window, "NeoForgeVersionComboBox");
            ComboBox java = Require<ComboBox>(window, "JavaRuntimeComboBox");
            ListBox installations = Require<ListBox>(window, "InstallationsList");
            Button install = Require<Button>(window, "InstallVersionButton");
            Button cancel = Require<Button>(window, "CancelInstallButton");
            TextBlock readiness = Require<TextBlock>(window, "ReadinessText");
            TextBlock javaStatus = Require<TextBlock>(window, "JavaStatusText");
            TextBlock loaderHint = Require<TextBlock>(window, "LoaderHintText");

            string[] loaderIds = loader.Items
                .OfType<ComboBoxItem>()
                .Select(item => item.Tag as string)
                .Where(tag => tag is not null)
                .Cast<string>()
                .ToArray();
            string[] expectedLoaders = ["vanilla", "forge", "fabric", "neoforge"];

            if (!loaderIds.SequenceEqual(expectedLoaders))
                throw new InvalidOperationException(
                    $"Los loaders no coinciden: {string.Join(", ", loaderIds)}");
            if (loader.SelectedItem is not ComboBoxItem { Tag: "vanilla" })
                throw new InvalidOperationException("Vanilla no aparece seleccionado inicialmente.");
            if (versions.IsEnabled || install.IsEnabled)
                throw new InvalidOperationException("Instalar debe permanecer bloqueado sin instalación y versión.");
            if (cancel.Visibility != Visibility.Collapsed)
                throw new InvalidOperationException("Cancelar debe estar oculto cuando no hay instalación activa.");
            if (!java.IsEnabled)
                throw new InvalidOperationException("El selector de Java debe estar disponible.");
            if (window.SelectedJavaPath != unavailableJavaPath)
                throw new InvalidOperationException("La ventana no conservó la ruta Java externa recibida.");
            InvokePrivateEvent(window, "UseManagedJavaButton_Click");
            if (window.SelectedJavaPath is not null ||
                !javaStatus.Text.Contains("Minecraft/CmlLib", StringComparison.Ordinal))
                throw new InvalidOperationException("La opción Java de Minecraft no restableció el runtime administrado.");
            if (readiness.Text is null || javaStatus.Text is null || loaderHint.Text is null)
                throw new InvalidOperationException("Faltan textos de estado de la ventana.");

            Directory.CreateDirectory(settingsDirectory);
            var settingsStore = new InstallationSettingsService(new InstallationDiscoveryService(), settingsFile);
            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, "siege", unavailableJavaPath, "#D7A85A", reduceMotion: true);
            LauncherSettings restoredSettings = settingsStore.Load();
            if (!restoredSettings.ReduceMotion || restoredSettings.AccentColor != "#D7A85A")
                throw new InvalidOperationException("Las preferencias visuales simplificadas no se restauraron.");
            if (!string.Equals(
                    restoredSettings.SelectedJavaPath,
                    Path.GetFullPath(unavailableJavaPath),
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ruta Java externa no se restauró desde el archivo de preferencias.");

            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, "siege", window.SelectedJavaPath, "#258BFF", reduceMotion: false);
            LauncherSettings clearedSettings = settingsStore.Load();
            if (clearedSettings.SelectedJavaPath is not null || clearedSettings.AccentColor != "#258BFF" || clearedSettings.ReduceMotion)
                throw new InvalidOperationException("Las preferencias anteriores no se actualizaron al guardar los nuevos ajustes.");

            AssertLoaderVisibility(forgeVersions, fabricVersions, neoForgeVersions, "vanilla");
            AssertButtonState(install, false, "estado inicial");

            var installation = new MinecraftInstallation(
                "Prueba UI",
                Path.Combine(Path.GetTempPath(), "ECLauncher-UiSmoke"),
                IsDefault: false,
                IsManaged: true);
            window.Installations.Add(installation);
            installations.SelectedItem = installation;

            var minecraftVersion = new MinecraftVersionOption(
                "1.20.1", "release", DateTimeOffset.Parse("2023-06-12T00:00:00Z"));
            window.AvailableVersions.Add(minecraftVersion);
            versions.SelectedItem = minecraftVersion;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, true, "Vanilla con instalación y versión");

            loader.SelectedItem = FindLoader(loader, "forge");
            InvokePrivate(window, "UpdateLoaderPresentation");
            AssertLoaderVisibility(forgeVersions, fabricVersions, neoForgeVersions, "forge");
            if (!loaderHint.Text.Contains("Forge", StringComparison.Ordinal))
                throw new InvalidOperationException("El texto de ayuda de Forge no se actualizó.");
            window.AvailableForgeVersions.Add(new ForgeVersionOption("1.20.1", "47.4.0", true, true, null));
            forgeVersions.SelectedIndex = 0;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, true, "Forge con versión seleccionada");
            forgeVersions.SelectedIndex = -1;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, false, "Forge sin versión seleccionada");

            loader.SelectedItem = FindLoader(loader, "fabric");
            InvokePrivate(window, "UpdateLoaderPresentation");
            AssertLoaderVisibility(forgeVersions, fabricVersions, neoForgeVersions, "fabric");
            if (!loaderHint.Text.Contains("Fabric", StringComparison.Ordinal))
                throw new InvalidOperationException("El texto de ayuda de Fabric no se actualizó.");
            window.AvailableFabricVersions.Add(new FabricVersionOption("0.15.11", 123, true));
            fabricVersions.SelectedIndex = 0;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, true, "Fabric con versión seleccionada");
            fabricVersions.SelectedIndex = -1;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, false, "Fabric sin versión seleccionada");

            loader.SelectedItem = FindLoader(loader, "neoforge");
            InvokePrivate(window, "UpdateLoaderPresentation");
            AssertLoaderVisibility(forgeVersions, fabricVersions, neoForgeVersions, "neoforge");
            if (!loaderHint.Text.Contains("NeoForge", StringComparison.Ordinal))
                throw new InvalidOperationException("El texto de ayuda de NeoForge no se actualizó.");
            window.AvailableNeoForgeVersions.Add(new NeoForgeVersionOption("1.20.2", "20.2.93"));
            neoForgeVersions.SelectedIndex = 0;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, true, "NeoForge con versión seleccionada");
            neoForgeVersions.SelectedIndex = -1;
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, false, "NeoForge sin versión seleccionada");

            loader.SelectedItem = FindLoader(loader, "vanilla");
            InvokePrivate(window, "UpdateLoaderPresentation");
            AssertLoaderVisibility(forgeVersions, fabricVersions, neoForgeVersions, "vanilla");
            InvokePrivate(window, "UpdateInstallButtonState");
            AssertButtonState(install, true, "regreso a Vanilla");

            string gameDirectory = Path.Combine(settingsDirectory, "managed-instance");
            Directory.CreateDirectory(Path.Combine(gameDirectory, "versions"));
            var selectedInstallation = new MinecraftInstallation(
                "Instalación de prueba", gameDirectory, IsDefault: false, IsManaged: false);
            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, null, unavailableJavaPath, "#258BFF");
            var mainWindow = new MainWindow(settingsFile);
            try
            {
                System.Drawing.Rectangle desktop = System.Windows.Forms.Screen.PrimaryScreen?.Bounds
                    ?? throw new InvalidOperationException("No se pudo detectar el escritorio de Windows.");
                mainWindow.Width = Math.Min(mainWindow.Width, desktop.Width - 56);
                mainWindow.Height = Math.Min(mainWindow.Height, desktop.Height - 100);
                mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                mainWindow.Show();
                mainWindow.Dispatcher.Invoke(DispatcherPriority.Loaded, new Action(() => { }));
                Image heroImage = Require<Image>(mainWindow, "ServerHeroImage");
                DateTime heroImageDeadline = DateTime.UtcNow.AddSeconds(6);
                while (heroImage.Source is null && DateTime.UtcNow < heroImageDeadline)
                {
                    mainWindow.Dispatcher.Invoke(DispatcherPriority.Background, new Action(() => { }));
                    Thread.Sleep(100);
                }
                if (heroImage.Source is not BitmapSource)
                    throw new InvalidOperationException("La portada debe cargar una imagen auténtica de Dummies vs Noobs; no puede quedarse como un rectángulo vacío.");
                var captureFrame = new DispatcherFrame();
                var captureTimer = new DispatcherTimer(DispatcherPriority.Background, mainWindow.Dispatcher)
                {
                    Interval = TimeSpan.FromMilliseconds(550)
                };
                captureTimer.Tick += (_, _) =>
                {
                    captureTimer.Stop();
                    captureFrame.Continue = false;
                };
                captureTimer.Start();
                Dispatcher.PushFrame(captureFrame);
                if (Require<ColumnDefinition>(mainWindow, "SidebarColumn").Width.Value != 208 ||
                    Require<StackPanel>(mainWindow, "BrandTextPanel").Visibility != Visibility.Visible ||
                    Require<TextBlock>(mainWindow, "ServersNavGlyph").Visibility != Visibility.Collapsed ||
                    Require<TextBlock>(mainWindow, "ServersNavLabel").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("La portada debe arrancar con navegación expandida y etiquetas legibles.");
                CaptureWindowContent(mainWindow, "launcher-main.png");

                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                mainWindow.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                if (Require<ColumnDefinition>(mainWindow, "SidebarColumn").Width.Value != 68 ||
                    Require<StackPanel>(mainWindow, "BrandTextPanel").Visibility != Visibility.Collapsed ||
                    Require<TextBlock>(mainWindow, "LibrarySectionLabel").Visibility != Visibility.Collapsed ||
                    Require<TextBlock>(mainWindow, "LauncherSectionLabel").Visibility != Visibility.Collapsed ||
                    Require<TextBlock>(mainWindow, "ServersNavGlyph").Visibility != Visibility.Visible ||
                    Require<TextBlock>(mainWindow, "ServersNavLabel").Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La navegación compacta debe conservar los iconos y ocultar todas las etiquetas de sección.");
                CaptureWindowContent(mainWindow, "launcher-compact.png");

                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                mainWindow.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                if (Require<ColumnDefinition>(mainWindow, "SidebarColumn").Width.Value != 208 ||
                    Require<StackPanel>(mainWindow, "BrandTextPanel").Visibility != Visibility.Visible ||
                    Require<TextBlock>(mainWindow, "ServersNavLabel").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("La navegación debe recuperar su ancho y etiquetas al expandirse.");
                var profileWindow = new PlayerProfileWindow(
                    "ECLauncherSmoke",
                    new PlayerStatisticsService(Path.Combine(settingsDirectory, "profile-statistics.json")),
                    new Dictionary<string, string> { ["siege"] = "SIEGE", ["ghouls"] = "GHOULS" }, null)
                {
                    Owner = mainWindow
                };
                try
                {
                    profileWindow.Show();
                    profileWindow.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                    Viewport3D profileViewport = GetPrivateField<Viewport3D>(profileWindow, "_viewport");
                    if (profileViewport.Children.Count != 2)
                        throw new InvalidOperationException("El perfil debe mostrar un modelo 3D rotatable.");
                    CaptureWindowContent(profileWindow, "player-profile.png");
                }
                finally
                {
                    profileWindow.Close();
                }

                Button accountButton = Require<Button>(mainWindow, "AccountButton");
                TextBlock playerName = Require<TextBlock>(mainWindow, "PlayerNameText");
                Popup accountPopup = Require<Popup>(mainWindow, "AccountPopup");
                Button sidebarAccountButton = Require<Button>(mainWindow, "SidebarAccountButton");
                TextBlock profileStatus = Require<TextBlock>(mainWindow, "PlayerProfileStatusText");
                if (playerName.Text != "Santi PDR" || accountPopup.IsOpen ||
                    profileStatus.Text != "Perfil local · Sin sesión")
                    throw new InvalidOperationException("La barra lateral debe mostrar el perfil Santi PDR sin fingir una sesión Microsoft.");
                if (!sidebarAccountButton.IsEnabled || sidebarAccountButton.Visibility != Visibility.Visible ||
                    accountButton.Visibility != Visibility.Collapsed ||
                    playerName.Visibility != Visibility.Visible ||
                    profileStatus.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("El avatar y el nombre deben aparecer una sola vez, arriba a la derecha, fuera del panel lateral.");
                if (Application.Current.Resources["AccentBrush"] is not SolidColorBrush accent ||
                    accent.Color != Color.FromRgb(0x25, 0x8B, 0xFF))
                    throw new InvalidOperationException("El tema inicial debe usar el azul de Eternal Craft.");
                if (Application.Current.Resources["SidebarBrush"] is not SolidColorBrush sidebar ||
                    sidebar.Color != Color.FromRgb(0x0D, 0x17, 0x22))
                    throw new InvalidOperationException("La barra lateral debe usar el nuevo tono azul marino.");
                ItemsControl experienceCards = Require<ItemsControl>(mainWindow, "ExperienceCards");
                if (!ReferenceEquals(experienceCards.ItemsSource, mainWindow.PublicServers) ||
                    experienceCards.Items.Count != 4)
                    throw new InvalidOperationException("La portada debe mostrar las cuatro experiencias públicas en la biblioteca principal.");
                var expectedExperienceMonograms = new Dictionary<string, string>
                {
                    ["siege"] = "S",
                    ["ghouls"] = "G",
                    ["eternal-season-3"] = "E",
                    ["jobs"] = "J"
                };
                foreach (ServerInfo experience in mainWindow.PublicServers)
                {
                    if (!expectedExperienceMonograms.TryGetValue(experience.Id, out string? expectedMonogram) ||
                        experience.Monogram != expectedMonogram)
                        throw new InvalidOperationException($"La tarjeta de {experience.Name} debe mostrar su monograma correcto.");
                }
                ItemsControl serverChoices = Require<ItemsControl>(mainWindow, "SidebarServerList");
                Border serverChoicesPanel = Require<Border>(mainWindow, "SidebarServerChoicesPanel");
                if (!ReferenceEquals(serverChoices.ItemsSource, mainWindow.PublicServers) ||
                    serverChoicesPanel.Width != 188 || serverChoicesPanel.Margin.Left != 0 ||
                    serverChoicesPanel.Visibility != Visibility.Collapsed ||
                    mainWindow.Servers.FirstOrDefault(server => server.Id == "siege")?.IsSelected != true ||
                    mainWindow.Servers.FirstOrDefault(server => server.Id == "siege")?.SelectButtonText != "Seleccionada" ||
                    mainWindow.Servers.FirstOrDefault(server => server.Id == "ghouls")?.SelectButtonText != "Elegir" ||
                    mainWindow.Servers.FirstOrDefault(server => server.IsSecret)?.SelectButtonText != "Próximamente" ||
                    !mainWindow.PublicServers.Any(server => server.Id == "eternal-season-3" &&
                        server.Name == "ETERNAL · SEASON 3") ||
                    mainWindow.PublicServers.Count != 4 ||
                    mainWindow.PublicServers.Any(server => server.IsSecret))
                    throw new InvalidOperationException("El selector lateral debe ofrecer solo las cuatro experiencias públicas, iniciar en Siege y mantener oculta la experiencia reservada.");

                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                if (serverChoicesPanel.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La biblioteca de experiencias no debe abrir una segunda lista flotante al pulsar su navegación.");
                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                if (serverChoicesPanel.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La navegación de experiencias debe mantener la biblioteca principal visible.");
                if (mainWindow.FindName("ServerSelectionList") is not null)
                    throw new InvalidOperationException("La portada no debe volver a mostrar tarjetas duplicadas de otras experiencias.");

                ColumnDefinition sidebarColumn = Require<ColumnDefinition>(mainWindow, "SidebarColumn");
                StackPanel brandText = Require<StackPanel>(mainWindow, "BrandTextPanel");
                TextBlock serverGlyph = Require<TextBlock>(mainWindow, "ServersNavGlyph");
                if (sidebarColumn.Width.Value != 208 || brandText.Visibility != Visibility.Visible ||
                    serverGlyph.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("Abrir el selector de experiencias debe expandir el rail.");
                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                if (sidebarColumn.Width.Value != 68 || brandText.Visibility != Visibility.Collapsed ||
                    serverGlyph.Visibility != Visibility.Visible)
                    throw new InvalidOperationException("El rail debe volver a la vista compacta.");
                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                if (sidebarColumn.Width.Value != 208 || brandText.Visibility != Visibility.Visible ||
                    serverGlyph.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("El rail debe poder expandirse para mostrar sus etiquetas.");
                Border launcherLogo = Require<Border>(mainWindow, "LauncherLogoMark");
                Image launcherLogoImage = Require<Image>(mainWindow, "LauncherLogoImage");
                Border activeNavigation = Require<Border>(mainWindow, "SidebarActiveIndicator");
                if (launcherLogo.Width != 40 || launcherLogo.Height != 44 ||
                    launcherLogoImage.Source is not BitmapSource { PixelWidth: >= 90, PixelHeight: >= 80 } ||
                    activeNavigation.Background is not SolidColorBrush activeBrush ||
                    activeBrush.Color != accent.Color)
                    throw new InvalidOperationException("El icono original debe cargarse como imagen y el indicador lateral debe conservar el azul de Eternal Craft.");
                Border heroBanner = Require<Border>(mainWindow, "ServerHeroBorder");
                if (heroBanner.ActualHeight < 80 || heroBanner.ActualHeight > 100)
                    throw new InvalidOperationException("La franja de juego rápido debe ser compacta y mantener todos sus controles en una sola línea.");

                TextBlock heroTitle = Require<TextBlock>(mainWindow, "ServerHeroTitleText");
                TextBlock heroDescription = Require<TextBlock>(mainWindow, "ServerHeroDescriptionText");
                Image heroArtwork = Require<Image>(mainWindow, "ServerHeroImage");
                Slider homeRamSlider = Require<Slider>(mainWindow, "HomeRamSlider");
                if (heroTitle.Text != "SIEGE" || heroTitle.FontSize > 18 ||
                    heroDescription.TextWrapping != TextWrapping.Wrap || heroDescription.MaxHeight > 32 ||
                    heroArtwork.Stretch != Stretch.UniformToFill ||
                    homeRamSlider.Minimum != 1024 || homeRamSlider.Maximum != 12288 ||
                    mainWindow.FindName("RamQuickButton") is not null)
                    throw new InvalidOperationException("La portada debe integrar el título sobre el fondo completo y mostrar el deslizador de RAM directamente.");
                if (Require<TextBlock>(mainWindow, "InstanceVersionText").IsVisible ||
                    Require<TextBlock>(mainWindow, "InstancePlaytimeText").IsVisible ||
                    Require<TextBlock>(mainWindow, "RamSummaryText").IsVisible ||
                    Require<TextBlock>(mainWindow, "InstanceStatusText").IsVisible ||
                    Require<Button>(mainWindow, "OpenInstallationFolderButton").IsVisible)
                    throw new InvalidOperationException("La portada no debe mostrar datos técnicos ni accesos secundarios de la instancia.");

                TextBlock brandLabel = Require<TextBlock>(mainWindow, "BrandProductText");
                if (brandLabel.Text != "GAME LAUNCHER")
                    throw new InvalidOperationException("La marca debe mantenerse estable durante todo el año.");

                Button launcherUpdateButton = Require<Button>(mainWindow, "LauncherUpdateButton");
                if (!launcherUpdateButton.IsEnabled ||
                    Require<TextBlock>(mainWindow, "UpdateNavLabel").Text != "Actualizaciones")
                    throw new InvalidOperationException("El acceso al comprobador de versiones debe estar disponible al abrir el launcher.");

                Button microsoftAccountButton = Require<Button>(mainWindow, "MicrosoftAccountButton");
                Button signOutButton = Require<Button>(mainWindow, "SignOutButton");
                TextBlock accountStatus = Require<TextBlock>(mainWindow, "AccountStatusText");
                if (!microsoftAccountButton.IsEnabled)
                    throw new InvalidOperationException("El botón de conexión Microsoft debe estar disponible al abrir el launcher.");
                if (signOutButton.IsEnabled)
                    throw new InvalidOperationException("Salir no debe habilitarse antes de establecer una sesión en esta ventana.");
                if (string.IsNullOrWhiteSpace(accountStatus.Text))
                    throw new InvalidOperationException("La interfaz debe mostrar el estado inicial de la cuenta.");
                if (!string.Equals(microsoftAccountButton.Content?.ToString(), "Conectar cuenta", StringComparison.Ordinal))
                    throw new InvalidOperationException("La interfaz debe ofrecer conectar una cuenta Microsoft al inicio.");

                InvokePrivate(mainWindow, "SetAuthenticationBusy", true);
                if (microsoftAccountButton.IsEnabled || signOutButton.IsEnabled ||
                    !string.Equals(microsoftAccountButton.Content?.ToString(), "Conectando…", StringComparison.Ordinal))
                    throw new InvalidOperationException("La renovación silenciosa debe bloquear temporalmente los controles para evitar dos inicios de sesión simultáneos.");
                InvokePrivate(mainWindow, "SetAuthenticationBusy", false);
                if (!microsoftAccountButton.IsEnabled || signOutButton.IsEnabled ||
                    !string.Equals(microsoftAccountButton.Content?.ToString(), "Conectar cuenta", StringComparison.Ordinal))
                    throw new InvalidOperationException("Los controles Microsoft no se restauraron al terminar una comprobación sin cuenta.");

                Button updateModpackButton = Require<Button>(mainWindow, "UpdateModpackButton");
                if (updateModpackButton.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La revisión de modpack debe permanecer oculta hasta que el owner configure una URL HTTPS.");
                Button playButton = Require<Button>(mainWindow, "PlayButton");
                if (Require<TextBlock>(mainWindow, "InstanceVersionText").IsVisible ||
                    Require<TextBlock>(mainWindow, "InstancePlaytimeText").IsVisible ||
                    Require<TextBlock>(mainWindow, "RamSummaryText").IsVisible ||
                    Require<TextBlock>(mainWindow, "InstanceStatusText").IsVisible)
                    throw new InvalidOperationException("Los datos internos de la instancia deben permanecer fuera de la portada.");
                Border? disabledPlayBorder = playButton.Template.FindName("ButtonBorder", playButton) as Border;
                if (playButton.Width != 112 || playButton.Height != 38 || playButton.FontSize != 11 || playButton.Content?.ToString() != "JUGAR  ›" ||
                    playButton.IsEnabled || disabledPlayBorder?.Background is not SolidColorBrush disabledPlayBrush ||
                    disabledPlayBrush.Color != Color.FromRgb(0x17, 0x24, 0x32))
                    throw new InvalidOperationException("Jugar debe destacar en el nuevo panel principal y permanecer deshabilitado hasta validar el inicio real de Minecraft.");

                InvokePrivateEvent(mainWindow, "OfflineSessionButton_Click");
                if (!accountStatus.Text.StartsWith("Offline (local)", StringComparison.Ordinal) ||
                    !signOutButton.IsEnabled || playButton.IsEnabled)
                    throw new InvalidOperationException("La sesión offline debe mostrarse como local, permitir salir y no habilitar Jugar.");

                InvokePrivateEvent(mainWindow, "SignOutButton_Click");
                if (accountStatus.Text != "Sin iniciar sesión" || signOutButton.IsEnabled || playButton.IsEnabled)
                    throw new InvalidOperationException("Salir de la sesión offline debe devolver el estado inicial sin habilitar Jugar.");

                InvokePrivate(
                    mainWindow,
                    "ApplyInstallationSelection",
                    new[] { selectedInstallation },
                    selectedInstallation,
                    unavailableJavaPath);

                LauncherSettings mainWindowSettings = settingsStore.Load();
                if (!string.Equals(
                        mainWindowSettings.SelectedGameDirectory,
                        Path.GetFullPath(gameDirectory),
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("MainWindow no guardó la instalación elegida desde el diálogo.");
                if (!string.Equals(
                        mainWindowSettings.SelectedJavaPath,
                        Path.GetFullPath(unavailableJavaPath),
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("MainWindow no guardó la ruta Java recibida desde el diálogo.");


                var appearanceDialog = new AppearanceWindow("#258BFF", false);
                ComboBox appearanceAccent = Require<ComboBox>(appearanceDialog, "AccentColorComboBox");
                CheckBox reduceMotion = Require<CheckBox>(appearanceDialog, "ReduceMotionCheckBox");
                appearanceAccent.SelectedItem = appearanceAccent.Items
                    .OfType<ComboBoxItem>().Single(item => item.Tag as string == "#C65C52");
                reduceMotion.IsChecked = true;
                InvokePrivate(mainWindow, "ApplyAppearanceDialogResult", appearanceDialog, false);
                LauncherSettings cancelledAppearance = settingsStore.Load();
                if (cancelledAppearance.AccentColor != "#258BFF" || cancelledAppearance.ReduceMotion)
                    throw new InvalidOperationException("Cancelar las preferencias visuales modificó valores guardados.");
                InvokePrivate(mainWindow, "ApplyAppearanceDialogResult", appearanceDialog, true);
                LauncherSettings savedAppearance = settingsStore.Load();
                if (savedAppearance.AccentColor != "#C65C52" || !savedAppearance.ReduceMotion)
                    throw new InvalidOperationException("Guardar las preferencias visuales no aplicó el acento y el movimiento reducido.");
                var savedAccentBrush = Application.Current.Resources["AccentBrush"] as SolidColorBrush;
                var savedWindowBrush = Application.Current.Resources["WindowBrush"] as SolidColorBrush;
                if (savedAccentBrush?.Color != Color.FromRgb(198, 92, 82) ||
                    savedWindowBrush?.Color != Color.FromRgb(10, 17, 27))
                    throw new InvalidOperationException("Guardar preferencias no actualizó la interfaz manteniendo el tema oscuro.");

                if (!mainWindow.Installations.Any(item => string.Equals(
                        item.GameDirectory, gameDirectory, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("MainWindow no incorporó la instalación recibida desde el diálogo.");
            }
            finally
            {
                mainWindow.Close();
            }

            var reopenedMainWindow = new MainWindow(settingsFile);
            try
            {
                MinecraftInstallation? restoredInstallation =
                    GetPrivateField<MinecraftInstallation?>(reopenedMainWindow, "_selectedInstallation");
                ServerInfo? restoredServer =
                    GetPrivateField<ServerInfo?>(reopenedMainWindow, "_selectedServer");
                string? restoredJavaPath =
                    GetPrivateField<string?>(reopenedMainWindow, "_selectedJavaPath");

                if (restoredInstallation is null || !string.Equals(
                        restoredInstallation.GameDirectory,
                        Path.GetFullPath(gameDirectory),
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("MainWindow no restauró la instalación elegida al volver a abrirse.");
                if (restoredServer is null || restoredServer.Id != "siege" || !restoredServer.IsSelected)
                    throw new InvalidOperationException("MainWindow no restauró el servidor seleccionado.");
                TextBlock heroTitle = Require<TextBlock>(reopenedMainWindow, "ServerHeroTitleText");
                TextBlock heroDescription = Require<TextBlock>(reopenedMainWindow, "ServerHeroDescriptionText");
                if (heroTitle.Text != "SIEGE" ||
                    heroDescription.Text != "Godspeed, Stronghold 5-5. May the gods bless you in the afterlife.")
                    throw new InvalidOperationException("La experiencia seleccionada debe restaurar la frase auténtica de Dummies vs Noobs.");

                var accentBrush = Application.Current.Resources["AccentBrush"] as SolidColorBrush;
                var windowBrush = Application.Current.Resources["WindowBrush"] as SolidColorBrush;
                if (accentBrush?.Color != Color.FromRgb(198, 92, 82) ||
                    windowBrush?.Color != Color.FromRgb(10, 17, 27))
                    throw new InvalidOperationException("El tema oscuro o el color rojo de acento no se restauraron al reabrir el launcher.");

                if (!string.Equals(
                        restoredJavaPath,
                        Path.GetFullPath(unavailableJavaPath),
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("MainWindow no restauró la ruta Java guardada al volver a abrirse.");
            }
            finally
            {
                reopenedMainWindow.Close();
            }

            Console.WriteLine("WPF UI SMOKE OK — captura del estado actual de la portada.");
            Console.WriteLine($"Loaders presentes: {string.Join(", ", loaderIds)}");
            Console.WriteLine("Instancia WPF y controles Java disponibles.");
            Console.WriteLine("El acceso Microsoft está visible y disponible sin abrir el navegador; salir permanece bloqueado sin sesión.");
            Console.WriteLine("La acción Java de Minecraft limpia la selección externa y actualiza el estado.");
            Console.WriteLine("La ruta Java externa se guarda/restaura y se limpia mediante InstallationSettingsService.");
            Console.WriteLine("Cambios de loader, selectores visibles y textos de ayuda verificados.");
            Console.WriteLine("Instalar habilitado/bloqueado correctamente para Vanilla, Forge, Fabric y NeoForge.");
            Console.WriteLine("No se mostró la ventana, no se hicieron consultas de red ni instalaciones.");
            return 0;
        }
        finally
        {
            window.Close();
            application.Shutdown();
            if (Directory.Exists(settingsDirectory))
                Directory.Delete(settingsDirectory, recursive: true);
        }
    }


    private static void AssertSavedAccountCacheFailureRecovery()
    {
        bool failureWasReported = false;
        object? result = InvokeSavedAccountReader(
            () => throw new IOException("Simulated damaged account cache."),
            () => failureWasReported = true);

        if (result is not null || !failureWasReported)
            throw new InvalidOperationException("Una caché de cuenta dañada debe notificarse sin bloquear el inicio del launcher.");
    }

    private static object? InvokeSavedAccountReader(
        Func<object?> readAccount,
        Action onFailure)
    {
        MethodInfo method = typeof(MainWindow).GetMethod(
            "ReadSavedAccountSafely", BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(nameof(MainWindow), "ReadSavedAccountSafely");
        return method.MakeGenericMethod(typeof(object)).Invoke(null, [readAccount, onFailure]);
    }

    private static void AssertAppearanceWindow()
    {
        var window = new AppearanceWindow("#55B8FF", true);
        try
        {
            ComboBox accent = Require<ComboBox>(window, "AccentColorComboBox");
            CheckBox reduceMotion = Require<CheckBox>(window, "ReduceMotionCheckBox");
            if (accent.SelectedItem is not ComboBoxItem { Tag: "#55B8FF" } || !window.ReduceMotion || reduceMotion.IsChecked != true)
                throw new InvalidOperationException("Las preferencias deben restaurar el acento y la reducción de movimiento.");
            if (window.FindName("ThemeModeComboBox") is not null ||
                window.FindName("SeasonThemeComboBox") is not null ||
                window.FindName("BackgroundPreviewImage") is not null ||
                accent.Items.Count != 6)
                throw new InvalidOperationException("Las preferencias deben excluir tema, temporada y fondos de servidor.");
            window.Show();
            window.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
            CaptureWindowContent(window, "appearance-settings.png");
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertModpackUpdateWindow()
    {
        using var httpClient = new HttpClient();
        var syncService = new ModpackSyncService(httpClient);
        var coordinator = new ModpackUpdateCoordinator(
            new ModpackManifestClient(httpClient),
            new ModpackUpdatePlanner(),
            syncService);
        var window = new ModpackUpdateWindow(
            Path.Combine(Path.GetTempPath(), "ECLauncher-Update-Smoke"),
            "siege",
            "SIEGE",
            new Uri("https://example.invalid/modpacks/siege/latest"),
            coordinator);
        try
        {
            ListBox actions = Require<ListBox>(window, "ActionList");
            Button apply = Require<Button>(window, "ApplyButton");
            Button refresh = Require<Button>(window, "RefreshButton");
            if (actions.ItemsSource is not System.Collections.ObjectModel.ObservableCollection<ModpackUpdateActionDisplay> ||
                apply.IsEnabled || !refresh.IsEnabled ||
                !window.Title.Contains("modpack", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ventana de actualización no inicia en un estado seguro.");
        }
        finally
        {
            window.Close();
        }
    }


    private static void AssertLauncherUpdateWindow()
    {
        if (LauncherUpdateService.CurrentVersion != new Version(0, 1, 0))
            throw new InvalidOperationException("La versión inicial del launcher no coincide con 0.1.0.");

        const string stableJson = """
        {
          "tag_name": "v0.2.0",
          "name": "Eternal Craft Launcher 0.2.0",
          "html_url": "https://github.com/Santi-PdR/EC-Launcher/releases/tag/v0.2.0",
          "body": "Mejoras y correcciones.",
          "draft": false,
          "prerelease": false,
          "published_at": "2026-12-27T12:00:00Z",
          "assets": [
            { "name": "EternalCraftLauncher-win-x64.zip", "browser_download_url": "https://github.com/Santi-PdR/EC-Launcher/releases/download/v0.2.0/EternalCraftLauncher-win-x64.zip" },
            { "name": "EternalCraftLauncher-win-x64.zip.sha256", "browser_download_url": "https://github.com/Santi-PdR/EC-Launcher/releases/download/v0.2.0/EternalCraftLauncher-win-x64.zip.sha256" }
          ]
        }
        """;
        LauncherReleaseInfo release = LauncherUpdateService.ParseLatestRelease(stableJson)
            ?? throw new InvalidOperationException("No se pudo leer una publicación estable válida.");
        if (release.Version != new Version(0, 2, 0) || !release.HasWindowsPackage ||
            release.Notes != "Mejoras y correcciones.")
            throw new InvalidOperationException("Los metadatos de la publicación no se interpretaron correctamente.");

        const string prereleaseJson = """
        {
          "tag_name": "v0.3.0-rc.1",
          "name": "Release candidate",
          "html_url": "https://github.com/Santi-PdR/EC-Launcher/releases/tag/v0.3.0-rc.1",
          "draft": false,
          "prerelease": true,
          "assets": []
        }
        """;
        if (LauncherUpdateService.ParseLatestRelease(prereleaseJson) is not null)
            throw new InvalidOperationException("El comprobador no debe ofrecer versiones preliminares.");

        const string externalUrlJson = """
        {
          "tag_name": "v0.2.0",
          "name": "External",
          "html_url": "https://example.com/releases/tag/v0.2.0",
          "draft": false,
          "prerelease": false,
          "assets": []
        }
        """;
        if (LauncherUpdateService.ParseLatestRelease(externalUrlJson) is not null)
            throw new InvalidOperationException("El comprobador debe rechazar enlaces de publicación fuera del repositorio oficial.");


        string temporaryRoot = Path.Combine(Path.GetTempPath(), "ECLauncher-UpdateDownload-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporaryRoot);
        try
        {
            byte[] validArchive = CreateTestUpdateArchive("ECLauncher.exe");
            string validHash = Convert.ToHexString(SHA256.HashData(validArchive)).ToLowerInvariant();
            using var validHandler = new StubHttpMessageHandler(request =>
            {
                string url = request.RequestUri?.AbsoluteUri ?? string.Empty;
                if (url.EndsWith(".sha256", StringComparison.Ordinal))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(validHash + "  EternalCraftLauncher-win-x64.zip") };
                if (url.EndsWith(".zip", StringComparison.Ordinal))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(validArchive) };
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });
            using var validClient = new HttpClient(validHandler);
            var downloadService = new LauncherUpdateService(validClient, Path.Combine(temporaryRoot, "valid"));
            string staged = downloadService.DownloadAndStageAsync(release).GetAwaiter().GetResult();
            if (!File.Exists(Path.Combine(staged, "ECLauncher.exe")))
                throw new InvalidOperationException("La descarga verificada no dejó el ejecutable en la carpeta preparada.");

            byte[] maliciousArchive = CreateTestUpdateArchive("../escape.txt");
            string maliciousHash = Convert.ToHexString(SHA256.HashData(maliciousArchive)).ToLowerInvariant();
            using var maliciousHandler = new StubHttpMessageHandler(request =>
            {
                string url = request.RequestUri?.AbsoluteUri ?? string.Empty;
                if (url.EndsWith(".sha256", StringComparison.Ordinal))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(maliciousHash) };
                if (url.EndsWith(".zip", StringComparison.Ordinal))
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(maliciousArchive) };
                return new HttpResponseMessage(HttpStatusCode.NotFound);
            });
            using var maliciousClient = new HttpClient(maliciousHandler);
            var maliciousService = new LauncherUpdateService(maliciousClient, Path.Combine(temporaryRoot, "malicious"));
            bool traversalRejected = false;
            try { maliciousService.DownloadAndStageAsync(release).GetAwaiter().GetResult(); }
            catch (InvalidDataException) { traversalRejected = true; }
            if (!traversalRejected || File.Exists(Path.Combine(temporaryRoot, "escape.txt")))
                throw new InvalidOperationException("El extractor debe rechazar rutas ZIP que intentan salir de la carpeta de actualización.");
        }
        finally
        {
            if (Directory.Exists(temporaryRoot))
                Directory.Delete(temporaryRoot, recursive: true);
        }

        AssertLauncherApplyScript();

        var window = new LauncherUpdateWindow();
        try
        {
            Button check = Require<Button>(window, "CheckButton");
            Button open = Require<Button>(window, "OpenReleaseButton");
            Button download = Require<Button>(window, "DownloadButton");
            Button installUpdate = Require<Button>(window, "InstallUpdateButton");
            TextBlock installed = Require<TextBlock>(window, "InstalledVersionText");
            TextBlock status = Require<TextBlock>(window, "UpdateStatusText");
            if (!check.IsEnabled || open.IsEnabled || download.IsEnabled || installUpdate.IsEnabled ||
                !installed.Text.Contains("0.1.0", StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(status.Text))
                throw new InvalidOperationException("La ventana de actualizaciones no inicia en un estado seguro.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertModpackRecoveryWindow()
    {
        using var httpClient = new HttpClient();
        var syncService = new ModpackSyncService(httpClient);
        var window = new ModpackRecoveryWindow(
            Path.Combine(Path.GetTempPath(), "ECLauncher-Recovery-Smoke"),
            "siege",
            "SIEGE",
            syncService);
        try
        {
            ListBox list = Require<ListBox>(window, "RollbackList");
            Button restore = Require<Button>(window, "RestoreButton");
            Button refresh = Require<Button>(window, "RefreshButton");
            if (list.ItemsSource is not System.Collections.ObjectModel.ObservableCollection<ModpackRollbackPoint> ||
                restore.IsEnabled || !refresh.IsEnabled ||
                !window.Title.Contains("Recuperación", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ventana de recuperación no inicia en un estado seguro.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertExecutionSettingsWindow()
    {
        var window = new ExecutionSettingsWindow();
        try
        {
            CaptureWindowContent(window, "execution-settings.png");
            Slider ram = Require<Slider>(window, "RamSlider");
            CheckBox minimize = Require<CheckBox>(window, "MinimizeCheckBox");
            TextBlock ramValue = Require<TextBlock>(window, "RamValueText");
            if (ram.Value != 6656 || minimize.IsChecked != true ||
                window.SelectedSettings.MaximumRamMb != 6656 ||
                !window.SelectedSettings.MinimizeOnGameStart)
                throw new InvalidOperationException("Los ajustes de ejecución deben iniciar con 6,5 GB y minimizar activado.");

            ram.Value = 8192;
            minimize.IsChecked = false;
            if (ramValue.Text != "8 GB" ||
                minimize.IsChecked != false)
                throw new InvalidOperationException("Los controles de RAM y minimizar no responden a los cambios.");
        }
        finally
        {
            window.Close();
        }
    }

    private static void AssertButtonInteractionStyle(Application application)
    {
        if (application.TryFindResource(typeof(Button)) is not Style buttonStyle)
            throw new InvalidOperationException("No se encontró el estilo general de botones.");

        Setter? templateSetter = buttonStyle.Setters
            .OfType<Setter>()
            .FirstOrDefault(setter => setter.Property == Control.TemplateProperty);
        if (templateSetter?.Value is not ControlTemplate template)
            throw new InvalidOperationException("Los botones no tienen una plantilla visual compartida.");

        string[] requiredTriggers = ["IsMouseOver", "IsPressed", "IsKeyboardFocused", "IsEnabled"];
        string[] configuredTriggers = template.Triggers
            .OfType<Trigger>()
            .Select(trigger => trigger.Property.Name)
            .ToArray();
        foreach (string trigger in requiredTriggers)
        {
            if (!configuredTriggers.Contains(trigger, StringComparer.Ordinal))
                throw new InvalidOperationException($"Falta el estado visual de botón: {trigger}.");
        }
    }

    private static void ReportRemoteSiegeAssetAvailability()
    {
        string[] sources =
        [
            "https://tr.rbxcdn.com/180DAY-77e316e611d421353fe0fed777690bd6/500/280/Image/Jpeg/noFilter",
            "https://i.ytimg.com/vi/O7wMQSagXws/hqdefault.jpg",
            "https://i.ytimg.com/vi/LqaM33B5lHQ/hqdefault.jpg",
            "https://i.ytimg.com/vi/FyWFcjbhsAE/hqdefault.jpg",
            "https://tr.rbxcdn.com/180DAY-7dfaac86ba73f94ba298a0bb6000f2e8/768/432/Image/Jpeg/noFilter",
            "https://i.ytimg.com/vi/WT5X134EBGY/maxresdefault.jpg",
            "https://i.ytimg.com/vi/-MfV8OUkALA/hqdefault.jpg"
        ];
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
        Task.WhenAll(sources.Select(async (source, index) =>
        {
            try
            {
                byte[] bytes = await client.GetByteArrayAsync(source);
                using var stream = new MemoryStream(bytes);
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
                bitmap.Freeze();
                Console.WriteLine($"Siege video image candidate {index + 1}: decoded {bitmap.PixelWidth}x{bitmap.PixelHeight}");
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Siege video image candidate {index + 1}: unavailable ({exception.GetType().Name})");
            }
        })).GetAwaiter().GetResult();
    }

    private static void AssertMicrosoftInteractiveLoginCancellation()
    {
        var authenticationService = new MicrosoftAuthenticationService();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        try
        {
            authenticationService.AuthenticateInteractivelyAsync(cancellation.Token)
                .GetAwaiter()
                .GetResult();
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("La autenticación Microsoft respeta la cancelación antes de abrir el navegador.");
            return;
        }

        throw new InvalidOperationException(
            "La autenticación Microsoft debía respetar una cancelación previa sin abrir el navegador.");
    }

    private static T GetPrivateField<T>(object instance, string fieldName)
    {
        FieldInfo field = instance.GetType().GetField(
            fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingFieldException(instance.GetType().Name, fieldName);
        return (T)field.GetValue(instance)!;
    }

    private static ComboBoxItem FindLoader(ComboBox combo, string tag) =>
        combo.Items.OfType<ComboBoxItem>().Single(item => item.Tag as string == tag);

    private static void AssertLoaderVisibility(
        ComboBox forge,
        ComboBox fabric,
        ComboBox neoForge,
        string selectedLoader)
    {
        (ComboBox Combo, string Id)[] selectors =
        [
            (forge, "forge"),
            (fabric, "fabric"),
            (neoForge, "neoforge")
        ];

        foreach ((ComboBox combo, string id) in selectors)
        {
            Visibility expected = id == selectedLoader ? Visibility.Visible : Visibility.Collapsed;
            if (combo.Visibility != expected)
                throw new InvalidOperationException(
                    $"El selector {id} tiene visibilidad {combo.Visibility}; se esperaba {expected} para {selectedLoader}.");
        }
    }

    private static void AssertButtonState(Button button, bool expected, string scenario)
    {
        if (button.IsEnabled != expected)
            throw new InvalidOperationException($"Estado incorrecto de Instalar para: {scenario}.");
    }

    private static void InvokePrivate(object instance, string methodName, params object?[] arguments)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(instance.GetType().Name, methodName);
        method.Invoke(instance, arguments);
    }

    private static void InvokePrivateEvent(object instance, string methodName)
    {
        MethodInfo method = instance.GetType().GetMethod(
            methodName, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(instance.GetType().Name, methodName);
        method.Invoke(instance, [instance, new RoutedEventArgs()]);
    }



    private static void AssertLauncherApplyScript()
    {
        string root = Path.Combine(Path.GetTempPath(), "ECLauncher-ApplySmoke-" + Guid.NewGuid().ToString("N"));
        string systemWhere = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "where.exe");
        if (!File.Exists(systemWhere))
            throw new InvalidOperationException("No se encontró where.exe para la prueba del actualizador.");

        string successInstall = Path.Combine(root, "success-install");
        string successUpdateRoot = Path.Combine(root, "success-updates");
        string successStage = Path.Combine(successUpdateRoot, "staged", "0.2.0");
        Directory.CreateDirectory(successInstall);
        Directory.CreateDirectory(successStage);
        try
        {
            File.Copy(systemWhere, Path.Combine(successInstall, "ECLauncher.exe"));
            File.WriteAllText(Path.Combine(successInstall, "original.txt"), "versión anterior");
            File.Copy(systemWhere, Path.Combine(successStage, "ECLauncher.exe"));
            File.WriteAllText(Path.Combine(successStage, "updated.marker"), "versión nueva");

            RunScheduledUpdateChild(successInstall, successStage, successUpdateRoot);
            (string successBackup, string successResult) = WaitForUpdateResult(successUpdateRoot);
            if (successResult != "updated" ||
                !File.Exists(Path.Combine(successInstall, "updated.marker")) ||
                !File.Exists(Path.Combine(successInstall, "original.txt")) ||
                !File.Exists(Path.Combine(successBackup, "original.txt")))
                throw new InvalidOperationException("La aplicación diferida no copió la nueva versión y conservó el backup anterior.");

            string rollbackInstall = Path.Combine(root, "rollback-install");
            string rollbackUpdateRoot = Path.Combine(root, "rollback-updates");
            string rollbackStage = Path.Combine(rollbackUpdateRoot, "staged", "0.3.0");
            Directory.CreateDirectory(rollbackInstall);
            Directory.CreateDirectory(rollbackStage);
            File.Copy(systemWhere, Path.Combine(rollbackInstall, "ECLauncher.exe"));
            File.WriteAllText(Path.Combine(rollbackInstall, "original.txt"), "versión anterior");
            File.WriteAllText(Path.Combine(rollbackInstall, "z-conflict.txt"), "archivo anterior");
            File.Copy(systemWhere, Path.Combine(rollbackStage, "ECLauncher.exe"));
            File.WriteAllText(Path.Combine(rollbackStage, "a-new.txt"), "archivo nuevo");
            string lockedStageFile = Path.Combine(rollbackStage, "z-conflict.txt");
            File.WriteAllText(lockedStageFile, "archivo bloqueado durante la copia");

            using (var lockStream = new FileStream(lockedStageFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                RunScheduledUpdateChild(rollbackInstall, rollbackStage, rollbackUpdateRoot);
                (string rollbackBackup, string rollbackResult) = WaitForUpdateResult(rollbackUpdateRoot);
                if (rollbackResult != "rolled-back" ||
                    File.Exists(Path.Combine(rollbackInstall, "a-new.txt")) ||
                    File.ReadAllText(Path.Combine(rollbackInstall, "z-conflict.txt")) != "archivo anterior" ||
                    File.ReadAllText(Path.Combine(rollbackInstall, "original.txt")) != "versión anterior" ||
                    !File.Exists(Path.Combine(rollbackBackup, "original.txt")))
                    throw new InvalidOperationException($"El actualizador no restauró la copia anterior tras el bloqueo de copia. Resultado: {rollbackResult}.");
            }
        }
        finally
        {
            Thread.Sleep(500);
            if (Directory.Exists(root))
            {
                try
                {
                    foreach (string filePath in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
                        File.SetAttributes(filePath, FileAttributes.Normal);
                    foreach (string directoryPath in Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories))
                        File.SetAttributes(directoryPath, FileAttributes.Normal);
                    Directory.Delete(root, recursive: true);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Console.WriteLine($"El directorio temporal del smoke quedó pendiente de limpieza: {exception.GetType().Name}.");
                }
            }
        }
    }

    private static void RunScheduledUpdateChild(string install, string stage, string updateRoot)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Environment.CurrentDirectory
        };
        start.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
        start.ArgumentList.Add("--schedule-update");
        start.ArgumentList.Add(install);
        start.ArgumentList.Add(stage);
        start.ArgumentList.Add(updateRoot);

        using Process child = Process.Start(start)
            ?? throw new InvalidOperationException("No se pudo iniciar el proceso de prueba del actualizador.");
        if (!child.WaitForExit(20000))
        {
            child.Kill(entireProcessTree: true);
            throw new InvalidOperationException("El proceso de prueba del actualizador no terminó a tiempo.");
        }
        if (child.ExitCode != 0)
            throw new InvalidOperationException($"El proceso de prueba no pudo programar la actualización: {child.ExitCode}.");
    }

    private static (string BackupDirectory, string Result) WaitForUpdateResult(string updateRoot)
    {
        string rollbackRoot = Path.Combine(updateRoot, "rollback");
        DateTime deadline = DateTime.UtcNow.AddSeconds(25);
        while (DateTime.UtcNow < deadline)
        {
            string[] backups = Directory.Exists(rollbackRoot) ? Directory.GetDirectories(rollbackRoot) : [];
            foreach (string backup in backups)
            {
                string resultPath = Path.Combine(backup, "update-result.txt");
                if (File.Exists(resultPath))
                    return (backup, File.ReadAllText(resultPath).Trim());
            }
            Thread.Sleep(200);
        }
        throw new InvalidOperationException("El script de actualización no terminó dentro del tiempo esperado.");
    }

    private static byte[] CreateTestUpdateArchive(string entryName)
    {
        using var memory = new MemoryStream();
        using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
        {
            ZipArchiveEntry entry = archive.CreateEntry(entryName);
            using Stream stream = entry.Open();
            stream.Write(new byte[] { 0x4D, 0x5A, 0x01, 0x02 });
        }
        return memory.ToArray();
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }

    private static void CaptureWindowContent(Window window, string fileName)
    {
        System.Drawing.Rectangle bounds = System.Windows.Forms.Screen.PrimaryScreen?.Bounds
            ?? throw new InvalidOperationException("No se pudo detectar el escritorio de Windows.");
        window.Width = Math.Min(window.Width, bounds.Width - 56);
        window.Height = Math.Min(window.Height, window is MainWindow ? bounds.Height - 28 : bounds.Height - 100);
        window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        if (!window.IsVisible)
            window.Show();
        window.WindowState = WindowState.Normal;

        IntPtr targetHandle = new System.Windows.Interop.WindowInteropHelper(window).Handle;
        EnumWindows((handle, _) =>
        {
            if (handle == targetHandle || !IsWindowVisible(handle))
                return true;

            var className = new System.Text.StringBuilder(256);
            GetClassName(handle, className, className.Capacity);
            if (className.ToString() is "Progman" or "WorkerW" or "Shell_TrayWnd" or "Shell_SecondaryTrayWnd")
                return true;

            ShowWindow(handle, 0);
            return true;
        }, IntPtr.Zero);

        window.Activate();
        window.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
        Thread.Sleep(350);
        using var bitmap = new System.Drawing.Bitmap(bounds.Width, bounds.Height,
            System.Drawing.Imaging.PixelFormat.Format24bppRgb);
        using (System.Drawing.Graphics graphics = System.Drawing.Graphics.FromImage(bitmap))
        {
            graphics.CopyFromScreen(bounds.Left, bounds.Top, 0, 0, bounds.Size,
                System.Drawing.CopyPixelOperation.SourceCopy);
        }

        string outputDirectory = Path.Combine(
            Environment.CurrentDirectory, "artifacts", "screenshots");
        Directory.CreateDirectory(outputDirectory);
        string outputPath = Path.Combine(outputDirectory, fileName);
        bitmap.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);

        if (!File.Exists(outputPath) || new FileInfo(outputPath).Length < 30_000)
            throw new InvalidOperationException($"La captura de escritorio {fileName} quedó vacía o incompleta.");
    }

    private static T Require<T>(FrameworkElement root, string name) where T : class =>
        root.FindName(name) is T element
            ? element
            : throw new InvalidOperationException($"No se encontró el control WPF: {name}");
}