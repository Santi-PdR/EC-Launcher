using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ECLauncher.Models;
using ECLauncher.Services;

internal static class ModpackPlannerSmoke
{
    public static async Task RunAsync(string temporaryRoot)
    {
        string root = Path.Combine(temporaryRoot, "modpack-planner");
        Directory.CreateDirectory(root);
        try
        {
            await WriteAsync(root, "mods/changed.jar", "old-managed");
            await WriteAsync(root, "config/required.json", "old-required");
            await WriteAsync(root, "config/removed.json", "owner-file");
            await WriteAsync(root, "config/edited.json", "player-edited");
            await WriteAsync(root, "config/user.json", "personal-file");
            await WriteAsync(root, "mods/personal-added-by-player.jar", "personal-mod");
            await WriteAsync(root, "mods/required-edited.jar", "player-custom-mod");

            string oldManagedHash = Hash("old-managed");
            string newManagedHash = Hash("new-managed");
            string oldRequiredHash = Hash("old-required");
            string newRequiredHash = Hash("new-required");
            string removedHash = Hash("owner-file");
            string baselineEditedHash = Hash("original-file");
            string requiredEditedHash = Hash("official-old-mod");

            var previous = new ModpackManifest(
                1, "siege", "1.0.0", DateTimeOffset.UtcNow.AddDays(-1), "Versión anterior",
                [
                    Entry("mods/changed.jar", oldManagedHash, "old-managed"),
                    Entry("config/required.json", oldRequiredHash, "old-required"),
                    Entry("config/removed.json", removedHash, "owner-file"),
                    Entry("config/edited.json", baselineEditedHash, "original-file"),
                    Entry("mods/required-edited.jar", requiredEditedHash, "official-old-mod")
                ]);
            var published = new ModpackManifest(
                1, "siege", "1.1.0", DateTimeOffset.UtcNow, "Actualización de prueba",
                [
                    Entry("mods/changed.jar", newManagedHash, "new-managed"),
                    Entry("config/required.json", newRequiredHash, "new-required", ModpackFileConflictPolicy.ReplaceRequired),
                    Entry("mods/new.jar", Hash("new-file"), "new-file"),
                    Entry("config/user.json", Hash("owner-default"), "owner-default"),
                    Entry("mods/required-edited.jar", Hash("official-new-mod"), "official-new-mod", ModpackFileConflictPolicy.ReplaceRequired)
                ]);

            var planner = new ModpackUpdatePlanner();
            ModpackUpdatePlan plan = await planner.BuildPlanAsync(root, previous, published);
            var actions = plan.Actions.ToDictionary(action => action.Path, StringComparer.OrdinalIgnoreCase);

            Assert(actions["mods/changed.jar"].Kind == ModpackSyncActionKind.Download,
                "Un archivo sin cambios locales debe actualizarse de forma incremental.");
            Assert(actions["config/required.json"].Kind == ModpackSyncActionKind.ReplaceRequired,
                "Una configuración obligatoria debe identificarse como reemplazo explícito.");
            Assert(actions["mods/new.jar"].Kind == ModpackSyncActionKind.Download,
                "Un archivo nuevo debe descargarse.");
            Assert(actions["config/user.json"].Kind == ModpackSyncActionKind.PreserveLocal,
                "Un archivo local sin historial debe conservarse por defecto.");
            Assert(actions["config/removed.json"].Kind == ModpackSyncActionKind.Remove,
                "Un archivo retirado y sin cambios locales debe marcarse para eliminar.");
            Assert(actions["config/edited.json"].Kind == ModpackSyncActionKind.PreserveLocal,
                "Un archivo retirado con cambios locales debe conservarse.");
            Assert(!actions.ContainsKey("mods/personal-added-by-player.jar"),
                "Un mod personal no incluido en el manifiesto oficial debe quedar fuera del plan de cambios.");
            Assert(actions["mods/required-edited.jar"].Kind == ModpackSyncActionKind.PreserveLocal,
                "Un mod con cambios locales debe conservarse incluso si el manifiesto marca el archivo como obligatorio.");

            bool traversalRejected = false;
            try
            {
                ModpackManifestValidator.Validate(published with
                {
                    Files = [Entry("../outside.txt", Hash("bad"), "bad")]
                });
            }
            catch (InvalidDataException)
            {
                traversalRejected = true;
            }
            Assert(traversalRejected, "El manifiesto debe rechazar rutas que intentan salir de la instalación.");

            bool insecureUrlRejected = false;
            try
            {
                ModpackManifestValidator.Validate(published with
                {
                    Files = [new ModpackFileEntry("mods/bad.jar", 1, Hash("x"), "http://files.example/bad.jar")]
                });
            }
            catch (InvalidDataException)
            {
                insecureUrlRejected = true;
            }
            Assert(insecureUrlRejected, "El manifiesto debe rechazar descargas que no usan HTTPS.");

            bool wrongServerRejected = false;
            try
            {
                ModpackManifestValidator.Validate(published, "ghouls");
            }
            catch (InvalidDataException)
            {
                wrongServerRejected = true;
            }
            Assert(wrongServerRejected, "Un manifiesto no puede aplicarse a otro servidor.");

            Console.WriteLine("Planificador de modpacks: altas, cambios, obligatorios, preservación y eliminaciones comprobados.");
            Console.WriteLine("Seguridad del manifiesto: rutas relativas, HTTPS y servidor de destino comprobados.");
            await AssertTransactionalApplyAndRollbackAsync(root);
            await AssertPublicationPlanAsync(root);
            await AssertManifestClientAndCoordinatorAsync(root);
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }

    private static async Task AssertManifestClientAndCoordinatorAsync(string temporaryRoot)
    {
        string root = Path.Combine(temporaryRoot, "modpack-coordinator");
        Directory.CreateDirectory(root);
        await WriteAsync(root, "mods/app.jar", "client-old");

        ModpackFileEntry oldFile = Entry("mods/app.jar", Hash("client-old"), "client-old");
        ModpackFileEntry newFile = Entry("mods/app.jar", Hash("client-new"), "client-new");
        var installed = new ModpackManifest(
            1, "siege", "5.0.0", DateTimeOffset.UtcNow.AddDays(-1), "Anterior", [oldFile]);
        var published = new ModpackManifest(
            1, "siege", "5.1.0", DateTimeOffset.UtcNow, "Actualización", [newFile]);

        string metadata = Path.Combine(root, ".ec-launcher");
        Directory.CreateDirectory(metadata);
        await File.WriteAllTextAsync(
            Path.Combine(metadata, "installed-manifest.json"),
            JsonSerializer.Serialize(installed, ModpackManifestJson.CreateOptions()));

        byte[] manifestBytes = Encoding.UTF8.GetBytes(
            JsonSerializer.Serialize(published, ModpackManifestJson.CreateOptions()));
        using var manifestHttp = new HttpClient(new MemoryManifestHandler(manifestBytes));
        using var downloadHttp = new HttpClient(new MemoryDownloadHandler(new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [newFile.DownloadUrl] = Encoding.UTF8.GetBytes("client-new")
        }));

        var coordinator = new ModpackUpdateCoordinator(
            new ModpackManifestClient(manifestHttp),
            new ModpackUpdatePlanner(),
            new ModpackSyncService(downloadHttp));
        ModpackUpdatePreview preview = await coordinator.PreviewAsync(
            root, new Uri("https://api.example/modpacks/siege/latest"), "siege");

        Assert(preview.InstalledManifest?.Version == "5.0.0" &&
               preview.PublishedManifest.Version == "5.1.0" &&
               preview.Plan.Actions.Single().Kind == ModpackSyncActionKind.Download,
            "El coordinador debe obtener el manifiesto remoto y preparar la comparación local.");

        bool wrongServerRejected = false;
        try
        {
            await new ModpackManifestClient(manifestHttp).FetchAsync(
                new Uri("https://api.example/modpacks/siege/latest"), "ghouls");
        }
        catch (InvalidDataException)
        {
            wrongServerRejected = true;
        }
        Assert(wrongServerRejected, "El cliente debe rechazar un manifiesto de otro servidor.");

        bool insecureEndpointRejected = false;
        try
        {
            await new ModpackManifestClient(manifestHttp).FetchAsync(
                new Uri("http://api.example/modpacks/siege/latest"), "siege");
        }
        catch (InvalidDataException)
        {
            insecureEndpointRejected = true;
        }
        Assert(insecureEndpointRejected, "El cliente debe rechazar endpoints de manifiestos que no usan HTTPS.");

        ModpackSyncResult result = await coordinator.ApplyAsync(root, preview);
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "mods/app.jar")) == "client-new",
            "El coordinador debe aplicar la versión publicada después de la vista previa.");
        await coordinator.RollbackAsync(root, result.BackupId);
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "mods/app.jar")) == "client-old",
            "El coordinador debe poder restaurar la versión anterior.");
        ModpackManifest? restored = await new ModpackSyncService(downloadHttp)
            .LoadInstalledManifestAsync(root, "siege");
        Assert(restored?.Version == "5.0.0",
            "El rollback debe restaurar también el manifiesto instalado anterior.");

        Console.WriteLine("Cliente/coordinador: HTTPS, servidor correcto, vista previa, aplicación y rollback integrados comprobados.");
    }

    private sealed class MemoryManifestHandler(byte[] body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                RequestMessage = request,
                Content = new ByteArrayContent(body)
            });
        }
    }

    private static async Task AssertPublicationPlanAsync(string temporaryRoot)
    {
        string source = Path.Combine(temporaryRoot, "owner-source");
        Directory.CreateDirectory(source);
        await WriteAsync(source, "mods/keep.jar", "keep");
        await WriteAsync(source, "mods/update.jar", "new-update");
        await WriteAsync(source, "config/added.json", "added");
        await WriteAsync(source, ".ec-launcher/installed-manifest.json", "internal");

        var previous = new ModpackManifest(
            1, "siege", "4.0.0", DateTimeOffset.UtcNow.AddDays(-1), null,
            [
                Entry("mods/keep.jar", Hash("keep"), "keep"),
                Entry("mods/update.jar", Hash("old-update"), "old-update"),
                Entry("config/removed.json", Hash("removed"), "removed")
            ]);

        ModpackPublicationPlan plan = await new ModpackPublicationPlanner().BuildPlanAsync(
            source, "siege", "4.1.0", previous);
        var changes = plan.Changes.ToDictionary(change => change.Path, StringComparer.OrdinalIgnoreCase);
        Assert(plan.CurrentFiles.Count == 3,
            "El escaneo del owner debe incluir los archivos del modpack y excluir los datos internos del launcher.");
        Assert(changes["mods/keep.jar"].Kind == ModpackSourceChangeKind.Unchanged,
            "El panel debe detectar archivos que no cambiaron.");
        Assert(changes["mods/update.jar"].Kind == ModpackSourceChangeKind.Modified,
            "El panel debe detectar archivos modificados.");
        Assert(changes["config/added.json"].Kind == ModpackSourceChangeKind.Added,
            "El panel debe detectar archivos nuevos.");
        Assert(changes["config/removed.json"].Kind == ModpackSourceChangeKind.Removed,
            "El panel debe detectar archivos retirados de la carpeta de origen.");
        Assert(!plan.CurrentFiles.Any(file => file.Path.StartsWith(".ec-launcher/", StringComparison.OrdinalIgnoreCase)),
            "Los archivos internos del launcher nunca deben publicarse desde la carpeta del modpack.");

        Console.WriteLine("Publicación del owner: carpeta completa escaneada; altas, cambios, retiradas e ignorado interno comprobados.");
        ModpackPublicationPlan individualPlan = await new ModpackPublicationPlanner().BuildPlanAsync(
            source, "siege", "4.2.0", previous,
            selectedPaths: ["mods/update.jar"],
            explicitlyRemovedPaths: ["config/removed.json"]);
        var individualChanges = individualPlan.Changes.ToDictionary(change => change.Path, StringComparer.OrdinalIgnoreCase);
        Assert(individualPlan.CurrentFiles.Count == 1 &&
               individualPlan.PublishedFiles.Count == 2 &&
               individualChanges["mods/update.jar"].Kind == ModpackSourceChangeKind.Modified &&
               individualChanges["mods/keep.jar"].Kind == ModpackSourceChangeKind.Unchanged &&
               individualChanges["config/removed.json"].Kind == ModpackSourceChangeKind.Removed,
            "La administración de un archivo individual debe conservar los demás y retirar solo los seleccionados.");
        Assert(!individualPlan.PublishedFiles.Any(file => file.Path == "config/added.json"),
            "El modo individual no debe publicar otros archivos locales que el owner no seleccionó.");
        Console.WriteLine("Publicación individual: solo cambia el archivo elegido y el resto del manifiesto se conserva.");
        var publisher = new ModpackPublicationService();
        var storage = new MemoryFileStorage();
        var manifestStore = new MemoryManifestStore();
        ModpackManifest publishedManifest = await publisher.PublishAsync(
            plan, previous, "Publicación de prueba", storage, manifestStore,
            new Dictionary<string, ModpackFileConflictPolicy>
            {
                ["mods/update.jar"] = ModpackFileConflictPolicy.ReplaceRequired
            });
        Assert(storage.Files.Count == 2 && publishedManifest.Files.Count == 3 &&
               manifestStore.Published?.Version == publishedManifest.Version,
            "La publicación debe subir solo los archivos nuevos/modificados y guardar el manifiesto al final.");
        Assert(publishedManifest.Files.Single(file => file.Path == "mods/keep.jar").DownloadUrl ==
               previous.Files.Single(file => file.Path == "mods/keep.jar").DownloadUrl,
            "Los archivos sin cambios deben reutilizar su URL y no volver a subirse.");
        Assert(publishedManifest.Files.Single(file => file.Path == "mods/update.jar").ConflictPolicy ==
               ModpackFileConflictPolicy.ReplaceRequired &&
               publishedManifest.Files.All(file => file.Path != "config/removed.json"),
            "La publicación debe respetar políticas y excluir archivos retirados.");
        string manifestJson = JsonSerializer.Serialize(publishedManifest, ModpackManifestJson.CreateOptions());
        Assert(manifestJson.Contains("\"schemaVersion\"") &&
               manifestJson.Contains("\"conflictPolicy\": \"replaceRequired\""),
            "El manifiesto compartido debe usar JSON camelCase y políticas de conflicto legibles.");
        ModpackManifest? manifestRoundTrip =
            JsonSerializer.Deserialize<ModpackManifest>(manifestJson, ModpackManifestJson.CreateOptions());
        Assert(manifestRoundTrip?.Files.Single(file => file.Path == "mods/update.jar").ConflictPolicy ==
               ModpackFileConflictPolicy.ReplaceRequired,
            "El manifiesto publicado debe poder leerse de vuelta con el mismo contrato JSON.");

        var individualStorage = new MemoryFileStorage();
        ModpackManifest individualManifest = await publisher.PublishAsync(
            individualPlan, previous, "Cambio individual", individualStorage, new MemoryManifestStore());
        Assert(individualStorage.Files.Count == 1 && individualManifest.Files.Count == 2 &&
               individualManifest.Files.All(file => file.Path != "config/removed.json"),
            "Una publicación individual debe subir solo el archivo seleccionado y conservar el resto.");

        var cleanupStorage = new MemoryFileStorage();
        bool publishFailureObserved = false;
        try
        {
            await publisher.PublishAsync(
                plan, previous, "Debe revertirse", cleanupStorage,
                new MemoryManifestStore { FailOnPublish = true });
        }
        catch (InvalidOperationException)
        {
            publishFailureObserved = true;
        }
        Assert(publishFailureObserved && cleanupStorage.Files.Count == 0,
            "Si falla guardar el manifiesto, los archivos recién subidos deben retirarse del almacenamiento.");
        Console.WriteLine("Publicación: subidas diferenciales, reutilización, políticas y limpieza ante fallo comprobados.");
    }

    private static async Task AssertTransactionalApplyAndRollbackAsync(string temporaryRoot)
    {
        string root = Path.Combine(temporaryRoot, "modpack-transaction");
        Directory.CreateDirectory(root);
        await WriteAsync(root, "mods/managed.jar", "managed-old");
        await WriteAsync(root, "config/removed.json", "removed-file");
        await WriteAsync(root, "config/personal.json", "player-custom");

        ModpackFileEntry oldManaged = Entry("mods/managed.jar", Hash("managed-old"), "managed-old");
        ModpackFileEntry newManaged = Entry("mods/managed.jar", Hash("managed-new"), "managed-new");
        ModpackFileEntry removed = Entry("config/removed.json", Hash("removed-file"), "removed-file");
        ModpackFileEntry previousPersonal = Entry("config/personal.json", Hash("baseline"), "baseline");
        ModpackFileEntry publishedPersonal = Entry("config/personal.json", Hash("owner-default"), "owner-default");
        ModpackFileEntry added = Entry("mods/added.jar", Hash("added-file"), "added-file");

        var previous = new ModpackManifest(
            1, "siege", "2.0.0", DateTimeOffset.UtcNow.AddDays(-1), null,
            [oldManaged, removed, previousPersonal]);
        var published = new ModpackManifest(
            1, "siege", "2.1.0", DateTimeOffset.UtcNow, "Prueba transaccional",
            [newManaged, publishedPersonal, added]);

        var responses = new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [newManaged.DownloadUrl] = Encoding.UTF8.GetBytes("managed-new"),
            [added.DownloadUrl] = Encoding.UTF8.GetBytes("added-file")
        };
        using var client = new HttpClient(new MemoryDownloadHandler(responses));
        var planner = new ModpackUpdatePlanner();
        ModpackUpdatePlan plan = await planner.BuildPlanAsync(root, previous, published);
        var sync = new ModpackSyncService(client);
        ModpackSyncResult result = await sync.ApplyPlanAsync(root, previous, published, plan);

        Assert(result.DownloadedFiles == 2 && result.RemovedFiles == 1,
            "La aplicación debe informar las descargas y eliminaciones realizadas.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "mods/managed.jar")) == "managed-new",
            "La descarga verificada debe reemplazar el archivo administrado.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "mods/added.jar")) == "added-file",
            "La descarga nueva debe aparecer en la instalación.");
        Assert(!File.Exists(Path.Combine(root, "config/removed.json")),
            "Un archivo retirado debe moverse a la copia de recuperación.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "config/personal.json")) == "player-custom",
            "La actualización debe conservar los cambios personales.");
        Assert(File.Exists(Path.Combine(root, ".ec-launcher", "installed-manifest.json")),
            "La publicación aplicada debe guardarse como manifiesto instalado.");
        ModpackManifest? loadedManifest = await sync.LoadInstalledManifestAsync(root, "siege");
        Assert(loadedManifest?.Version == published.Version,
            "El launcher debe poder recuperar el manifiesto de la versión instalada.");

        IReadOnlyList<ModpackRollbackPoint> availableRollbacks =
            await sync.ListRollbackPointsAsync(root, "siege");
        Assert(availableRollbacks.Count == 1 &&
               availableRollbacks[0].BackupId == result.BackupId &&
               availableRollbacks[0].PreviousVersion == "2.0.0" &&
               availableRollbacks[0].TargetVersion == "2.1.0" &&
               availableRollbacks[0].ChangeCount == 3,
            "El launcher debe enumerar únicamente la recuperación completa con sus versiones y cantidad de cambios.");
        Assert((await sync.ListRollbackPointsAsync(root, "ghouls")).Count == 0,
            "Una instalación no debe mostrar recuperaciones pertenecientes a otro servidor.");

        string incompleteId = Guid.NewGuid().ToString("N");
        string incompleteRoot = Path.Combine(root, ".ec-launcher", "rollback", incompleteId);
        Directory.CreateDirectory(incompleteRoot);
        await File.WriteAllTextAsync(
            Path.Combine(incompleteRoot, "transaction.json"),
            JsonSerializer.Serialize(new
            {
                BackupId = incompleteId,
                ServerId = "siege",
                TargetVersion = "9.9.9",
                Completed = false,
                RolledBack = false,
                Changes = Array.Empty<object>()
            }));
        Assert((await sync.ListRollbackPointsAsync(root, "siege")).Count == 1,
            "La lista debe ocultar transacciones incompletas y conservar solo respaldos aplicados correctamente.");

        bool wrongServerRollbackRejected = false;
        try
        {
            await sync.RollbackAsync(root, result.BackupId, "ghouls");
        }
        catch (InvalidDataException)
        {
            wrongServerRollbackRejected = true;
        }
        Assert(wrongServerRollbackRejected,
            "No se debe poder restaurar una copia de Siege desde el contexto de otro servidor.");

        await sync.RollbackAsync(root, result.BackupId, "siege");
        string retainedBackupRoot = Path.Combine(root, ".ec-launcher", "rollback", result.BackupId, "files");
        Assert(File.Exists(Path.Combine(retainedBackupRoot, "mods", "managed.jar")) &&
               File.Exists(Path.Combine(retainedBackupRoot, "config", "removed.json")),
            "La restauración debe conservar los archivos de respaldo originales para no consumirlos a mitad de una recuperación.");
        Assert((await sync.ListRollbackPointsAsync(root, "siege")).Count == 0,
            "Una recuperación ya utilizada no debe volver a aparecer en la lista.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "mods/managed.jar")) == "managed-old",
            "La recuperación debe restaurar el archivo administrado anterior.");
        Assert(!File.Exists(Path.Combine(root, "mods/added.jar")),
            "La recuperación debe retirar los archivos añadidos por la actualización.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "config/removed.json")) == "removed-file",
            "La recuperación debe devolver los archivos retirados.");
        Assert(await File.ReadAllTextAsync(Path.Combine(root, "config/personal.json")) == "player-custom",
            "La recuperación no debe alterar los archivos personales conservados.");
        Assert(!File.Exists(Path.Combine(root, ".ec-launcher", "installed-manifest.json")),
            "La recuperación debe restaurar la ausencia del manifiesto anterior.");
        Assert(await sync.LoadInstalledManifestAsync(root, "siege") is null,
            "Después del rollback no debe quedar una versión nueva registrada como instalada.");

        string badRoot = Path.Combine(temporaryRoot, "modpack-bad-download");
        Directory.CreateDirectory(badRoot);
        await WriteAsync(badRoot, "mods/managed.jar", "must-stay");
        ModpackFileEntry badOld = Entry("mods/managed.jar", Hash("must-stay"), "must-stay");
        ModpackFileEntry badNew = Entry("mods/managed.jar", Hash("expected"), "expected");
        var badPrevious = new ModpackManifest(1, "siege", "3.0.0", DateTimeOffset.UtcNow.AddDays(-1), null, [badOld]);
        var badPublished = new ModpackManifest(1, "siege", "3.1.0", DateTimeOffset.UtcNow, null, [badNew]);
        using var badClient = new HttpClient(new MemoryDownloadHandler(new Dictionary<string, byte[]>(StringComparer.Ordinal)
        {
            [badNew.DownloadUrl] = Encoding.UTF8.GetBytes("tampered")
        }));
        ModpackUpdatePlan badPlan = await planner.BuildPlanAsync(badRoot, badPrevious, badPublished);
        bool hashMismatchRejected = false;
        try
        {
            await new ModpackSyncService(badClient).ApplyPlanAsync(badRoot, badPrevious, badPublished, badPlan);
        }
        catch (InvalidDataException)
        {
            hashMismatchRejected = true;
        }
        Assert(hashMismatchRejected, "Una descarga con hash incorrecto debe rechazarse.");
        Assert(await File.ReadAllTextAsync(Path.Combine(badRoot, "mods/managed.jar")) == "must-stay",
            "Una descarga inválida no debe modificar los archivos locales.");

        Console.WriteLine("Sincronización transaccional: descarga HTTPS verificada, cambios aplicados y rollback comprobados.");
        Console.WriteLine("Integridad: una descarga con SHA-256 incorrecto se rechaza sin tocar la instalación.");
    }

    private sealed class MemoryDownloadHandler(Dictionary<string, byte[]> responses) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.RequestUri is not null &&
                responses.TryGetValue(request.RequestUri.AbsoluteUri, out byte[]? content))
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new ByteArrayContent(content)
                });
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }
    }

    private sealed class MemoryFileStorage : IModpackFileStorage
    {
        public Dictionary<string, byte[]> Files { get; } = new(StringComparer.Ordinal);

        public async Task<ModpackStoredObject> UploadAsync(
            string serverId,
            string version,
            string relativePath,
            Stream content,
            long size,
            string sha256,
            CancellationToken cancellationToken)
        {
            using var memory = new MemoryStream();
            await content.CopyToAsync(memory, cancellationToken);
            string actualHash = Convert.ToHexString(SHA256.HashData(memory.ToArray()));
            if (memory.Length != size || !string.Equals(actualHash, sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("El almacenamiento simulado recibió contenido distinto del esperado.");

            string key = $"{serverId}/{version}/{relativePath}";
            Files[key] = memory.ToArray();
            return new ModpackStoredObject(key, $"https://storage.example/{Uri.EscapeDataString(key)}");
        }

        public Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
        {
            Files.Remove(storageKey);
            return Task.CompletedTask;
        }
    }

    private sealed class MemoryManifestStore : IModpackManifestStore
    {
        public ModpackManifest? Published { get; private set; }
        public bool FailOnPublish { get; init; }

        public Task PublishAsync(ModpackManifest manifest, CancellationToken cancellationToken)
        {
            if (FailOnPublish)
                throw new InvalidOperationException("Fallo simulado al publicar el manifiesto.");
            Published = manifest;
            return Task.CompletedTask;
        }
    }

    private static ModpackFileEntry Entry(
        string path,
        string hash,
        string contents,
        ModpackFileConflictPolicy policy = ModpackFileConflictPolicy.PreserveLocalChanges) =>
        new(path, Encoding.UTF8.GetByteCount(contents), hash,
            $"https://files.example/modpacks/{Uri.EscapeDataString(path)}", policy);

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static async Task WriteAsync(string root, string relativePath, string contents)
    {
        string path = Path.Combine(root, relativePath.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, contents);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
