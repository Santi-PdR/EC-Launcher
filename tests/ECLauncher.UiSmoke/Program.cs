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
        AssertSeasonalBranding();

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

            var settingsStore = new InstallationSettingsService(new InstallationDiscoveryService(), settingsFile);
            string customBackgroundPath = Path.Combine(settingsDirectory, "custom-siege-background.png");
            Directory.CreateDirectory(settingsDirectory);
            File.WriteAllText(customBackgroundPath, "This is deliberately not an image.");
            var customBackgrounds = new Dictionary<string, string> { ["siege"] = customBackgroundPath };
            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, "siege", unavailableJavaPath, "light", "#D7A85A", customBackgrounds, seasonThemeMode: "autumn", reduceMotion: true);
            LauncherSettings restoredSettings = settingsStore.Load();
            if (!restoredSettings.ReduceMotion)
                throw new InvalidOperationException("La preferencia de movimiento reducido no se restauró.");
            if (restoredSettings.SeasonThemeMode != "autumn")
                throw new InvalidOperationException("La preferencia de temporada manual no se restauró.");
            if (!string.Equals(
                    restoredSettings.SelectedJavaPath,
                    Path.GetFullPath(unavailableJavaPath),
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La ruta Java externa no se restauró desde el archivo de preferencias.");

            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, "siege", window.SelectedJavaPath, "light", "#D7A85A", customBackgrounds, seasonThemeMode: "auto", reduceMotion: false);
            LauncherSettings clearedSettings = settingsStore.Load();
            if (clearedSettings.SelectedJavaPath is not null)
                throw new InvalidOperationException("La preferencia Java no se limpió al guardar el runtime administrado.");

            if (clearedSettings.ThemeMode != "light" || clearedSettings.AccentColor != "#D7A85A" || clearedSettings.SeasonThemeMode != "auto" || clearedSettings.ReduceMotion ||
                !clearedSettings.ServerBackgroundPaths.TryGetValue("siege", out string? savedBackground) ||
                !string.Equals(savedBackground, customBackgroundPath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Las preferencias visuales no se conservaron al guardar otros ajustes.");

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
            settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, null, unavailableJavaPath, "dark", "#258BFF", customBackgrounds);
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
                MethodInfo updateSeasonalBranding = typeof(MainWindow).GetMethod(
                    "UpdateEditionBranding", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?? throw new MissingMethodException(nameof(MainWindow), "UpdateEditionBranding");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 12, 28)]);
                if (Require<Viewbox>(mainWindow, "WinterSnowOverlay").Visibility != Visibility.Visible ||
                    Require<Border>(mainWindow, "WinterHolidayBadge").Visibility != Visibility.Visible ||
                    Require<Viewbox>(mainWindow, "YearEndFireworksOverlay").Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La edición WINTERS debe mostrar nieve y ocultar los fuegos artificiales.");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 9, 22)]);
                if (Require<Canvas>(mainWindow, "SpringPetalsOverlay").Visibility != Visibility.Visible ||
                    Require<Canvas>(mainWindow, "SummerSunOverlay").Visibility != Visibility.Collapsed ||
                    Require<Canvas>(mainWindow, "AutumnLeavesOverlay").Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("La primavera debe mostrar solo su ambientación floral.");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 1, 15)]);
                if (Require<Canvas>(mainWindow, "SummerSunOverlay").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("El verano debe mostrar su ambientación solar.");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 4, 15)]);
                if (Require<Canvas>(mainWindow, "AutumnLeavesOverlay").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("El otoño debe mostrar sus hojas.");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 10, 31)]);
                if (Require<Canvas>(mainWindow, "HalloweenAtmosphereOverlay").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("Halloween debe mostrar su ambientación especial.");
                updateSeasonalBranding.Invoke(mainWindow, [new DateOnly(2026, 12, 30)]);

                if (Require<Viewbox>(mainWindow, "WinterSnowOverlay").Visibility != Visibility.Collapsed ||
                    Require<Viewbox>(mainWindow, "YearEndFireworksOverlay").Visibility != Visibility.Visible)
                    throw new InvalidOperationException("La edición de fin de año debe mostrar fuegos artificiales y ocultar la nieve.");
                updateSeasonalBranding.Invoke(mainWindow, [DateOnly.FromDateTime(DateTime.Now)]);
                MethodInfo loadDefaultBackground = typeof(MainWindow).GetMethod(
                    "ShowSiegeBackgroundAsync", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?? throw new MissingMethodException(nameof(MainWindow), "ShowSiegeBackgroundAsync");
                Task<bool> backgroundLoad = (Task<bool>)loadDefaultBackground.Invoke(mainWindow, [0])!;
                if (!backgroundLoad.GetAwaiter().GetResult())
                    throw new InvalidOperationException("No se pudo cargar el fondo Siege incluido tras rechazar la imagen personalizada dañada.");
                mainWindow.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
                CaptureWindowContent(mainWindow, "launcher-main.png");
                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                CaptureWindowContent(mainWindow, "experience-picker.png");
                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                Button accountButton = Require<Button>(mainWindow, "AccountButton");
                TextBlock playerName = Require<TextBlock>(mainWindow, "PlayerNameText");
                Popup accountPopup = Require<Popup>(mainWindow, "AccountPopup");
                Button sidebarAccountButton = Require<Button>(mainWindow, "SidebarAccountButton");
                TextBlock profileStatus = Require<TextBlock>(mainWindow, "PlayerProfileStatusText");
                if (playerName.Text != "Santi PDR" || accountPopup.IsOpen ||
                    profileStatus.Text != "Perfil local · Sin sesión")
                    throw new InvalidOperationException("La barra lateral debe mostrar el perfil Santi PDR sin fingir una sesión Microsoft.");
                if (!sidebarAccountButton.IsEnabled || accountButton.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("El acceso a la cuenta debe estar integrado en el panel lateral.");
                if (Application.Current.Resources["AccentBrush"] is not SolidColorBrush accent ||
                    accent.Color != Color.FromRgb(0x25, 0x8B, 0xFF))
                    throw new InvalidOperationException("El tema inicial debe usar el azul de Eternal Craft.");
                if (Application.Current.Resources["SidebarBrush"] is not SolidColorBrush sidebar ||
                    sidebar.Color != Color.FromRgb(0x0A, 0x20, 0x38))
                    throw new InvalidOperationException("La barra lateral debe usar el nuevo tono azul marino.");
                ItemsControl serverChoices = Require<ItemsControl>(mainWindow, "SidebarServerList");
                Border serverChoicesPanel = Require<Border>(mainWindow, "SidebarServerChoicesPanel");
                if (!ReferenceEquals(serverChoices.ItemsSource, mainWindow.PublicServers) ||
                    serverChoicesPanel.Visibility != Visibility.Collapsed ||
                    mainWindow.Servers.FirstOrDefault(server => server.Id == "siege")?.IsSelected != true ||
                    !mainWindow.PublicServers.Any(server => server.Id == "eternal-season-3" &&
                        server.Name == "ETERNAL · SEASON 3") ||
                    mainWindow.PublicServers.Count != 4 ||
                    mainWindow.PublicServers.Any(server => server.IsSecret))
                    throw new InvalidOperationException("El selector lateral debe ofrecer solo las cuatro experiencias públicas, iniciar en Siege y mantener oculta la experiencia reservada.");

                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                if (serverChoicesPanel.Visibility != Visibility.Visible)
                    throw new InvalidOperationException("El menú Servidores debe desplegar las experiencias solo cuando el jugador lo solicita.");
                InvokePrivateEvent(mainWindow, "ServersNavigationButton_Click");
                if (serverChoicesPanel.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("El selector de experiencias debe poder recogerse después de elegir.");
                if (mainWindow.FindName("ServerSelectionList") is not null)
                    throw new InvalidOperationException("La portada no debe volver a mostrar tarjetas duplicadas de otras experiencias.");

                ColumnDefinition sidebarColumn = Require<ColumnDefinition>(mainWindow, "SidebarColumn");
                StackPanel brandText = Require<StackPanel>(mainWindow, "BrandTextPanel");
                TextBlock serverGlyph = Require<TextBlock>(mainWindow, "ServersNavGlyph");
                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                if (sidebarColumn.Width.Value != 84 || brandText.Visibility != Visibility.Collapsed ||
                    serverGlyph.Visibility != Visibility.Visible)
                    throw new InvalidOperationException("El rail lateral debe poder mantenerse compacto con sus iconos visibles.");
                InvokePrivateEvent(mainWindow, "SidebarToggleButton_Click");
                if (sidebarColumn.Width.Value != 220 || brandText.Visibility != Visibility.Visible ||
                    serverGlyph.Visibility != Visibility.Collapsed)
                    throw new InvalidOperationException("El panel lateral debe poder expandirse y recuperar sus etiquetas.");
                Border launcherLogo = Require<Border>(mainWindow, "LauncherLogoMark");
                Image launcherLogoImage = Require<Image>(mainWindow, "LauncherLogoImage");
                Border activeNavigation = Require<Border>(mainWindow, "SidebarActiveIndicator");
                if (launcherLogo.Width != 44 || launcherLogo.Height != 44 ||
                    launcherLogoImage.Source is not BitmapSource { PixelWidth: >= 90, PixelHeight: >= 80 } ||
                    activeNavigation.Background is not SolidColorBrush activeBrush ||
                    activeBrush.Color != accent.Color)
                    throw new InvalidOperationException("El icono original debe cargarse como imagen y el indicador lateral debe conservar el azul de Eternal Craft.");
                Image fallbackHeroImage = Require<Image>(mainWindow, "ServerHeroImage");
                Border heroBanner = Require<Border>(mainWindow, "ServerHeroBorder");
                if (heroBanner.MinHeight != 390 || !double.IsPositiveInfinity(heroBanner.MaxHeight) || heroBanner.ActualHeight < 390 ||
                    fallbackHeroImage.Opacity <= 0.2 ||
                    fallbackHeroImage.Visibility != Visibility.Visible ||
                    fallbackHeroImage.Source is not BitmapSource { IsFrozen: true })
                    throw new InvalidOperationException(
                        $"No se restauró correctamente el fondo Siege: visibility={fallbackHeroImage.Visibility}; opacity={fallbackHeroImage.Opacity:0.00}; source={fallbackHeroImage.Source?.GetType().Name ?? "null"}; frozen={(fallbackHeroImage.Source as BitmapSource)?.IsFrozen}; height={heroBanner.ActualHeight:0}.");

                TextBlock heroTitle = Require<TextBlock>(mainWindow, "ServerHeroTitleText");
                if (heroTitle.Text != "SIEGE" ||
                    mainWindow.FindName("ServerHeroMarkText") is not null ||
                    mainWindow.FindName("SiegeGalleryBar") is not null ||
                    mainWindow.FindName("ChangeExperienceButton") is not null)
                    throw new InvalidOperationException("La portada debe mostrar el nombre de la experiencia sin emblemas ni paneles de escenarios.");
                Button openFolderButton = Require<Button>(mainWindow, "OpenInstallationFolderButton");
                Button ramQuickButton = Require<Button>(mainWindow, "RamQuickButton");
                if (openFolderButton.IsEnabled || ramQuickButton.Content?.ToString()?.StartsWith("RAM ·", StringComparison.Ordinal) != true)
                    throw new InvalidOperationException("Las acciones rápidas deben mostrar RAM y mantener deshabilitada la carpeta si no hay instalación.");

                TextBlock editionLabel = Require<TextBlock>(mainWindow, "BrandEditionText");
                DateOnly localToday = DateOnly.FromDateTime(DateTime.Now);
                if (editionLabel.Text != SeasonalBrandingService.GetBrandLabel(localToday))
                    throw new InvalidOperationException("La identidad estacional no se aplicó a la interfaz principal.");

                Button launcherUpdateButton = Require<Button>(mainWindow, "LauncherUpdateButton");
                if (!launcherUpdateButton.IsEnabled ||
                    Require<TextBlock>(mainWindow, "UpdateNavLabel").Text != "Buscar actualizaciones")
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
                Border? disabledPlayBorder = playButton.Template.FindName("PlayButtonBorder", playButton) as Border;
                StackPanel heroCopy = Require<StackPanel>(mainWindow, "ServerHeroCopy");
                if (heroCopy.VerticalAlignment != System.Windows.VerticalAlignment.Top || heroCopy.HorizontalAlignment != System.Windows.HorizontalAlignment.Left)
                    throw new InvalidOperationException("El título de Siege debe quedar en la zona superior izquierda, sin competir con marcas o elementos del fondo en la parte inferior.");
                if (playButton.Width != 166 || playButton.Height != 52 || playButton.FontSize != 15 || playButton.Content?.ToString() != "JUGAR" ||
                    playButton.IsEnabled || disabledPlayBorder?.Background is not SolidColorBrush disabledPlayBrush ||
                    disabledPlayBrush.Color != (Color)ColorConverter.ConvertFromString("#274968"))
                    throw new InvalidOperationException("Jugar debe conservar su jerarquía principal y permanecer deshabilitado hasta validar el inicio real de Minecraft.");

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

                var appearanceDialog = new AppearanceWindow(
                    "light", "#D7A85A", "siege", "SIEGE", customBackgroundPath);
                try
                {
                    ComboBox appearanceTheme = Require<ComboBox>(appearanceDialog, "ThemeModeComboBox");
                    ComboBox appearanceAccent = Require<ComboBox>(appearanceDialog, "AccentColorComboBox");
                    appearanceTheme.SelectedItem = appearanceTheme.Items
                        .OfType<ComboBoxItem>().Single(item => item.Tag as string == "dark");
                    appearanceAccent.SelectedItem = appearanceAccent.Items
                        .OfType<ComboBoxItem>().Single(item => item.Tag as string == "#C65C52");

                    InvokePrivateEvent(appearanceDialog, "ResetBackgroundButton_Click");
                    if (!appearanceDialog.ResetBackground)
                        throw new InvalidOperationException("La prueba no preparó la restauración del fondo.");

                    InvokePrivate(mainWindow, "ApplyAppearanceDialogResult", appearanceDialog, false);
                    LauncherSettings cancelledAppearance = settingsStore.Load();
                    if (cancelledAppearance.ThemeMode != "dark" ||
                        cancelledAppearance.AccentColor != "#258BFF" ||
                        !cancelledAppearance.ServerBackgroundPaths.ContainsKey("siege"))
                        throw new InvalidOperationException("Cancelar la personalización modificó preferencias que debían conservarse.");

                    InvokePrivate(mainWindow, "ApplyAppearanceDialogResult", appearanceDialog, true);
                    LauncherSettings savedAppearance = settingsStore.Load();
                    if (savedAppearance.ThemeMode != "dark" ||
                        savedAppearance.AccentColor != "#C65C52" ||
                        savedAppearance.ServerBackgroundPaths.ContainsKey("siege"))
                        throw new InvalidOperationException("Guardar la personalización no aplicó tema, acento y restauración de fondo juntos.");

                    var savedAccentBrush = Application.Current.Resources["AccentBrush"] as SolidColorBrush;
                    var savedWindowBrush = Application.Current.Resources["WindowBrush"] as SolidColorBrush;
                    if (savedAccentBrush?.Color != Color.FromRgb(198, 92, 82) ||
                        savedWindowBrush?.Color != Color.FromRgb(7, 19, 33))
                        throw new InvalidOperationException("Guardar la personalización no actualizó los recursos visuales en tiempo real.");
                }
                finally
                {
                    appearanceDialog.Close();
                }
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
                Image heroImage = Require<Image>(reopenedMainWindow, "ServerHeroImage");
                TextBlock heroTitle = Require<TextBlock>(reopenedMainWindow, "ServerHeroTitleText");
                TextBlock heroDescription = Require<TextBlock>(reopenedMainWindow, "ServerHeroDescriptionText");
                if (heroTitle.Text != "SIEGE" ||
                    !heroDescription.Text.Contains("Dummies vs Noobs", StringComparison.Ordinal) ||
                    heroImage.Visibility != Visibility.Visible ||
                    heroImage.Source is not BitmapSource { IsFrozen: true })
                    throw new InvalidOperationException($"Cabecera Siege incorrecta: title={heroTitle.Text}; description={heroDescription.Text}; visibility={heroImage.Visibility}; source={heroImage.Source?.GetType().FullName ?? "null"}; frozen={(heroImage.Source as BitmapSource)?.IsFrozen}.");

                var accentBrush = Application.Current.Resources["AccentBrush"] as SolidColorBrush;
                var windowBrush = Application.Current.Resources["WindowBrush"] as SolidColorBrush;
                if (accentBrush?.Color != Color.FromRgb(198, 92, 82) ||
                    windowBrush?.Color != Color.FromRgb(7, 19, 33))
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

            Console.WriteLine("WPF UI SMOKE OK");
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

    private static void AssertSeasonalBranding()
    {
        var winterDate = new DateOnly(2026, 12, 28);
        var yearEndDate = new DateOnly(2026, 12, 29);
        var lastDayOfYear = new DateOnly(2026, 12, 31);
        var newYearDate = new DateOnly(2027, 1, 1);

        if (SeasonalBrandingService.GetEdition(winterDate) != LauncherEdition.Winters ||
            SeasonalBrandingService.GetBrandLabel(winterDate) != "WINTERS · LAUNCHER")
            throw new InvalidOperationException("La edición WINTERS no respeta el calendario configurado.");
        if (SeasonalBrandingService.GetEdition(yearEndDate) != LauncherEdition.EndOfYear ||
            SeasonalBrandingService.GetBrandLabel(yearEndDate) != "FIN DE AÑO · 2026" ||
            SeasonalBrandingService.GetWelcomeSubtitle(yearEndDate) != "Cerramos el año con nuevas aventuras." ||
            SeasonalBrandingService.GetBrandColor(yearEndDate, "#55B8FF") != "#D7A85A")
            throw new InvalidOperationException("La edición de fin de año no se activa con su identidad ámbar.");
        if (SeasonalBrandingService.GetEdition(lastDayOfYear) != LauncherEdition.EndOfYear)
            throw new InvalidOperationException("La edición de fin de año debe mantenerse hasta el 31 de diciembre.");
        if (SeasonalBrandingService.GetEdition(newYearDate) != LauncherEdition.Summer ||
            SeasonalBrandingService.GetBrandLabel(newYearDate) != "VERANO" ||
            SeasonalBrandingService.GetBrandColor(newYearDate, "#55B8FF") != "#D6A34A")
            throw new InvalidOperationException("El verano austral debe comenzar con el calendario local.");
        if (SeasonalBrandingService.GetEdition(new DateOnly(2026, 4, 15)) != LauncherEdition.Autumn ||
            SeasonalBrandingService.GetEdition(new DateOnly(2026, 7, 15)) != LauncherEdition.Winter ||
            SeasonalBrandingService.GetEdition(new DateOnly(2026, 10, 15)) != LauncherEdition.Spring ||
            SeasonalBrandingService.GetEdition(new DateOnly(2026, 10, 31)) != LauncherEdition.Halloween)
            throw new InvalidOperationException("Las estaciones del hemisferio sur y Halloween deben activarse en sus fechas.");
        if (SeasonalBrandingService.GetEdition(newYearDate, "autumn") != LauncherEdition.Autumn ||
            SeasonalBrandingService.GetBrandColor(newYearDate, "#55B8FF", "halloween") != "#C66BE0" ||
            SeasonalBrandingService.GetEdition(newYearDate, "christmas") != LauncherEdition.Winters)
            throw new InvalidOperationException("La selección manual debe permitir previsualizar y mantener una temporada.");
    }

    private static void AssertAppearanceWindow()
    {
        string temporaryDirectory = Path.Combine(
            Path.GetTempPath(), "ECLauncher-AppearanceSmoke-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temporaryDirectory);
        string invalidImagePath = Path.Combine(temporaryDirectory, "damaged-background.png");
        File.WriteAllText(invalidImagePath, "This is deliberately not an image.");
        string missingImagePath = Path.Combine(temporaryDirectory, "removed-background.png");

        var window = new AppearanceWindow("dark", "#55B8FF", "siege", "SIEGE", invalidImagePath);
        try
        {
            ComboBox theme = Require<ComboBox>(window, "ThemeModeComboBox");
            ComboBox accent = Require<ComboBox>(window, "AccentColorComboBox");
            ComboBox season = Require<ComboBox>(window, "SeasonThemeComboBox");
            Button choose = Require<Button>(window, "ChooseBackgroundButton");
            Button reset = Require<Button>(window, "ResetBackgroundButton");
            Image preview = Require<Image>(window, "BackgroundPreviewImage");
            TextBlock placeholder = Require<TextBlock>(window, "BackgroundPreviewPlaceholder");
            if (theme.SelectedItem is not ComboBoxItem { Tag: "dark" })
                throw new InvalidOperationException("La personalización no restauró el tema oscuro.");
            if (theme.Background is not SolidColorBrush inputBackground ||
                inputBackground.Color != Color.FromRgb(0x12, 0x1B, 0x28) ||
                theme.Foreground is not SolidColorBrush inputForeground ||
                inputForeground.Color != Color.FromRgb(0xF4, 0xF8, 0xFF))
                throw new InvalidOperationException("Los selectores deben usar el estilo oscuro y el texto claro del launcher.");
            if (season.SelectedItem is not ComboBoxItem { Tag: "auto" })
                throw new InvalidOperationException("La personalización debe iniciar en modo de temporada automática.");
            if (accent.SelectedItem is not ComboBoxItem { Tag: "#55B8FF" })
                throw new InvalidOperationException("La personalización no restauró el acento elegido.");
            if (!choose.IsEnabled || !reset.IsEnabled)
                throw new InvalidOperationException("Los controles de fondo deben estar disponibles para un servidor seleccionado.");
            if (preview.Source is not null || placeholder.Visibility != Visibility.Visible)
                throw new InvalidOperationException("Una imagen personalizada dañada debe mostrar el estado de vista previa predeterminada.");
            if (!window.ResetBackground || window.SelectedBackgroundPath is not null)
                throw new InvalidOperationException("Guardar una personalización con una imagen dañada debe limpiar la ruta antigua.");
        }
        finally
        {
            window.Close();
        }

        var dvnWindow = new AppearanceWindow("dark", "#55B8FF", "siege", "SIEGE", null, "halloween", true);
            if (dvnWindow.FindName("DvnBackgroundPresetButton_Click") is not null)
                throw new InvalidOperationException("El manejador de galería no debe ser un control visual.");
            if (dvnWindow.FindName("DvnBackgroundComboBox") is not ComboBox { Items.Count: 4, Visibility: Visibility.Collapsed })
                throw new InvalidOperationException("Los cuatro fondos DvN deben permanecer disponibles como presets internos.");
        try
        {
            dvnWindow.Show();
            dvnWindow.Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
            CaptureWindowContent(dvnWindow, "appearance-settings.png");
            ComboBox dvnBackgrounds = Require<ComboBox>(dvnWindow, "DvnBackgroundComboBox");
            if (Require<UniformGrid>(dvnWindow, "DvnBackgroundGallery").Columns != 4 ||
                Require<UniformGrid>(dvnWindow, "DvnBackgroundGallery").Rows != 1)
                throw new InvalidOperationException("La galería DvN debe mostrar sus cuatro fondos en una sola fila.");
            if (Require<ComboBox>(dvnWindow, "SeasonThemeComboBox").SelectedItem is not ComboBoxItem { Tag: "halloween" } ||
                dvnWindow.SelectedSeasonThemeMode != "halloween" ||
                Require<CheckBox>(dvnWindow, "ReduceMotionCheckBox").IsChecked != true ||
                !Require<TextBlock>(dvnWindow, "SeasonPreviewText").Text.StartsWith("HALLOWEEN", StringComparison.Ordinal))
                throw new InvalidOperationException("La ventana debe conservar la temporada manual elegida.");
            Image dvnPreview = Require<Image>(dvnWindow, "BackgroundPreviewImage");
            if (dvnBackgrounds.Items.Count != 4 || dvnPreview.Source is null)
                throw new InvalidOperationException("Siege debe mostrar cuatro fondos DvN reales y una vista previa predeterminada.");

            ComboBoxItem assault = dvnBackgrounds.Items.OfType<ComboBoxItem>()
                .Single(item => item.Content as string == "Dummies Assault");
            dvnBackgrounds.SelectedItem = assault;
            if (dvnWindow.SelectedBackgroundPath is not string selectedPath ||
                !selectedPath.EndsWith("/dummies_assault.png", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Elegir un fondo DvN debe guardar el recurso real seleccionado.");
            if (Require<Button>(dvnWindow, "DvnPreset1").BorderBrush is not SolidColorBrush selectedBorder ||
                selectedBorder.Color != Color.FromRgb(0x55, 0xB8, 0xFF))
                throw new InvalidOperationException("La tarjeta del fondo seleccionado debe destacar con el color de acento.");

            InvokePrivateEvent(dvnWindow, "ResetBackgroundButton_Click");
            if (dvnWindow.SelectedBackgroundPath is not null || !dvnWindow.ResetBackground)
                throw new InvalidOperationException("Restaurar debe volver al fondo DvN predeterminado.");
        }
        finally
        {
            dvnWindow.Close();
        }

        var missingWindow = new AppearanceWindow("dark", "#55B8FF", "siege", "SIEGE", missingImagePath);
        try
        {
            if (!missingWindow.ResetBackground || missingWindow.SelectedBackgroundPath is not null)
                throw new InvalidOperationException("Una ruta de fondo eliminada debe limpiarse al guardar la personalización.");
        }
        finally
        {
            missingWindow.Close();
            Directory.Delete(temporaryDirectory, recursive: true);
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
            if (!ramValue.Text.Contains("8192", StringComparison.Ordinal) ||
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
            "https://i.ytimg.com/vi/O7wMQSagXws/hqdefault.jpg",
            "https://i.ytimg.com/vi/LqaM33B5lHQ/hqdefault.jpg",
            "https://i.ytimg.com/vi/FyWFcjbhsAE/hqdefault.jpg",
            "https://i.ytimg.com/vi/Wevv6M-CJR0/maxresdefault.jpg",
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