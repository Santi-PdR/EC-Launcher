using System.Windows;
using System.Windows.Controls;
using ECLauncher;
using ECLauncher.Models;
using ECLauncher.Services;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        var application = new App();
        application.InitializeComponent();

        var window = new InstallationsWindow(
            Array.Empty<MinecraftInstallation>(),
            selectedInstallation: null,
            new InstallationDiscoveryService(),
            selectedServer: null);

        try
        {
            ComboBox loader = Require<ComboBox>(window, "LoaderComboBox");
            ComboBox versions = Require<ComboBox>(window, "VersionComboBox");
            ComboBox java = Require<ComboBox>(window, "JavaRuntimeComboBox");
            Button install = Require<Button>(window, "InstallVersionButton");
            Button cancel = Require<Button>(window, "CancelInstallButton");
            TextBlock readiness = Require<TextBlock>(window, "ReadinessText");
            TextBlock javaStatus = Require<TextBlock>(window, "JavaStatusText");

            string[] loaderIds = loader.Items
                .OfType<ComboBoxItem>()
                .Select(item => item.Tag as string)
                .Where(tag => tag is not null)
                .Cast<string>()
                .ToArray();

            string[] expectedLoaders = ["vanilla", "forge", "fabric", "neoforge"];
            if (!loaderIds.SequenceEqual(expectedLoaders))
                throw new InvalidOperationException(
                    $"Los loaders de la ventana no coinciden. Encontrados: {string.Join(", ", loaderIds)}");

            if (loader.SelectedItem is not ComboBoxItem { Tag: "vanilla" })
                throw new InvalidOperationException("Vanilla no aparece como selección inicial.");

            if (versions.IsEnabled || install.IsEnabled)
                throw new InvalidOperationException("La instalación debe permanecer deshabilitada hasta tener carpeta y versión.");

            if (cancel.Visibility != Visibility.Collapsed)
                throw new InvalidOperationException("El botón Cancelar debe estar oculto cuando no hay instalación activa.");

            if (java.IsEnabled is false)
                throw new InvalidOperationException("El selector de Java debe estar disponible al abrir la ventana.");

            if (readiness.Text is null || javaStatus.Text is null)
                throw new InvalidOperationException("Faltan los textos de estado de instalación o Java.");

            Console.WriteLine("WPF UI SMOKE OK");
            Console.WriteLine("Ventana de instalaciones creada con recursos de App.xaml.");
            Console.WriteLine($"Loaders presentes: {string.Join(", ", loaderIds)}");
            Console.WriteLine("Selección inicial Vanilla y controles de instalación en estado seguro.");
            Console.WriteLine("Selector Java y textos de estado disponibles.");
            Console.WriteLine("No se mostró una ventana ni se realizaron consultas de red.");
            return 0;
        }
        finally
        {
            window.Close();
            application.Shutdown();
        }
    }

    private static T Require<T>(FrameworkElement root, string name) where T : class
    {
        if (root.FindName(name) is T element)
            return element;

        throw new InvalidOperationException($"No se encontró el control WPF requerido: {name}");
    }
}
