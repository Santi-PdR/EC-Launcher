using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using ECLauncher.Models;
using ECLauncher.Services;

namespace ECLauncher;

public partial class InstallationsWindow : Window
{
    private readonly InstallationDiscoveryService _discoveryService;
    public ObservableCollection<MinecraftInstallation> Installations { get; } = [];

    public MinecraftInstallation? SelectedInstallation { get; private set; }

    public InstallationsWindow(
        IEnumerable<MinecraftInstallation> installations,
        MinecraftInstallation? selectedInstallation,
        InstallationDiscoveryService discoveryService)
    {
        InitializeComponent();
        _discoveryService = discoveryService;

        foreach (MinecraftInstallation installation in installations)
            Installations.Add(installation);

        InstallationsList.ItemsSource = Installations;

        if (selectedInstallation is not null)
            InstallationsList.SelectedValue = selectedInstallation.GameDirectory;
        else if (Installations.Count > 0)
            InstallationsList.SelectedIndex = 0;
    }

    private void CreateNewButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            MinecraftInstallation installation = _discoveryService.CreateNewInstallation(NewInstallationName.Text);
            MinecraftInstallation? existing = Installations.FirstOrDefault(item =>
                string.Equals(item.GameDirectory, installation.GameDirectory, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
                Installations.Add(installation);

            InstallationsList.SelectedItem = existing ?? installation;
            FeedbackText.Text = "Carpeta independiente creada. Minecraft todavía no está instalado en ella.";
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
                Installations.Add(installation);

            InstallationsList.SelectedItem = existing ?? installation;
            FeedbackText.Text = "Instalación añadida sin modificar sus archivos.";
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

    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
