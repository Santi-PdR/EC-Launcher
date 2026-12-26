using System.Diagnostics;
using System.IO;
using System.Text.Json;
using ECLauncher.Models;
using ECLauncher.Services;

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
    var javaExecutable = string.Equals(
        Path.GetFileName(javaPath),
        "javaw.exe",
        StringComparison.OrdinalIgnoreCase)
        ? Path.Combine(Path.GetDirectoryName(javaPath)!, "java.exe")
        : javaPath;

    if (!File.Exists(javaExecutable))
        throw new IOException($"No se encontró el ejecutable de consola de Java: {javaExecutable}");

    var javaStartInfo = new ProcessStartInfo
    {
        FileName = javaExecutable,
        Arguments = "-version",
        UseShellExecute = false,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        CreateNoWindow = true
    };

    using var javaProcess = Process.Start(javaStartInfo)
        ?? throw new InvalidOperationException("No se pudo iniciar Java para comprobar su instalación.");
    Task<string> javaOutputTask = javaProcess.StandardOutput.ReadToEndAsync();
    Task<string> javaErrorTask = javaProcess.StandardError.ReadToEndAsync();
    await javaProcess.WaitForExitAsync(timeout.Token);
    string javaOutput = await javaOutputTask;
    string javaError = await javaErrorTask;

    if (javaProcess.ExitCode != 0)
        throw new InvalidOperationException(
            $"Java se encontró, pero no pudo ejecutarse. Código: {javaProcess.ExitCode}. {javaError} {javaOutput}");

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
    if (!File.Exists(forgeJavaPath))
        throw new IOException($"No existe el Java asociado al perfil Forge: {forgeJavaPath}");

    Console.WriteLine($"Perfil Forge instalado: {forgeProfile}");
    Console.WriteLine($"Java de Forge: {forgeJavaPath}");

    Console.WriteLine("SMOKE TEST OK");
    Console.WriteLine($"Versión: {version.Id}");
    Console.WriteLine($"Manifiesto: {new FileInfo(versionJson).Length} bytes");
    Console.WriteLine($"Cliente: {new FileInfo(clientJar).Length} bytes");
    Console.WriteLine($"Bibliotecas .jar: {libraryJars.Length}");
    Console.WriteLine($"Índice de recursos: {assetId}");
    Console.WriteLine($"Java: {javaExecutable}");
    Console.WriteLine($"Java -version: {(string.IsNullOrWhiteSpace(javaError) ? javaOutput : javaError).Trim()}");
    Console.WriteLine($"Forge probado: {forgeProfile}");
    Console.WriteLine("Cancelación y reintento en la misma carpeta: correctos");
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
