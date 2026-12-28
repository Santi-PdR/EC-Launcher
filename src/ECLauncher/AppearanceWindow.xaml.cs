using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ECLauncher.Services;
using Microsoft.Win32;

namespace ECLauncher;

public partial class AppearanceWindow : Window
{
    private const string DvnPackPrefix = "pack://application:,,,/ECLauncher;component/Resources/ServerBackgrounds/Dvn/";
    private const string DefaultDvnBackground = DvnPackPrefix + "night_operation.png";
    private readonly string? _serverId;
    private string? _backgroundPath;
    private bool _suppressBackgroundSelection;

    public string SelectedThemeMode =>
        (ThemeModeComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "dark";

    public string SelectedAccentColor =>
        (AccentColorComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "#55B8FF";

    public string SelectedSeasonThemeMode =>
        (SeasonThemeComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "auto";

    public string? SelectedBackgroundPath => _backgroundPath;
    public bool ResetBackground { get; private set; }
    public bool ReduceMotion => ReduceMotionCheckBox.IsChecked == true;

    public AppearanceWindow(string themeMode, string accentColor, string? serverId, string? serverName, string? backgroundPath, string seasonThemeMode = "auto", bool reduceMotion = false)
    {
        InitializeComponent();
        _serverId = serverId;
        _backgroundPath = backgroundPath;

        ThemeModeComboBox.SelectedItem = ThemeModeComboBox.Items.OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, themeMode, StringComparison.Ordinal))
            ?? ThemeModeComboBox.Items[0];
        AccentColorComboBox.SelectedItem = AccentColorComboBox.Items.OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, accentColor, StringComparison.OrdinalIgnoreCase))
            ?? AccentColorComboBox.Items[0];
        SeasonThemeComboBox.SelectedItem = SeasonThemeComboBox.Items.OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, seasonThemeMode, StringComparison.OrdinalIgnoreCase))
            ?? SeasonThemeComboBox.Items[0];

        ServerNameText.Text = serverName ?? "Ningún servidor seleccionado";
        DvnBackgroundPanel.Visibility = serverId == "siege" ? Visibility.Visible : Visibility.Collapsed;
        ChooseBackgroundButton.IsEnabled = serverId is not null;
        ResetBackgroundButton.IsEnabled = serverId is not null;

        _suppressBackgroundSelection = true;
        if (serverId == "siege")
        {
            string savedPreset = backgroundPath?.StartsWith(DvnPackPrefix, StringComparison.OrdinalIgnoreCase) == true
                ? backgroundPath
                : DefaultDvnBackground;
            DvnBackgroundComboBox.SelectedItem = DvnBackgroundComboBox.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(item => string.Equals(item.Tag as string, savedPreset, StringComparison.OrdinalIgnoreCase));
        }
        _suppressBackgroundSelection = false;
        ReduceMotionCheckBox.IsChecked = reduceMotion;
        UpdateBackgroundPreview();
        UpdateDvnPresetSelection();
        UpdateSeasonPreview();
    }


    private void AccentColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateSeasonPreview();
        UpdateDvnPresetSelection();
    }

    private void SeasonThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        UpdateSeasonPreview();

    private void UpdateSeasonPreview()
    {
        if (SeasonPreviewColor is null || SeasonPreviewText is null || SeasonThemeComboBox.SelectedItem is null)
            return;

        DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        string mode = SelectedSeasonThemeMode;
        string color = SeasonalBrandingService.GetBrandColor(today, SelectedAccentColor, mode);
        SeasonPreviewColor.Background = new SolidColorBrush(
            (Color)ColorConverter.ConvertFromString(color));
        SeasonPreviewText.Text = $"{SeasonalBrandingService.GetBrandLabel(today, mode)} · {SeasonalBrandingService.GetWelcomeSubtitle(today, mode)}";
    }

    private void DvnBackgroundPresetButton_Click(object sender, RoutedEventArgs e)
    {
        if (_serverId != "siege" || sender is not Button { Tag: string indexText } ||
            !int.TryParse(indexText, out int index) ||
            index < 0 || index >= DvnBackgroundComboBox.Items.Count)
            return;

        DvnBackgroundComboBox.SelectedIndex = index;
    }

    private void DvnBackgroundComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressBackgroundSelection || _serverId != "siege")
            return;
        if (DvnBackgroundComboBox.SelectedItem is ComboBoxItem { Tag: string resourceUri })
        {
            _backgroundPath = resourceUri;
            ResetBackground = false;
            UpdateBackgroundPreview();
            UpdateDvnPresetSelection();
        }
    }

    private void UpdateDvnPresetSelection()
    {
        Button[] presets = [DvnPreset0, DvnPreset1, DvnPreset2, DvnPreset3];
        for (int index = 0; index < presets.Length; index++)
        {
            bool selected = DvnBackgroundComboBox.SelectedIndex == index && _backgroundPath?.StartsWith(DvnPackPrefix, StringComparison.OrdinalIgnoreCase) == true;
            presets[index].BorderBrush = selected
                ? new SolidColorBrush((Color)ColorConverter.ConvertFromString(SelectedAccentColor))
                : Brushes.Transparent;
            presets[index].Opacity = selected ? 1 : 0.82;
        }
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

        _suppressBackgroundSelection = true;
        DvnBackgroundComboBox.SelectedItem = null;
        _suppressBackgroundSelection = false;
        _backgroundPath = Path.GetFullPath(dialog.FileName);
        ResetBackground = false;
        UpdateBackgroundPreview();
        UpdateDvnPresetSelection();
    }

    private void ResetBackgroundButton_Click(object sender, RoutedEventArgs e)
    {
        _backgroundPath = null;
        ResetBackground = true;
        _suppressBackgroundSelection = true;
        if (_serverId == "siege")
            DvnBackgroundComboBox.SelectedItem = DvnBackgroundComboBox.Items.OfType<ComboBoxItem>()
                .FirstOrDefault(item => string.Equals(item.Tag as string, DefaultDvnBackground, StringComparison.Ordinal));
        _suppressBackgroundSelection = false;
        UpdateBackgroundPreview();
        UpdateDvnPresetSelection();
    }

    private void UpdateBackgroundPreview()
    {
        BitmapImage? preview = null;
        string? previewPath = _backgroundPath;
        if (string.IsNullOrWhiteSpace(previewPath) && _serverId == "siege")
            previewPath = DefaultDvnBackground;

        if (!string.IsNullOrWhiteSpace(previewPath))
        {
            try
            {
                Uri? imageUri = null;
                if (previewPath.StartsWith("pack://application:,,,/", StringComparison.OrdinalIgnoreCase))
                    imageUri = new Uri(previewPath, UriKind.Absolute);
                else if (File.Exists(previewPath))
                    imageUri = new Uri(Path.GetFullPath(previewPath), UriKind.Absolute);
                else
                {
                    _backgroundPath = null;
                    ResetBackground = true;
                }

                if (imageUri is not null)
                {
                    preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad;
                    preview.DecodePixelWidth = 720;
                    preview.UriSource = imageUri;
                    preview.EndInit();
                    preview.Freeze();
                }
            }
            catch (Exception exception) when (
                exception is IOException or UnauthorizedAccessException or NotSupportedException or
                    FormatException or InvalidOperationException or ArgumentException or System.Security.SecurityException)
            {
                preview = null;
                _backgroundPath = null;
                ResetBackground = true;
            }
        }

        BackgroundPreviewImage.Source = preview;
        BackgroundPreviewPlaceholder.Visibility = preview is null ? Visibility.Visible : Visibility.Collapsed;
        if (preview is null)
            BackgroundPathText.Text = _serverId == "siege" ? "Fondos DvN incluidos" : "Fondo predeterminado";
        else if (previewPath?.StartsWith(DvnPackPrefix, StringComparison.OrdinalIgnoreCase) == true)
            BackgroundPathText.Text = DvnBackgroundComboBox.SelectedItem is ComboBoxItem item
                ? $"DvN · {item.Content}"
                : "Fondo DvN incluido";
        else
            BackgroundPathText.Text = Path.GetFileName(previewPath);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
