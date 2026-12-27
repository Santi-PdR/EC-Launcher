using System.Globalization;
using System.Windows;
using ECLauncher.Models;

namespace ECLauncher;

public partial class ExecutionSettingsWindow : Window
{
    public MinecraftExecutionSettings SelectedSettings { get; private set; }

    public ExecutionSettingsWindow(MinecraftExecutionSettings? settings = null)
    {
        InitializeComponent();
        SelectedSettings = settings ?? new MinecraftExecutionSettings();
        SelectedSettings.Validate();

        RamSlider.ValueChanged += RamSlider_ValueChanged;
        RamSlider.Value = SelectedSettings.MaximumRamMb;
        MinimizeCheckBox.IsChecked = SelectedSettings.MinimizeOnGameStart;
        UpdateRamLabel();
    }

    private void RamSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) =>
        UpdateRamLabel();

    private void UpdateRamLabel()
    {
        int megabytes = (int)Math.Round(RamSlider.Value);
        string gigabytes = (megabytes / 1024d).ToString("0.0", CultureInfo.CurrentCulture);
        RamValueText.Text = $"{gigabytes} GB · {megabytes} MB";
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var selected = new MinecraftExecutionSettings(
            (int)Math.Round(RamSlider.Value),
            MinimizeCheckBox.IsChecked == true);
        try
        {
            selected.Validate();
            SelectedSettings = selected;
            DialogResult = true;
        }
        catch (ArgumentOutOfRangeException exception)
        {
            MessageBox.Show(exception.Message, "Memoria no válida",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
