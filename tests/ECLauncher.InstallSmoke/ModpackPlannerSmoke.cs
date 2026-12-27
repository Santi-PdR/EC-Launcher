using System.Security.Cryptography;
using System.Text;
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

            string oldManagedHash = Hash("old-managed");
            string newManagedHash = Hash("new-managed");
            string oldRequiredHash = Hash("old-required");
            string newRequiredHash = Hash("new-required");
            string removedHash = Hash("owner-file");
            string baselineEditedHash = Hash("original-file");

            var previous = new ModpackManifest(
                1, "siege", "1.0.0", DateTimeOffset.UtcNow.AddDays(-1), "Versión anterior",
                [
                    Entry("mods/changed.jar", oldManagedHash, "old-managed"),
                    Entry("config/required.json", oldRequiredHash, "old-required"),
                    Entry("config/removed.json", removedHash, "owner-file"),
                    Entry("config/edited.json", baselineEditedHash, "original-file")
                ]);
            var published = new ModpackManifest(
                1, "siege", "1.1.0", DateTimeOffset.UtcNow, "Actualización de prueba",
                [
                    Entry("mods/changed.jar", newManagedHash, "new-managed"),
                    Entry("config/required.json", newRequiredHash, "new-required", ModpackFileConflictPolicy.ReplaceRequired),
                    Entry("mods/new.jar", Hash("new-file"), "new-file"),
                    Entry("config/user.json", Hash("owner-default"), "owner-default")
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
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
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
