using System.Windows;
using AuditoriumHub.DataModel.Entities;

namespace AuditoriumHub.Wpf;

public partial class RoomDialog : Window
{
    public string RoomNumber => NumberBox.Text.Trim();
    public int RoomCapacity => int.TryParse(CapacityBox.Text, out var value) ? value : 0;
    public bool RoomActive => ActiveCheck.IsChecked == true;

    public int RoomBuildingId
    {
        get => BuildingCombo.SelectedValue is int id ? id : 0;
        set => BuildingCombo.SelectedValue = value;
    }

    public RoomDialog(IEnumerable<Budynek> buildings, string number = "", int capacity = 0, int buildingId = 0, bool active = true)
    {
        InitializeComponent();
        BuildingCombo.ItemsSource = buildings;
        NumberBox.Text = number;
        CapacityBox.Text = capacity == 0 ? string.Empty : capacity.ToString();
        ActiveCheck.IsChecked = active;
        RoomBuildingId = buildingId;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(RoomNumber) || RoomCapacity <= 0 || RoomBuildingId <= 0)
        {
            MessageBox.Show("Podaj numer, dodatnią pojemność i budynek.", "Walidacja", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
        Close();
    }
}
