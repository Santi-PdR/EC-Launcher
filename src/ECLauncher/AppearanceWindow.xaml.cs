using System.Windows;
using System.Windows.Controls;

namespace ECLauncher;

public partial class AppearanceWindow : Window
{
    public string SelectedAccentColor =>
        (AccentColorComboBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "#258BFF";

    public bool ReduceMotion => ReduceMotionCheckBox.IsChecked == true;

    public AppearanceWindow(string accentColor, bool reduceMotion = false)
    {
        InitializeComponent();
        AccentColorComboBox.SelectedItem = AccentColorComboBox.Items.OfType<ComboBoxItem>()
            .FirstOrDefault(item => string.Equals(item.Tag as string, accentColor, StringComparison.OrdinalIgnoreCase))
            ?? AccentColorComboBox.Items[0];
        ReduceMotionCheckBox.IsChecked = reduceMotion;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e) => DialogResult = true;
    private void CancelButton_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
