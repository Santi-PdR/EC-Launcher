using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Text;
using System.Text.Json.Nodes;
using ECLauncher.Services;
using XboxAuthNet.Game.WindowsSecurity;
using CmlLib.Core.Auth;
using CmlLib.Core.Auth.Microsoft.Sessions;
using XboxAuthNet.Game.SessionStorages;
using ECLauncher.Models;
using CmlLib.Core.Installer.NeoForge.Versions;

var root = Path.Combine(Path.GetTempPath(), "ECLauncher-VanillaSmoke", Guid.NewGuid().ToString("N"));
var service = new MinecraftInstallationService();

try
{
    Console.WriteLine("Consultando las versiones estables oficiales...");
    var versions = await service.GetReleaseVersionsAsync();
    if (versions.Count == 0)
        throw new InvalidOperationException("Mojang no devolvió versiones estables.");

    var version = versions[0];
    Console.WriteLine($"Versión elegida: {version.Id} ({version.ReleaseTime:O})");
    Directory.CreateDirectory(root);
    await ModpackPlannerSmoke.RunAsync(root);
    await PlayerStatisticsSmoke.RunAsync(root);

    Console.WriteLine("Comprobando almacenamiento cifrado de cuentas Microsoft...");
    var authService = new MicrosoftAuthenticationService();
    if (authService.GetAccounts().Count != 0)
        throw new InvalidOperationException("El entorno de CI no debería contener cuentas guardadas.");

    string storageDirectory = Path.Combine(root, "secure-storage");
    Directory.CreateDirectory(storageDirectory);
    string protectedPath = Path.Combine(storageDirectory, "accounts.bin");
    const string tokenMarker = "EC_LAUNCHER_DPAPI_SMOKE_TOKEN_2026";
    var protectedStorage = new ProtectedJsonFileStorage(protectedPath);
    protectedStorage.Write(new JsonObject { ["accessToken"] = tokenMarker }, null);

    if (!File.Exists(protectedPath))
        throw new IOException("El almacenamiento protegido no creó el archivo esperado.");
    string encryptedText = Encoding.UTF8.GetString(await File.ReadAllBytesAsync(protectedPath));
    if (encryptedText.Contains(tokenMarker, StringComparison.Ordinal))
        throw new InvalidOperationException("El token de prueba aparece en texto legible dentro del archivo cifrado.");

    string? restoredToken = protectedStorage.ReadAsJsonNode()?["accessToken"]?.GetValue<string>();
    if (restoredToken != tokenMarker)
        throw new InvalidOperationException("El almacenamiento DPAPI no recuperó el dato de prueba.");

    string corruptPath = Path.Combine(storageDirectory, "corrupt.bin");
    await File.WriteAllBytesAsync(corruptPath, [1, 2, 3, 4, 5]);
    var corruptStorage = new ProtectedJsonFileStorage(corruptPath);
    if (corruptStorage.ReadAsJsonNode() is not null || File.Exists(corruptPath))
        throw new InvalidOperationException("Un archivo de cuenta ilegible no se limpió para permitir volver a iniciar sesión.");

    Console.WriteLine("Almacenamiento DPAPI: cifrado, lectura y recuperación de archivo dañado correctos.");

    Console.WriteLine("Comprobando persistencia de servidor seleccionado...");
    var selectedServerSettings = new LauncherSettings { SelectedServerId = "siege" };
    selectedServerSettings.SelectedJavaPath = @"C:\Java\jdk-21\bin\java.exe";
    var restoredServerSettings = JsonSerializer.Deserialize<LauncherSettings>(JsonSerializer.Serialize(selectedServerSettings));
    if (!string.Equals(restoredServerSettings?.SelectedServerId, "siege", StringComparison.Ordinal))
        throw new InvalidOperationException("No se conservó el servidor seleccionado al guardar las preferencias.");
    if (!string.Equals(restoredServerSettings?.SelectedJavaPath, selectedServerSettings.SelectedJavaPath, StringComparison.Ordinal))
        throw new InvalidOperationException("No se conservó la ruta de Java seleccionada en las preferencias.");

    var legacySettings = JsonSerializer.Deserialize<LauncherSettings>(
        """{"Installations":[],"SelectedGameDirectory":null}""");
    if (legacySettings is null || legacySettings.SelectedServerId is not null)
        throw new InvalidOperationException("Las preferencias antiguas sin servidor seleccionado no se pudieron leer.");


    string settingsFile = Path.Combine(root, "settings", "launcher-settings.json");
    var settingsStore = new InstallationSettingsService(new InstallationDiscoveryService(), settingsFile);
    string externalJavaPath = Path.Combine(root, "external-java", "bin", "java.exe");
    settingsStore.Save(
        Array.Empty<MinecraftInstallation>(), null, "siege", externalJavaPath,
        executionSettings: new MinecraftExecutionSettings(8192, false));
    LauncherSettings persistedSettings = settingsStore.Load();
    if (!string.Equals(
            persistedSettings.SelectedJavaPath,
            Path.GetFullPath(externalJavaPath),
            StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("La ruta Java externa no sobrevivió a Save/Load de las preferencias.");
    if (persistedSettings.MaximumRamMb != 8192 || persistedSettings.MinimizeOnGameStart)
        throw new InvalidOperationException("Los ajustes de RAM y minimizar no sobrevivieron a Save/Load.");

    settingsStore.Save(Array.Empty<MinecraftInstallation>(), null, "siege", null);
    LauncherSettings clearedJavaSettings = settingsStore.Load();
    if (clearedJavaSettings.SelectedJavaPath is not null)
        throw new InvalidOperationException("La preferencia Java externa no se limpió al volver al runtime administrado.");

    Console.WriteLine("Preferencias: servidor y Java externo seleccionados; formato anterior compatible.");

    Console.WriteLine("Comprobando inicio de proceso y valores predeterminados de ejecución...");
    var defaultExecutionSettings = new MinecraftExecutionSettings();
    defaultExecutionSettings.Validate();
    if (defaultExecutionSettings.MaximumRamMb != 6656 || !defaultExecutionSettings.MinimizeOnGameStart)
        throw new InvalidOperationException("Los valores predeterminados de ejecución deben ser 6,5 GB y minimizar activado.");

    string commandProcessor = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe";
    using (var testProcess = new Process
    {
        StartInfo = new ProcessStartInfo
        {
            FileName = commandProcessor,
            Arguments = "/c exit 0",
            UseShellExecute = false,
            CreateNoWindow = true
        }
    })
    {
        Process startedProcess = new MinecraftProcessRunner().Start(testProcess);
        using var processTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await startedProcess.WaitForExitAsync(processTimeout.Token);
        if (startedProcess.ExitCode != 0)
            throw new InvalidOperationException("El ejecutor no pudo iniciar un proceso de prueba de Windows.");
    }
    Console.WriteLine("Ejecución: RAM predeterminada, minimizar y arranque de proceso comprobados.");

    Console.WriteLine("Comprobando creación de sesión offline local...");
    var offlineSessionService = new OfflineSessionService();
    var offlineSession = offlineSessionService.CreateSession("ECLauncherSmoke");
    if (!string.Equals(offlineSession.Username, "ECLauncherSmoke", StringComparison.Ordinal))
        throw new InvalidOperationException("La sesión offline no conserva el nombre local elegido.");

    foreach (string invalidName in new[] { "ab", "nombre con espacios", "nombre-invalido", "usuario_demasiado_largo_17", "" })
    {
        bool rejected = false;
        try
        {
            _ = offlineSessionService.CreateSession(invalidName);
        }
        catch (ArgumentException)
        {
            rejected = true;
        }

        if (!rejected)
            throw new InvalidOperationException($"El nombre offline inválido no fue rechazado: '{invalidName}'.");
    }

    Console.WriteLine("Sesión offline: nombre local válido aceptado y nombres inválidos rechazados.");

    Console.WriteLine("El login Microsoft utiliza el navegador predeterminado; no requiere WebView2.");

    using (var cancellation = new CancellationTokenSource())
    {
        var progressReported = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelOnFirstProgress = new InlineProgress<MinecraftInstallProgress>(_ =>
        {
            if (progressReported.TrySetResult())
                cancellation.Cancel();
        });

        Console.WriteLine("Comprobando cancelación durante la instalación...");
        bool cancellationObserved = false;
        try
        {
            await service.InstallVanillaVersionAsync(
                root,
                version.Id,
                cancelOnFirstProgress,
                cancellation.Token);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            cancellationObserved = true;
        }

        if (!progressReported.Task.IsCompleted)
            throw new InvalidOperationException("La instalación no informó progreso; no se pudo probar la cancelación durante el trabajo.");
        if (!cancellationObserved)
            throw new InvalidOperationException("La instalación terminó sin observar la cancelación solicitada durante el progreso.");

        Console.WriteLine("Cancelación observada. Reintentando en la misma carpeta...");
    }

    using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(25));
    var progress = new InlineProgress<MinecraftInstallProgress>(value =>
    {
        if (value.TotalBytes > 0)
            Console.WriteLine($"{value.Message}: {value.CompletedBytes}/{value.TotalBytes} bytes");
        else if (value.TotalTasks > 0)
            Console.WriteLine($"{value.Message}: {value.CompletedTasks}/{value.TotalTasks}");
        else
            Console.WriteLine(value.Message);
    });

    await service.InstallVanillaVersionAsync(root, version.Id, progress, timeout.Token);

    var versionDirectory = Path.Combine(root, "versions", version.Id);
    var versionJson = Path.Combine(versionDirectory, $"{version.Id}.json");
    var clientJar = Path.Combine(versionDirectory, $"{version.Id}.jar");
    var librariesDirectory = Path.Combine(root, "libraries");
    var libraryJars = Directory.Exists(librariesDirectory)
        ? Directory.GetFiles(librariesDirectory, "*.jar", SearchOption.AllDirectories)
        : [];

    if (!File.Exists(versionJson))
        throw new IOException($"Falta el manifiesto de versión: {versionJson}");
    if (!File.Exists(clientJar))
        throw new IOException($"Falta el archivo principal del juego: {clientJar}");
    if (libraryJars.Length == 0)
        throw new IOException("No se descargaron bibliotecas .jar.");

    var javaPath = await service.GetJavaRuntimePathAsync(root, version.Id, timeout.Token);
    var javaRuntimeService = new JavaRuntimeService();
    JavaRuntimeInfo vanillaJava = await javaRuntimeService.ValidateAsync(javaPath, null, timeout.Token);
    Console.WriteLine($"Java Vanilla detectado y ejecutable: versión {vanillaJava.MajorVersion} ({vanillaJava.ExecutablePath})");

    Console.WriteLine("Comprobando detección de Java externo mediante JAVA_HOME y PATH...");
    string javaBinDirectory = Path.GetDirectoryName(javaPath)!;
    string javaHomeDirectory = Directory.GetParent(javaBinDirectory)!.FullName;
    var discoveryService = new JavaRuntimeDiscoveryService();
    IReadOnlyList<JavaRuntimeCandidate> discoveredJava = discoveryService.Discover(
        pathEnvironment: javaBinDirectory,
        javaHome: javaHomeDirectory,
        additionalDirectories: Array.Empty<string>());
    JavaRuntimeCandidate discoveredCandidate = discoveredJava.Single();
    if (!string.Equals(discoveredCandidate.ExecutablePath, javaPath, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("La detección de Java no devolvió el runtime externo esperado.");
    string selectedVanillaExternalJava = await service.GetJavaRuntimePathAsync(
        root, version.Id, timeout.Token, discoveredCandidate.ExecutablePath);
    if (!string.Equals(selectedVanillaExternalJava, javaPath, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("La selección de Java externo no se aplicó a la resolución del runtime.");
    Console.WriteLine($"Java externo para Vanilla detectado y validado: {selectedVanillaExternalJava}");

    bool wrongJavaVersionRejected = false;
    try
    {
        await javaRuntimeService.ValidateAsync(javaPath, vanillaJava.MajorVersion + 1, timeout.Token);
    }
    catch (InvalidOperationException)
    {
        wrongJavaVersionRejected = true;
    }
    if (!wrongJavaVersionRejected)
        throw new InvalidOperationException("La comprobación de Java no rechazó una versión principal incompatible.");

    using var metadata = JsonDocument.Parse(await File.ReadAllTextAsync(versionJson));
    if (!metadata.RootElement.TryGetProperty("assetIndex", out var assetIndex) ||
        !assetIndex.TryGetProperty("id", out var assetIdElement))
        throw new IOException("El manifiesto instalado no contiene un índice de recursos válido.");

    var assetId = assetIdElement.GetString();
    if (string.IsNullOrWhiteSpace(assetId))
        throw new IOException("El identificador del índice de recursos está vacío.");

    var assetIndexPath = Path.Combine(root, "assets", "indexes", $"{assetId}.json");
    if (!File.Exists(assetIndexPath))
        throw new IOException($"Falta el índice de recursos: {assetIndexPath}");

    Console.WriteLine("Comprobando el estado de preparación de instalaciones...");
    var readinessService = new InstallationReadinessService(new InstallationDiscoveryService());
    var vanillaReadiness = readinessService.Check(
        new MinecraftInstallation("Smoke", root, false, true),
        new ServerInfo("vanilla-smoke", "Vanilla de prueba", "Perfil de prueba", "127.0.0.1",
            requiresMicrosoftAuthentication: false,
            launchProfile: new ServerLaunchProfile(version.Id, MinecraftLoader.Vanilla, null, version.Id)));
    if (!vanillaReadiness.IsReadyForSelectedServer)
        throw new InvalidOperationException($"El perfil Vanilla real no se reconoció como preparado: {vanillaReadiness.Message}");

    var unconfiguredReadiness = readinessService.Check(
        new MinecraftInstallation("Smoke", root, false, true),
        new ServerInfo("unconfigured", "Servidor pendiente", "Sin perfil", "127.0.0.1",
            requiresMicrosoftAuthentication: false));
    if (!unconfiguredReadiness.IsRecognized || unconfiguredReadiness.IsReadyForSelectedServer)
        throw new InvalidOperationException("No se distinguió una instalación válida de un servidor sin perfil configurado.");
    Console.WriteLine("Vanilla reconocido como preparado; servidor sin perfil permanece pendiente.");

    Console.WriteLine("Consultando Forge para Minecraft 1.20.1...");
    const string forgeMinecraftVersion = "1.20.1";
    const string forgeVersion = "47.4.0";
    var forgeVersions = await service.GetForgeVersionsAsync(forgeMinecraftVersion);
    if (!forgeVersions.Any(item => item.ForgeVersionId == forgeVersion))
        throw new InvalidOperationException($"Forge {forgeVersion} no aparece en el catálogo oficial para Minecraft {forgeMinecraftVersion}.");

    Console.WriteLine($"Instalando Forge {forgeVersion} para Minecraft {forgeMinecraftVersion}...");
    var forgeProfile = await service.InstallForgeVersionAsync(
        root,
        forgeMinecraftVersion,
        forgeVersion,
        progress,
        timeout.Token);

    var forgeProfileJson = Path.Combine(root, "versions", forgeProfile, $"{forgeProfile}.json");
    if (!File.Exists(forgeProfileJson))
        throw new IOException($"No se creó el perfil Forge esperado: {forgeProfile}");

    var forgeJavaPath = await service.GetJavaRuntimePathAsync(root, forgeProfile, timeout.Token);
    JavaRuntimeInfo forgeJava = await new JavaRuntimeService().ValidateAsync(forgeJavaPath, 17, timeout.Token);

    string forgeBinDirectory = Path.GetDirectoryName(forgeJavaPath)!;
    string forgeJavaHome = Directory.GetParent(forgeBinDirectory)!.FullName;
    JavaRuntimeCandidate discoveredForgeJava = discoveryService.Discover(
        pathEnvironment: forgeBinDirectory,
        javaHome: forgeJavaHome,
        additionalDirectories: Array.Empty<string>()).Single();
    string selectedExternalJava = await service.GetJavaRuntimePathAsync(
        root, forgeProfile, timeout.Token, discoveredForgeJava.ExecutablePath);
    if (!string.Equals(selectedExternalJava, forgeJavaPath, StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("No se seleccionó el Java 17 externo compatible con Forge.");
    Console.WriteLine($"Java externo compatible con Forge seleccionado: {selectedExternalJava}");

    var forgeReadiness = readinessService.Check(
        new MinecraftInstallation("Smoke", root, false, true),
        new ServerInfo("forge-smoke", "Forge de prueba", "Perfil de prueba", "127.0.0.1",
            requiresMicrosoftAuthentication: false,
            launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", forgeProfile)));
    if (!forgeReadiness.IsReadyForSelectedServer)
        throw new InvalidOperationException($"El perfil Forge real no se reconoció como preparado: {forgeReadiness.Message}");

    Console.WriteLine($"Perfil Forge instalado: {forgeProfile}");
    Console.WriteLine($"Java de Forge: {forgeJavaPath}");
    Console.WriteLine($"Versión Java de Forge: {forgeJava.VersionText}");

    Console.WriteLine("Consultando versiones Fabric para Minecraft 1.20.1...");
    IReadOnlyList<FabricVersionOption> fabricVersions = await service.GetFabricVersionsAsync("1.20.1", timeout.Token);
    FabricVersionOption fabricVersion = fabricVersions.FirstOrDefault(item => item.IsStable)
        ?? fabricVersions.FirstOrDefault()
        ?? throw new InvalidOperationException("Fabric no devolvió versiones compatibles con Minecraft 1.20.1.");
    Console.WriteLine($"Instalando Fabric {fabricVersion.LoaderVersion} para Minecraft 1.20.1...");
    string fabricProfile = await service.InstallFabricVersionAsync(
        root, "1.20.1", fabricVersion.LoaderVersion, progress, timeout.Token);
    string fabricProfileJson = Path.Combine(root, "versions", fabricProfile, $"{fabricProfile}.json");
    if (!File.Exists(fabricProfileJson))
        throw new IOException($"No se creó el perfil Fabric esperado: {fabricProfile}");

    var fabricJavaPath = await service.GetJavaRuntimePathAsync(root, fabricProfile, timeout.Token);
    JavaRuntimeInfo fabricJava = await new JavaRuntimeService().ValidateAsync(fabricJavaPath, 17, timeout.Token);
    var fabricServer = new ServerInfo("fabric-smoke", "Fabric de prueba", "Perfil de prueba", "127.0.0.1",
        requiresMicrosoftAuthentication: false,
        launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Fabric, fabricVersion.LoaderVersion, fabricProfile));
    var fabricReadiness = readinessService.Check(
        new MinecraftInstallation("Smoke", root, false, true), fabricServer);
    if (!fabricReadiness.IsReadyForSelectedServer)
        throw new InvalidOperationException($"El perfil Fabric real no se reconoció como preparado: {fabricReadiness.Message}");

    Console.WriteLine($"Perfil Fabric instalado: {fabricProfile}");
    Console.WriteLine($"Java de Fabric: {fabricJavaPath} (versión {fabricJava.MajorVersion})");

    Console.WriteLine("Consultando NeoForge para Minecraft 1.20.2...");
    const string neoForgeMinecraftVersion = "1.20.2";
    IReadOnlyList<NeoForgeVersionOption> neoForgeVersions =
        await service.GetNeoForgeVersionsAsync(neoForgeMinecraftVersion);
    NeoForgeVersionOption neoForgeVersion = neoForgeVersions.FirstOrDefault()
        ?? throw new InvalidOperationException("NeoForge no devolvió versiones compatibles con Minecraft 1.20.2.");
    Console.WriteLine($"Instalando NeoForge {neoForgeVersion.VersionName} para Minecraft {neoForgeMinecraftVersion}...");
    string neoForgeProfile = await service.InstallNeoForgeVersionAsync(
        root, neoForgeMinecraftVersion, neoForgeVersion.VersionName, progress, timeout.Token);
    string neoForgeProfileJson = Path.Combine(root, "versions", neoForgeProfile, $"{neoForgeProfile}.json");
    if (!File.Exists(neoForgeProfileJson))
        throw new IOException($"No se creó el perfil NeoForge esperado: {neoForgeProfile}");
    string neoForgeJavaPath = await service.GetJavaRuntimePathAsync(root, neoForgeProfile, timeout.Token);
    JavaRuntimeInfo neoForgeJava = await new JavaRuntimeService().ValidateAsync(neoForgeJavaPath, 17, timeout.Token);
    var neoForgeServer = new ServerInfo("neoforge-smoke", "NeoForge de prueba", "Perfil de prueba", "127.0.0.1",
        requiresMicrosoftAuthentication: false,
        launchProfile: new ServerLaunchProfile(
            neoForgeMinecraftVersion, MinecraftLoader.NeoForge, neoForgeVersion.VersionName, neoForgeProfile));
    var neoForgeReadiness = readinessService.Check(
        new MinecraftInstallation("Smoke", root, false, true), neoForgeServer);
    if (!neoForgeReadiness.IsReadyForSelectedServer)
        throw new InvalidOperationException($"El perfil NeoForge real no se reconoció como preparado: {neoForgeReadiness.Message}");
    Console.WriteLine($"Perfil NeoForge instalado: {neoForgeProfile}");
    Console.WriteLine($"Java de NeoForge: {neoForgeJavaPath} (versión {neoForgeJava.MajorVersion})");
    Console.WriteLine("Comprobando el bloqueo de sesiones offline en servidores con autenticación oficial...");
    var launchService = new MinecraftLaunchService(service);
    var siegeServer = ServerCatalog.CreateDefault().Single(server => server.Id == "siege");
    var smokeInstallation = new MinecraftInstallation("Smoke", root, false, true);
    var smokeProfile = new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", forgeProfile);

    ServerInfo CreateConfiguredServer(string id, bool requiresMicrosoftAuthentication = false) =>
        new(
            id,
            "Servidor de prueba",
            "Perfil temporal de CI.",
            "127.0.0.1",
            25565,
            requiresMicrosoftAuthentication: requiresMicrosoftAuthentication,
            launchProfile: smokeProfile);

    async Task AssertLaunchBlockedAsync(string label, MinecraftLaunchRequest request)
    {
        bool blocked = false;
        try
        {
            using var unexpectedProcess = await launchService.PrepareGameProcessAsync(request, timeout.Token);
        }
        catch (LaunchBlockedException)
        {
            blocked = true;
        }

        if (!blocked)
            throw new InvalidOperationException($"La protección de lanzamiento no bloqueó el caso: {label}.");
        Console.WriteLine($"Bloqueo de seguridad correcto: {label}.");
    }

    var zeroPortServer = new ServerInfo(
        "zero-port", "Puerto inválido", "Prueba de seguridad.", "127.0.0.1", 0,
        requiresMicrosoftAuthentication: false, launchProfile: smokeProfile);
    await AssertLaunchBlockedAsync(
        "puerto de servidor igual a cero",
        new MinecraftLaunchRequest(
            zeroPortServer, smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await AssertLaunchBlockedAsync(
        "sesión offline para Siege",
        new MinecraftLaunchRequest(
            siegeServer, smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await AssertLaunchBlockedAsync(
        "sesión Microsoft sin cuenta Microsoft asociada",
        new MinecraftLaunchRequest(
            siegeServer, smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.Microsoft, null, 4096));

    JEGameAccount CreateTestMicrosoftAccount(string username, string uuid, string accessToken)
    {
        var storage = new InMemorySessionStorage();
        JEProfileSource.Default.Set(storage, new JEProfile { Username = username, UUID = uuid });
        JETokenSource.Default.Set(storage, new JEToken { AccessToken = accessToken });
        return new JEGameAccount(storage);
    }

    var matchingAccount = CreateTestMicrosoftAccount(
        "ECLauncherSmoke", "0123456789abcdef0123456789abcdef", "smoke-access-token");
    var matchingSession = matchingAccount.ToLauncherSession();
    var microsoftTestServer = CreateConfiguredServer("microsoft-test", requiresMicrosoftAuthentication: true);

    await AssertLaunchBlockedAsync(
        "Java externo 25 incompatible con el perfil Forge que exige Java 17",
        new MinecraftLaunchRequest(
            microsoftTestServer, smokeInstallation,
            matchingSession, LaunchSessionKind.Microsoft, matchingAccount, 4096,
            PreferredJavaPath: selectedVanillaExternalJava));

    await AssertLaunchBlockedAsync(
        "sesión Microsoft cuyo token no coincide con la cuenta elegida",
        new MinecraftLaunchRequest(
            microsoftTestServer, smokeInstallation,
            new MSession
            {
                Username = matchingSession.Username,
                UUID = matchingSession.UUID,
                AccessToken = "different-smoke-token",
                UserType = matchingSession.UserType,
                Xuid = matchingSession.Xuid
            },
            LaunchSessionKind.Microsoft, matchingAccount, 4096));

    Console.WriteLine("Comprobando que el perfil NeoForge real puede preparar el proceso...");
    using (var neoForgeProcess = await launchService.PrepareGameProcessAsync(
        new MinecraftLaunchRequest(
            neoForgeServer, smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"), LaunchSessionKind.OfflineLocal, null, 4096,
            PreferredJavaPath: neoForgeJavaPath),
        timeout.Token))
    {
        if (!string.Equals(neoForgeProcess.StartInfo.FileName, neoForgeJavaPath, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(neoForgeProcess.StartInfo.Arguments))
            throw new IOException("El proceso NeoForge no utilizó el Java validado o no generó argumentos.");
    }
    Console.WriteLine("Perfil NeoForge validado y proceso preparado correctamente.");
    Console.WriteLine("Comprobando que el perfil Fabric real puede preparar el proceso...");
    using (var fabricProcess = await launchService.PrepareGameProcessAsync(
        new MinecraftLaunchRequest(
            fabricServer, smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"), LaunchSessionKind.OfflineLocal, null, 4096,
            PreferredJavaPath: fabricJavaPath),
        timeout.Token))
    {
        if (!string.Equals(fabricProcess.StartInfo.FileName, fabricJavaPath, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(fabricProcess.StartInfo.Arguments))
            throw new IOException("El proceso Fabric no utilizó el Java validado o no generó argumentos.");
    }
    Console.WriteLine("Perfil Fabric validado y proceso preparado correctamente.");

    Console.WriteLine("Comprobando que una sesión derivada de la cuenta Microsoft seleccionada puede preparar el inicio...");
    using (var microsoftProcess = await launchService.PrepareGameProcessAsync(
        new MinecraftLaunchRequest(
            microsoftTestServer, smokeInstallation,
            matchingSession, LaunchSessionKind.Microsoft, matchingAccount, 4096,
            PreferredJavaPath: selectedExternalJava),
        timeout.Token))
    {
        if (string.IsNullOrWhiteSpace(microsoftProcess.StartInfo.FileName) ||
            !File.Exists(microsoftProcess.StartInfo.FileName) ||
            string.IsNullOrWhiteSpace(microsoftProcess.StartInfo.Arguments))
            throw new IOException("La sesión Microsoft coincidente no generó un comando de inicio válido.");
        if (!string.Equals(microsoftProcess.StartInfo.FileName, selectedExternalJava, StringComparison.OrdinalIgnoreCase))
            throw new IOException("El proceso preparado no utilizó el Java externo seleccionado.");
    }
    Console.WriteLine("Correspondencia de sesión Microsoft y cuenta seleccionada: correcta.");

    await AssertLaunchBlockedAsync(
        "tipo de sesión desconocido",
        new MinecraftLaunchRequest(
            CreateConfiguredServer("offline-test"), smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            (LaunchSessionKind)99, null, 4096));

    await AssertLaunchBlockedAsync(
        "identificador de perfil con recorrido de carpetas",
        new MinecraftLaunchRequest(
            new ServerInfo("offline-test", "Prueba", "Servidor local", "127.0.0.1",
                requiresMicrosoftAuthentication: false,
                launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", "../outside")),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await AssertLaunchBlockedAsync(
        "servidor sin perfil de Minecraft configurado",
        new MinecraftLaunchRequest(
            new ServerInfo("unconfigured", "Sin configurar", "Sin versión ni loader", "127.0.0.1",
                requiresMicrosoftAuthentication: false),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    Console.WriteLine("Comprobando que el perfil instalado corresponde a la versión y loader declarados...");
    string invalidProfileId = "invalid-forge-profile";
    string invalidProfileDirectory = Path.Combine(root, "versions", invalidProfileId);
    Directory.CreateDirectory(invalidProfileDirectory);
    await File.WriteAllTextAsync(
        Path.Combine(invalidProfileDirectory, $"{invalidProfileId}.json"),
        JsonSerializer.Serialize(new
        {
            id = invalidProfileId,
            inheritsFrom = "1.19.4",
            mainClass = "cpw.mods.bootstraplauncher.BootstrapLauncher",
            libraries = new[]
            {
                new { name = "net.minecraftforge:forge:1.20.1-47.4.0" }
            }
        }));
    var invalidInheritanceReadiness = readinessService.Check(
        smokeInstallation,
        new ServerInfo("invalid-inheritance", "Prueba", "Perfil inválido", "127.0.0.1",
            requiresMicrosoftAuthentication: false,
            launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", invalidProfileId)));
    if (invalidInheritanceReadiness.IsReadyForSelectedServer ||
        !invalidInheritanceReadiness.Message.Contains("hereda", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("El estado de preparación no detectó la herencia incorrecta del perfil Forge.");

    await AssertLaunchBlockedAsync(
        "perfil Forge que hereda de otra versión de Minecraft",
        new MinecraftLaunchRequest(
            new ServerInfo("invalid-inheritance", "Prueba", "Perfil inválido", "127.0.0.1",
                requiresMicrosoftAuthentication: false,
                launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", invalidProfileId)),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await File.WriteAllTextAsync(
        Path.Combine(invalidProfileDirectory, $"{invalidProfileId}.json"), "[]");
    var malformedReadiness = readinessService.Check(
        smokeInstallation,
        new ServerInfo("invalid-json-root", "Prueba", "Perfil inválido", "127.0.0.1",
            requiresMicrosoftAuthentication: false,
            launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", invalidProfileId)));
    if (malformedReadiness.IsReadyForSelectedServer ||
        !malformedReadiness.Message.Contains("JSON", StringComparison.OrdinalIgnoreCase))
        throw new InvalidOperationException("El estado de preparación no detectó el perfil JSON dañado.");

    await AssertLaunchBlockedAsync(
        "perfil con una raíz JSON que no es un objeto",
        new MinecraftLaunchRequest(
            new ServerInfo("invalid-json-root", "Prueba", "Perfil inválido", "127.0.0.1",
                requiresMicrosoftAuthentication: false,
                launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", invalidProfileId)),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await File.WriteAllTextAsync(
        Path.Combine(invalidProfileDirectory, $"{invalidProfileId}.json"),
        JsonSerializer.Serialize(new
        {
            id = invalidProfileId,
            inheritsFrom = "1.20.1",
            mainClass = "cpw.mods.bootstraplauncher.BootstrapLauncher",
            libraries = new[] { new { name = "org.example:wrong-loader:1.20.1-47.4.0" } }
        }));
    await AssertLaunchBlockedAsync(
        "perfil Forge sin la biblioteca Forge solicitada",
        new MinecraftLaunchRequest(
            new ServerInfo("missing-forge-library", "Prueba", "Perfil inválido", "127.0.0.1",
                requiresMicrosoftAuthentication: false,
                launchProfile: new ServerLaunchProfile("1.20.1", MinecraftLoader.Forge, "47.4.0", invalidProfileId)),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await AssertLaunchBlockedAsync(
        "servidor secreto",
        new MinecraftLaunchRequest(
            ServerCatalog.CreateDefault().Single(server => server.Id == "mystery"),
            smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 4096));

    await AssertLaunchBlockedAsync(
        "memoria fuera de límites",
        new MinecraftLaunchRequest(
            CreateConfiguredServer("offline-test"), smokeInstallation,
            MSession.CreateOfflineSession("ECLauncherSmoke"),
            LaunchSessionKind.OfflineLocal, null, 512));

    Console.WriteLine("Preparando un comando de inicio de prueba en un servidor explícitamente configurado sin autenticación oficial...");
    var localTestServer = CreateConfiguredServer("local-smoke");
    using (var launchProcess = await launchService.PrepareGameProcessAsync(new MinecraftLaunchRequest(
        localTestServer,
        smokeInstallation,
        MSession.CreateOfflineSession("ECLauncherSmoke"),
        LaunchSessionKind.OfflineLocal,
        null,
        4096), timeout.Token))
    {
        if (string.IsNullOrWhiteSpace(launchProcess.StartInfo.FileName) ||
            !File.Exists(launchProcess.StartInfo.FileName))
            throw new IOException("El servicio de lanzamiento no generó un comando con un ejecutable Java existente.");
        if (string.IsNullOrWhiteSpace(launchProcess.StartInfo.Arguments))
            throw new IOException("El servicio de lanzamiento generó un comando sin argumentos de Minecraft.");

        Console.WriteLine($"Ejecutable preparado: {launchProcess.StartInfo.FileName}");
        Console.WriteLine($"Argumentos preparados: {launchProcess.StartInfo.Arguments.Length} caracteres");
        Console.WriteLine("No se inicia el juego en CI: el runner no ofrece una sesión gráfica interactiva fiable.");
    }

    Console.WriteLine("SMOKE TEST OK");
    Console.WriteLine($"Versión vanilla: {version.Id}");
    Console.WriteLine($"Manifiesto: {new FileInfo(versionJson).Length} bytes");
    Console.WriteLine($"Cliente: {new FileInfo(clientJar).Length} bytes");
    Console.WriteLine($"Bibliotecas .jar: {libraryJars.Length}");
    Console.WriteLine($"Índice de recursos: {assetId}");
    Console.WriteLine($"Forge probado: {forgeProfile}");
    Console.WriteLine($"Java de Forge (se exige 17): {forgeJava.MajorVersion}");
    Console.WriteLine($"Fabric probado: {fabricProfile} (loader {fabricVersion.LoaderVersion})");
    Console.WriteLine($"Java de Fabric (se exige 17): {fabricJava.MajorVersion}");
    Console.WriteLine($"NeoForge probado: {neoForgeProfile} (loader {neoForgeVersion.VersionName})");
    Console.WriteLine($"Java de NeoForge (se exige 17): {neoForgeJava.MajorVersion}");
    Console.WriteLine("Comandos de inicio Forge, Fabric y NeoForge: generados y validados, no ejecutados");
    Console.WriteLine("Cancelación y reintento en la misma carpeta: correctos");
    Console.WriteLine("Almacenamiento cifrado de cuentas Microsoft: correcto");
}
catch (OperationCanceledException)
{
    Console.Error.WriteLine("La prueba se canceló o superó el límite de 25 minutos.");
    Environment.ExitCode = 2;
}
catch (Exception exception)
{
    Console.Error.WriteLine(exception);
    Environment.ExitCode = 1;
}
finally
{
    try
    {
        if (Directory.Exists(root))
            Directory.Delete(root, recursive: true);
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"Aviso: no se pudo limpiar la carpeta temporal: {exception.Message}");
    }
}

sealed class InlineProgress<T>(Action<T> report) : IProgress<T>
{
    public void Report(T value) => report(value);
}