using System.Windows;

namespace AuditoriumHub.Wpf;

public partial class BuildingDialog : Window
{
    public string BuildingName => NameBox.Text.Trim();
    public string BuildingAddress => AddressBox.Text.Trim();

    public BuildingDialog(string name = "", string address = "")
    {
        InitializeComponent();
        NameBox.Text = name;
        AddressBox.Text = address;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(BuildingName) || string.IsNullOrWhiteSpace(BuildingAddress))
        {
            MessageBox.Show("Podaj nazwę i adres budynku.", "Walidacja", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
