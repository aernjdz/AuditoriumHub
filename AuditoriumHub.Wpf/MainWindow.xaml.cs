using System;
using System.Windows;
using AuditoriumHub.Wpf.ViewModels;

namespace AuditoriumHub.Wpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void ShowView(string title, string subtitle, UIElement view)
    {
        DashboardView.Visibility = Visibility.Collapsed;
        BuildingsView.Visibility = Visibility.Collapsed;
        RoomsView.Visibility = Visibility.Collapsed;
        ReservationsView.Visibility = Visibility.Collapsed;
        UsersView.Visibility = Visibility.Collapsed;
        view.Visibility = Visibility.Visible;
        PageTitle.Text = title;
        PageSubtitle.Text = subtitle;
    }

    private void Dashboard_Click(object sender, RoutedEventArgs e) => ShowView("Pulpit", "Przegląd systemu AuditoriumHub", DashboardView);
    private void Buildings_Click(object sender, RoutedEventArgs e) => ShowView("Budynki", "Zarządzanie budynkami", BuildingsView);
    private void Rooms_Click(object sender, RoutedEventArgs e) => ShowView("Sale", "Zarządzanie salami", RoomsView);
    private void Reservations_Click(object sender, RoutedEventArgs e) => ShowView("Rezerwacje", "Terminy i cele rezerwacji", ReservationsView);
    private void Users_Click(object sender, RoutedEventArgs e) => ShowView("Użytkownicy", "Lista użytkowników systemu", UsersView);
    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshSafely();

    private void RefreshSafely()
    {
        try { _viewModel.Refresh(); }
        catch (Exception exception) { ShowError(exception); }
    }

    private void AddBuilding_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new BuildingDialog { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try { _viewModel.AddBuilding(dialog.BuildingName, dialog.BuildingAddress); RefreshSafely(); }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private void EditBuilding_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SelectedBuilding;
        if (selected is null)
        {
            MessageBox.Show("Wybierz budynek do edycji.", "Edycja", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new BuildingDialog(selected.Nazwa, selected.Adres) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                selected.Nazwa = dialog.BuildingName;
                selected.Adres = dialog.BuildingAddress;
                _viewModel.UpdateBuilding(selected);
                RefreshSafely();
            }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private void DeleteBuilding_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SelectedBuilding;
        if (selected is null) return;
        if (MessageBox.Show($"Usunąć budynek \"{selected.Nazwa}\"?", "Usuwanie", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            try { _viewModel.DeleteBuilding(selected.Id); RefreshSafely(); }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private void AddRoom_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.Buildings.Count == 0)
        {
            MessageBox.Show("Najpierw dodaj budynek.", "Dodawanie sali", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new RoomDialog(_viewModel.Buildings) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try { _viewModel.AddRoom(dialog.RoomNumber, dialog.RoomCapacity, dialog.RoomBuildingId, dialog.RoomActive); RefreshSafely(); }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private void EditRoom_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SelectedRoom;
        if (selected is null)
        {
            MessageBox.Show("Wybierz salę do edycji.", "Edycja", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new RoomDialog(_viewModel.Buildings, selected.Numer, selected.Pojemnosc,
            selected.BudynekId, selected.CzyAktywna) { Owner = this };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                _viewModel.UpdateRoom(new MainViewModel.RoomView
                {
                    Id = selected.Id,
                    Numer = dialog.RoomNumber,
                    Pojemnosc = dialog.RoomCapacity,
                    BudynekId = dialog.RoomBuildingId,
                    CzyAktywna = dialog.RoomActive
                });
                RefreshSafely();
            }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private void DeleteRoom_Click(object sender, RoutedEventArgs e)
    {
        var selected = _viewModel.SelectedRoom;
        if (selected is null) return;
        if (MessageBox.Show($"Usunąć salę \"{selected.Numer}\"?", "Usuwanie", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            try { _viewModel.DeleteRoom(selected.Id); RefreshSafely(); }
            catch (Exception exception) { ShowError(exception); }
        }
    }

    private static void ShowError(Exception exception)
    {
        MessageBox.Show(exception.Message, "Nie udało się wykonać operacji", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
