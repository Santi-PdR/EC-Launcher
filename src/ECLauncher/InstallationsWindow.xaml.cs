using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class InstallationsWindow : Window
{
    private readonly InstallationDiscoveryService _discoveryService;
    private readonly MinecraftInstallationService _minecraftService = new();
    private readonly InstallationReadinessService _readinessService;
    private readonly JavaRuntimeDiscoveryService _javaDiscoveryService = new();
    private readonly JavaRuntimeService _javaRuntimeService = new();
    private readonly ServerInfo? _selectedServer;
    private CancellationTokenSource? _installCancellation;
    private bool _isInstalling;
    private bool _isLoadingLoaderVersions;
    private int _loaderRequestId;

    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];
    public ObservableCollection<MinecraftVersionOption> AvailableVersions { get; } = [];
    public ObservableCollection<ForgeVersionOption> AvailableForgeVersions { get; } = [];
    public ObservableCollection<FabricVersionOption> AvailableFabricVersions { get; } = [];
    public ObservableCollection<NeoForgeVersionOption> AvailableNeoForgeVersions { get; } = [];
    public ObservableCollection<JavaRuntimeCandidate> AvailableJavaRuntimes { get; } = [];

    public MinecraftInstallation? SelectedInstallation { get; private set; }
    public string? SelectedJavaPath { get; private set; }

    public InstallationsWindow(
        IEnumerable<MinecraftInstallation> installations,
        MinecraftInstallation? selectedInstallation,
        InstallationDiscoveryService discoveryService,
        ServerInfo? selectedServer,
        string? selectedJavaPath = null)
    {
        InitializeComponent();
        _discoveryService = discoveryService;
        _selectedServer = selectedServer;
        SelectedJavaPath = selectedJavaPath;
        _readinessService = new InstallationReadinessService(discoveryService);
        VersionComboBox.ItemsSource = AvailableVersions;
        JavaRuntimeComboBox.ItemsSource = AvailableJavaRuntimes;
        ForgeVersionComboBox.ItemsSource = AvailableForgeVersions;
        FabricVersionComboBox.ItemsSource = AvailableFabricVersions;
        NeoForgeVersionComboBox.ItemsSource = AvailableNeoForgeVersions;

        foreach (MinecraftInstallation installation in installations)
            Installations.Add(installation);

        InstallationsList.ItemsSource = Installations;

        if (selectedInstallation is not null)
            InstallationsList.SelectedValue = selectedInstallation.GameDirectory;
        else if (Installations.Count > 0)
            InstallationsList.SelectedIndex = 0;

        Loaded += InstallationsWindow_Loaded;
        Closing += InstallationsWindow_Closing;
    }

    private async void InstallationsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        RefreshJavaRuntimes();
        await LoadVersionsAsync();
    }

    private void RefreshJavaRuntimes()
    {
        string? previousSelection = (JavaRuntimeComboBox.SelectedItem as JavaRuntimeCandidate)?.ExecutablePath
            ?? SelectedJavaPath;
        IReadOnlyList<JavaRuntimeCandidate> candidates = _javaDiscoveryService.Discover();
        AvailableJavaRuntimes.Clear();
        foreach (JavaRuntimeCandidate candidate in candidates)
            AvailableJavaRuntimes.Add(candidate);

        if (!string.IsNullOrWhiteSpace(previousSelection))
        {
            JavaRuntimeCandidate? selected = AvailableJavaRuntimes.FirstOrDefault(candidate =>
                string.Equals(candidate.ExecutablePath, previousSelection, StringComparison.OrdinalIgnoreCase));
            if (selected is null && File.Exists(previousSelection))
            {
                selected = new JavaRuntimeCandidate(previousSelection, "Guardado");
                AvailableJavaRuntimes.Insert(0, selected);
            }
            JavaRuntimeComboBox.SelectedItem = selected;
        }
        else if (AvailableJavaRuntimes.Count > 0)
        {
            JavaRuntimeComboBox.SelectedIndex = 0;
        }

        if (!string.IsNullOrWhiteSpace(previousSelection) && !File.Exists(previousSelection))
        {
            SelectedJavaPath = null;
            JavaStatusText.Text = "El Java guardado ya no está disponible. Detecta otra instalación o elige java.exe manualmente.";
        }
        else
            JavaStatusText.Text = AvailableJavaRuntimes.Count == 0
                ? "No se encontraron instalaciones externas. Puedes examinar y elegir java.exe manualmente."
                : $"Se encontraron {AvailableJavaRuntimes.Count} posibles instalaciones. Comprueba una antes de usarla.";
    }

    private void DetectJavaButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshJavaRuntimes();
    }

    private void BrowseJavaButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Selecciona el ejecutable java.exe",
            Filter = "Java (java.exe)|java.exe|Todos los archivos (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        var candidate = new JavaRuntimeCandidate(dialog.FileName, "Elegido manualmente");
        JavaRuntimeCandidate? existing = AvailableJavaRuntimes.FirstOrDefault(item =>
            string.Equals(item.ExecutablePath, candidate.ExecutablePath, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            AvailableJavaRuntimes.Insert(0, candidate);
            existing = candidate;
        }
        JavaRuntimeComboBox.SelectedItem = existing;
        JavaStatusText.Text = "Archivo seleccionado. Pulsa «Comprobar y usar» para validar su versión.";
    }

    private async void UseSelectedJavaButton_Click(object sender, RoutedEventArgs e)
    {
        if (JavaRuntimeComboBox.SelectedItem is not JavaRuntimeCandidate candidate)
        {
            JavaStatusText.Text = "Selecciona una instalación de Java o examina java.exe.";
            return;
        }

        JavaRuntimeComboBox.IsEnabled = false;
        JavaStatusText.Text = "Comprobando que Java se pueda ejecutar...";
        try
        {
            JavaRuntimeInfo runtime = await _javaRuntimeService.ValidateAsync(candidate.ExecutablePath);
            SelectedJavaPath = runtime.ExecutablePath;
            JavaStatusText.Text = $"Java {runtime.MajorVersion} comprobado correctamente. Se usará al iniciar Minecraft cuando sea compatible.";
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or TimeoutException or ArgumentException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
        {
            SelectedJavaPath = null;
            JavaStatusText.Text = $"No se pudo usar esa instalación: {exception.Message}";
        }
        finally
        {
            JavaRuntimeComboBox.IsEnabled = true;
        }
    }

    private void UseManagedJavaButton_Click(object sender, RoutedEventArgs e)
    {
        SelectedJavaPath = null;
        JavaStatusText.Text = "Se utilizará el Java que Minecraft/CmlLib seleccione automáticamente.";
    }

    private bool IsForgeSelected =>
        LoaderComboBox.SelectedItem is ComboBoxItem { Tag: "forge" };

    private bool IsFabricSelected =>
        LoaderComboBox.SelectedItem is ComboBoxItem { Tag: "fabric" };

    private bool IsNeoForgeSelected =>
        LoaderComboBox.SelectedItem is ComboBoxItem { Tag: "neoforge" };

    private async Task LoadVersionsAsync()
    {
        if (_isInstalling)
            return;

        RefreshVersionsButton.IsEnabled = false;
        VersionComboBox.IsEnabled = false;
        InstallVersionButton.IsEnabled = false;
        InstallStatusText.Text = "Consultando versiones oficiales de Minecraft...";
        try
        {
            IReadOnlyList<MinecraftVersionOption> versions =
                await _minecraftService.GetReleaseVersionsAsync();

            AvailableVersions.Clear();
            foreach (MinecraftVersionOption version in versions)
                AvailableVersions.Add(version);

            if (AvailableVersions.Count > 0)
            {
                VersionComboBox.SelectedIndex = 0;
                VersionComboBox.IsEnabled = true;
                InstallStatusText.Text = $"{AvailableVersions.Count} versiones oficiales disponibles.";
            }
            else
            {
                InstallStatusText.Text = "No se encontraron versiones estables.";
            }

            UpdateLoaderPresentation();
            UpdateInstallButtonState();
        }
        catch (HttpRequestException)
        {
            InstallStatusText.Text = "No se pudo consultar la lista oficial. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (TaskCanceledException)
        {
            InstallStatusText.Text = "La consulta tardó demasiado. Puedes volver a intentarlo.";
        }
        catch (Exception exception)
        {
            InstallStatusText.Text = $"No se pudo cargar la lista: {exception.Message}";
        }
        finally
        {
            RefreshVersionsButton.IsEnabled = true;
        }
    }

    private void InstallationsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateInstallButtonState();
        UpdateReadinessPresentation();
    }

    private void UpdateReadinessPresentation()
    {
        InstallationReadiness readiness = _readinessService.Check(
            InstallationsList.SelectedItem as MinecraftInstallation, _selectedServer);
        ReadinessText.Text = readiness.Message;
        ReadinessText.Foreground = readiness.IsReadyForSelectedServer
            ? System.Windows.Media.Brushes.LightGreen
            : readiness.IsRecognized
                ? System.Windows.Media.Brushes.Khaki
                : System.Windows.Media.Brushes.Salmon;
    }

    private async void LoaderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded)
            return;

        UpdateLoaderPresentation();
        if (IsForgeSelected)
            await LoadForgeVersionsAsync();
        else if (IsFabricSelected)
            await LoadFabricVersionsAsync();
        else if (IsNeoForgeSelected)
            await LoadNeoForgeVersionsAsync();
        else
        {
            _loaderRequestId++;
            _isLoadingLoaderVersions = false;
            AvailableForgeVersions.Clear();
            AvailableFabricVersions.Clear();
            AvailableNeoForgeVersions.Clear();
            UpdateInstallButtonState();
        }
    }

    private async void VersionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded)
            return;

        if (IsForgeSelected)
            await LoadForgeVersionsAsync();
        else if (IsFabricSelected)
            await LoadFabricVersionsAsync();
        else if (IsNeoForgeSelected)
            await LoadNeoForgeVersionsAsync();
    }

    private async Task LoadForgeVersionsAsync()
    {
        if (_isInstalling || VersionComboBox.SelectedItem is not MinecraftVersionOption minecraftVersion)
            return;

        int requestId = ++_loaderRequestId;
        _isLoadingLoaderVersions = true;
        ForgeVersionComboBox.IsEnabled = false;
        InstallVersionButton.IsEnabled = false;
        AvailableForgeVersions.Clear();
        InstallStatusText.Text = $"Consultando versiones de Forge para Minecraft {minecraftVersion.Id}...";

        try
        {
            IReadOnlyList<ForgeVersionOption> versions =
                await _minecraftService.GetForgeVersionsAsync(minecraftVersion.Id);

            if (requestId != _loaderRequestId || !IsForgeSelected ||
                VersionComboBox.SelectedItem is not MinecraftVersionOption selected ||
                selected.Id != minecraftVersion.Id)
                return;

            foreach (ForgeVersionOption version in versions)
                AvailableForgeVersions.Add(version);

            if (AvailableForgeVersions.Count > 0)
            {
                ForgeVersionComboBox.SelectedIndex = AvailableForgeVersions
                    .Select((version, index) => (version, index))
                    .FirstOrDefault(item => item.version.ForgeVersionId == "47.4.0").index;
                ForgeVersionComboBox.IsEnabled = true;
                InstallStatusText.Text = $"{AvailableForgeVersions.Count} versiones Forge disponibles para Minecraft {minecraftVersion.Id}.";
            }
            else
            {
                InstallStatusText.Text = $"No hay versiones Forge disponibles para Minecraft {minecraftVersion.Id}.";
            }
        }
        catch (HttpRequestException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "No se pudo consultar Forge. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (TaskCanceledException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "La consulta de Forge tardó demasiado. Puedes volver a intentarlo.";
        }
        catch (Exception exception)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = $"No se pudo cargar Forge: {exception.Message}";
        }
        finally
        {
            if (requestId == _loaderRequestId)
            {
                _isLoadingLoaderVersions = false;
                UpdateLoaderPresentation();
                UpdateInstallButtonState();
            }
        }
    }

    private async Task LoadFabricVersionsAsync()
    {
        if (_isInstalling || VersionComboBox.SelectedItem is not MinecraftVersionOption minecraftVersion)
            return;

        int requestId = ++_loaderRequestId;
        _isLoadingLoaderVersions = true;
        FabricVersionComboBox.IsEnabled = false;
        InstallVersionButton.IsEnabled = false;
        AvailableFabricVersions.Clear();
        InstallStatusText.Text = $"Consultando versiones de Fabric para Minecraft {minecraftVersion.Id}...";

        try
        {
            IReadOnlyList<FabricVersionOption> versions =
                await _minecraftService.GetFabricVersionsAsync(minecraftVersion.Id);

            if (requestId != _loaderRequestId || !IsFabricSelected ||
                VersionComboBox.SelectedItem is not MinecraftVersionOption selected ||
                selected.Id != minecraftVersion.Id)
                return;

            foreach (FabricVersionOption version in versions)
                AvailableFabricVersions.Add(version);

            if (AvailableFabricVersions.Count > 0)
            {
                FabricVersionComboBox.SelectedIndex = 0;
                FabricVersionComboBox.IsEnabled = true;
                InstallStatusText.Text = $"{AvailableFabricVersions.Count} versiones de Fabric disponibles para Minecraft {minecraftVersion.Id}.";
            }
            else
            {
                InstallStatusText.Text = $"No hay versiones de Fabric disponibles para Minecraft {minecraftVersion.Id}.";
            }
        }
        catch (HttpRequestException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "No se pudo consultar Fabric. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (TaskCanceledException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "La consulta de Fabric tardó demasiado. Puedes volver a intentarlo.";
        }
        catch (Exception exception)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = $"No se pudo cargar Fabric: {exception.Message}";
        }
        finally
        {
            if (requestId == _loaderRequestId)
            {
                _isLoadingLoaderVersions = false;
                UpdateLoaderPresentation();
                UpdateInstallButtonState();
            }
        }
    }

    private async Task LoadNeoForgeVersionsAsync()
    {
        if (_isInstalling || VersionComboBox.SelectedItem is not MinecraftVersionOption minecraftVersion)
            return;

        int requestId = ++_loaderRequestId;
        _isLoadingLoaderVersions = true;
        NeoForgeVersionComboBox.IsEnabled = false;
        InstallVersionButton.IsEnabled = false;
        AvailableNeoForgeVersions.Clear();
        InstallStatusText.Text = $"Consultando versiones de NeoForge para Minecraft {minecraftVersion.Id}...";

        try
        {
            IReadOnlyList<NeoForgeVersionOption> versions =
                await _minecraftService.GetNeoForgeVersionsAsync(minecraftVersion.Id);
            if (requestId != _loaderRequestId || !IsNeoForgeSelected ||
                VersionComboBox.SelectedItem is not MinecraftVersionOption selected || selected.Id != minecraftVersion.Id)
                return;
            foreach (NeoForgeVersionOption version in versions)
                AvailableNeoForgeVersions.Add(version);
            if (AvailableNeoForgeVersions.Count > 0)
            {
                NeoForgeVersionComboBox.SelectedIndex = 0;
                NeoForgeVersionComboBox.IsEnabled = true;
                InstallStatusText.Text = $"{AvailableNeoForgeVersions.Count} versiones NeoForge disponibles para Minecraft {minecraftVersion.Id}.";
            }
            else
                InstallStatusText.Text = $"No hay versiones NeoForge disponibles para Minecraft {minecraftVersion.Id}.";
        }
        catch (HttpRequestException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "No se pudo consultar NeoForge. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (TaskCanceledException)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = "La consulta de NeoForge tardó demasiado. Puedes volver a intentarlo.";
        }
        catch (Exception exception)
        {
            if (requestId == _loaderRequestId)
                InstallStatusText.Text = $"No se pudo cargar NeoForge: {exception.Message}";
        }
        finally
        {
            if (requestId == _loaderRequestId)
            {
                _isLoadingLoaderVersions = false;
                UpdateLoaderPresentation();
                UpdateInstallButtonState();
            }
        }
    }
    private void UpdateLoaderPresentation()
    {
        bool forge = IsForgeSelected;
        bool fabric = IsFabricSelected;
        bool neoForge = IsNeoForgeSelected;
        ForgeVersionComboBox.Visibility = forge ? Visibility.Visible : Visibility.Collapsed;
        FabricVersionComboBox.Visibility = fabric ? Visibility.Visible : Visibility.Collapsed;
        NeoForgeVersionComboBox.Visibility = neoForge ? Visibility.Visible : Visibility.Collapsed;
        LoaderHintText.Text = forge
            ? "Forge se instala junto a la versión de Minecraft elegida. Para SIEGE, el mod cliente declara 1.20.1 y Forge 47.4.0; esto aún no confirma la versión del servidor."
            : fabric
                ? "Fabric se instala junto a la versión de Minecraft elegida. Selecciona una versión del cargador compatible."
                : neoForge
                    ? "NeoForge está disponible desde Minecraft 1.20.2. Selecciona una versión compatible del cargador."
                    : "Se instalará una versión estable oficial de Minecraft sin cargador de mods.";
        if (!forge)
            ForgeVersionComboBox.IsEnabled = false;
        if (!fabric)
            FabricVersionComboBox.IsEnabled = false;
        if (!neoForge)
            NeoForgeVersionComboBox.IsEnabled = false;
    }

    private void UpdateInstallButtonState()
    {
        InstallVersionButton.IsEnabled =
            !_isInstalling &&
            !_isLoadingLoaderVersions &&
            InstallationsList.SelectedItem is MinecraftInstallation &&
            VersionComboBox.SelectedItem is MinecraftVersionOption &&
            (!IsForgeSelected || ForgeVersionComboBox.SelectedItem is ForgeVersionOption) &&
            (!IsFabricSelected || FabricVersionComboBox.SelectedItem is FabricVersionOption) &&
            (!IsNeoForgeSelected || NeoForgeVersionComboBox.SelectedItem is NeoForgeVersionOption);
    }

    private async void RefreshVersionsButton_Click(object sender, RoutedEventArgs e)
    {
        await LoadVersionsAsync();
    }

    private async void InstallVersionButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isInstalling ||
            InstallationsList.SelectedItem is not MinecraftInstallation installation ||
            VersionComboBox.SelectedItem is not MinecraftVersionOption version)
            return;

        ForgeVersionOption? forgeVersion = IsForgeSelected
            ? ForgeVersionComboBox.SelectedItem as ForgeVersionOption
            : null;
        FabricVersionOption? fabricVersion = IsFabricSelected
            ? FabricVersionComboBox.SelectedItem as FabricVersionOption
            : null;
        NeoForgeVersionOption? neoForgeVersion = IsNeoForgeSelected
            ? NeoForgeVersionComboBox.SelectedItem as NeoForgeVersionOption
            : null;
        if ((IsForgeSelected && forgeVersion is null) ||
            (IsFabricSelected && fabricVersion is null) ||
            (IsNeoForgeSelected && neoForgeVersion is null))
            return;

        string packageName = forgeVersion is not null
            ? $"Minecraft {version.Id} + Forge {forgeVersion.ForgeVersionId}"
            : fabricVersion is not null
                ? $"Minecraft {version.Id} + Fabric {fabricVersion.LoaderVersion}"
                : neoForgeVersion is not null
                    ? $"Minecraft {version.Id} + NeoForge {neoForgeVersion.VersionName}"
                    : $"Minecraft {version.Id}";

        if (!installation.IsManaged)
        {
            MessageBoxResult confirmation = MessageBox.Show(
                $"Vas a instalar {packageName} dentro de esta carpeta:\n\n{installation.GameDirectory}\n\n" +
                "Esto añadirá o actualizará archivos de Minecraft en esa ubicación. Tus mundos y configuraciones no se borrarán intencionalmente. ¿Quieres continuar?",
                "Confirmar instalación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;
        }

        _isInstalling = true;
        _installCancellation = new CancellationTokenSource();
        SetInstallationControlsEnabled(false);
        InstallProgressBar.Visibility = Visibility.Visible;
        InstallProgressBar.IsIndeterminate = true;
        InstallProgressBar.Value = 0;
        CancelInstallButton.Visibility = Visibility.Visible;
        InstallStatusText.Text = $"Preparando {packageName}...";

        var progress = new Progress<MinecraftInstallProgress>(value =>
        {
            if (value.TotalTasks > 0)
            {
                InstallProgressBar.IsIndeterminate = false;
                InstallProgressBar.Value = Math.Clamp(
                    value.CompletedTasks * 100d / value.TotalTasks, 0, 100);
                InstallStatusText.Text = $"{value.Message} ({value.CompletedTasks}/{value.TotalTasks})";
            }
            else if (value.TotalBytes > 0)
            {
                InstallProgressBar.IsIndeterminate = false;
                InstallProgressBar.Value = Math.Clamp(
                    value.CompletedBytes * 100d / value.TotalBytes, 0, 100);
                InstallStatusText.Text = $"{value.Message} ({FormatBytes(value.CompletedBytes)} / {FormatBytes(value.TotalBytes)})";
            }
            else
            {
                InstallStatusText.Text = value.Message;
            }
        });

        try
        {
            if (forgeVersion is not null)
            {
                string profile = await _minecraftService.InstallForgeVersionAsync(
                    installation.GameDirectory,
                    version.Id,
                    forgeVersion.ForgeVersionId,
                    progress,
                    _installCancellation.Token);
                InstallStatusText.Text = $"Minecraft {version.Id} + Forge {forgeVersion.ForgeVersionId} se instaló como {profile}.";
            }
            else if (fabricVersion is not null)
            {
                string profile = await _minecraftService.InstallFabricVersionAsync(
                    installation.GameDirectory,
                    version.Id,
                    fabricVersion.LoaderVersion,
                    progress,
                    _installCancellation.Token);
                InstallStatusText.Text = $"Minecraft {version.Id} + Fabric {fabricVersion.LoaderVersion} se instaló como {profile}.";
            }
            else if (neoForgeVersion is not null)
            {
                string profile = await _minecraftService.InstallNeoForgeVersionAsync(
                    installation.GameDirectory,
                    version.Id,
                    neoForgeVersion.VersionName,
                    progress,
                    _installCancellation.Token,
                    SelectedJavaPath);
                InstallStatusText.Text = $"Minecraft {version.Id} + NeoForge {neoForgeVersion.VersionName} se instaló como {profile}.";
            }
            else
            {
                await _minecraftService.InstallVanillaVersionAsync(
                    installation.GameDirectory,
                    version.Id,
                    progress,
                    _installCancellation.Token);
            }

            InstallProgressBar.IsIndeterminate = false;
            InstallProgressBar.Value = 100;
            InstallStatusText.Text = $"{packageName} se instaló correctamente en {installation.Name}.";
        }
        catch (OperationCanceledException)
        {
            InstallStatusText.Text = "Instalación cancelada. Los archivos que ya se descargaron pueden permanecer en la carpeta.";
        }
        catch (HttpRequestException)
        {
            InstallStatusText.Text = "Falló la descarga desde los servidores oficiales. Comprueba tu conexión e inténtalo de nuevo.";
        }
        catch (Exception exception)
        {
            InstallStatusText.Text = $"No se pudo completar la instalación: {exception.Message}";
        }
        finally
        {
            _installCancellation.Dispose();
            _installCancellation = null;
            _isInstalling = false;
            CancelInstallButton.Visibility = Visibility.Collapsed;
            CancelInstallButton.IsEnabled = true;
            SetInstallationControlsEnabled(true);
            UpdateInstallButtonState();
            UpdateReadinessPresentation();
        }
    }

    private void InstallationsWindow_Closing(object? sender, CancelEventArgs e)
    {
        if (!_isInstalling)
            return;

        e.Cancel = true;
        MessageBox.Show(
            "La instalación sigue en curso. Pulsa «Cancelar» y espera a que termine la cancelación antes de cerrar.",
            "Instalación en curso",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void CancelInstallButton_Click(object sender, RoutedEventArgs e)
    {
        CancelInstallButton.IsEnabled = false;
        _installCancellation?.Cancel();
        InstallStatusText.Text = "Cancelando de forma segura...";
    }

    private static string FormatBytes(long bytes)
    {
        const double megabyte = 1024d * 1024d;
        return bytes >= megabyte
            ? $"{bytes / megabyte:0.0} MB"
            : $"{bytes / 1024d:0} KB";
    }

    private void SetInstallationControlsEnabled(bool enabled)
    {
        InstallationsList.IsEnabled = enabled;
        LoaderComboBox.IsEnabled = enabled;
        VersionComboBox.IsEnabled = enabled && AvailableVersions.Count > 0;
        ForgeVersionComboBox.IsEnabled = enabled && IsForgeSelected && AvailableForgeVersions.Count > 0;
        FabricVersionComboBox.IsEnabled = enabled && IsFabricSelected && AvailableFabricVersions.Count > 0;
        NeoForgeVersionComboBox.IsEnabled = enabled && IsNeoForgeSelected && AvailableNeoForgeVersions.Count > 0;
        RefreshVersionsButton.IsEnabled = enabled;
        InstallVersionButton.IsEnabled = enabled;
        NewInstallationName.IsEnabled = enabled;
    }

    private void CreateNewButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            MinecraftInstallation installation = _discoveryService.CreateNewInstallation(NewInstallationName.Text);
            MinecraftInstallation? existing = Installations.FirstOrDefault(item =>
                string.Equals(item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                Installations.Add(installation);
                existing = installation;
            }

            InstallationsList.SelectedItem = existing;
            FeedbackText.Text = "Carpeta independiente creada. Ahora puedes instalar Minecraft o Forge.";
            UpdateReadinessPresentation();
        }
        catch (ArgumentException exception)
        {
            FeedbackText.Text = exception.Message;
        }
        catch (IOException exception)
        {
            FeedbackText.Text = exception.Message;
        }
        catch (UnauthorizedAccessException)
        {
            FeedbackText.Text = "Windows no permitió crear la carpeta. Comprueba los permisos de esa ubicación.";
        }
    }

    private void AddExistingButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Selecciona una instalación existente de Minecraft Java",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            MinecraftInstallation installation = _discoveryService.CreateSelectedInstallation(dialog.FolderName);
            MinecraftInstallation? existing = Installations.FirstOrDefault(item =>
                string.Equals(item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                Installations.Add(installation);
                existing = installation;
            }

            InstallationsList.SelectedItem = existing;
            FeedbackText.Text = "Instalación añadida. No se modificará hasta que confirmes una instalación.";
            UpdateReadinessPresentation();
        }
        catch (InvalidDataException exception)
        {
            FeedbackText.Text = exception.Message;
        }
    }

    private void UseSelectedButton_Click(object sender, RoutedEventArgs e)
    {
        if (InstallationsList.SelectedItem is not MinecraftInstallation installation)
        {
            FeedbackText.Text = "Selecciona una instalación de la lista.";
            return;
        }

        SelectedInstallation = installation;
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (_isInstalling)
        {
            MessageBox.Show(
                "Cancela primero la descarga para cerrar esta ventana.",
                "Instalación en curso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        DialogResult = false;
    }
}