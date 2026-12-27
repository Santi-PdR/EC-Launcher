using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace ECLauncher;

public partial class AppearanceWindow : Window
{
    private readonly string? _serverId;
    private string? _backgroundPath;

    public string SelectedThemeMode =>
        (ThemeModeComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "dark";

    public string SelectedAccentColor =>
        (AccentColorComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "#55B8FF";

    public string? SelectedBackgroundPath => _backgroundPath;
    public bool ResetBackground { get; private set; }

    public AppearanceWindow(
        string themeMode,
        string accentColor,
        string? serverId,
        string? serverName,
        string? backgroundPath)
    {
        InitializeComponent();
        _serverId = serverId;
        _backgroundPath = backgroundPath;

        ThemeModeComboBox.SelectedItem = ThemeModeComboBox.Items
            .OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, themeMode, StringComparison.Ordinal))
            ?? ThemeModeComboBox.Items[0];

        AccentColorComboBox.SelectedItem = AccentColorComboBox.Items
            .OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, accentColor, StringComparison.OrdinalIgnoreCase))
            ?? AccentColorComboBox.Items[0];

        ServerNameText.Text = serverName ?? "Ningún servidor seleccionado";
        ChooseBackgroundButton.IsEnabled = serverId is not null;
        ResetBackgroundButton.IsEnabled = serverId is not null;
        UpdateBackgroundPreview();
    }

    private void ChooseBackgroundButton_Click(object sender, RoutedEventArgs e)
    {
        if (_serverId is null)
            return;

        var dialog = new OpenFileDialog
        {
            Title = "Elige el fondo de este servidor",
            Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|Todos los archivos|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        _backgroundPath = Path.GetFullPath(dialog.FileName);
        ResetBackground = false;
        UpdateBackgroundPreview();
    }

    private void ResetBackgroundButton_Click(object sender, RoutedEventArgs e)
    {
        _backgroundPath = null;
        ResetBackground = true;
        UpdateBackgroundPreview();
    }

    private void UpdateBackgroundPreview()
    {
        BitmapImage? preview = null;
        if (!string.IsNullOrWhiteSpace(_backgroundPath))
        {
            if (File.Exists(_backgroundPath))
            {
                try
                {
                    preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad;
                    preview.DecodePixelWidth = 720;
                    preview.UriSource = new Uri(Path.GetFullPath(_backgroundPath), UriKind.Absolute);
                    preview.EndInit();
                    preview.Freeze();
                }
                catch (Exception exception) when (
                    exception is IOException or UnauthorizedAccessException or NotSupportedException or
                        FormatException or InvalidOperationException or ArgumentException or System.Security.SecurityException)
                {
                    // A damaged image is treated like a removed one. Saving the dialog clears the stale path.
                    preview = null;
                    _backgroundPath = null;
                    ResetBackground = true;
                }
            }
            else
            {
                // Do not keep a path that no longer points to a file.
                _backgroundPath = null;
                ResetBackground = true;
            }
        }

        BackgroundPreviewImage.Source = preview;
        BackgroundPreviewPlaceholder.Visibility = preview is null ? Visibility.Visible : Visibility.Collapsed;
        BackgroundPathText.Text = preview is null
            ? _serverId == "siege" ? "Fondo táctico incluido de Siege" : "Fondo predeterminado"
            : Path.GetFileName(_backgroundPath);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}