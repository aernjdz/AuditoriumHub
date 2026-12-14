using System.Collections.ObjectModel;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.ServiceAbstractions.Services;
using AuditoriumHub.Wpf.MVVM;

namespace AuditoriumHub.Wpf.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IBudynekService _buildingService;
    private readonly ISalaService _roomService;
    private readonly IUzytkownikService _userService;
    private readonly IRezerwacjaService _reservationService;
    private Budynek? _selectedBuilding;
    private RoomView? _selectedRoom;

    public MainViewModel(
        Uzytkownik currentUser,
        IBudynekService buildingService,
        ISalaService roomService,
        IUzytkownikService userService,
        IRezerwacjaService reservationService)
    {
        CurrentUser = currentUser;
        _buildingService = buildingService;
        _roomService = roomService;
        _userService = userService;
        _reservationService = reservationService;
        Refresh();
    }

    public Uzytkownik CurrentUser { get; }
    public ObservableCollection<Budynek> Buildings { get; } = new();
    public ObservableCollection<RoomView> Rooms { get; } = new();
    public ObservableCollection<Uzytkownik> Users { get; } = new();
    public ObservableCollection<ReservationView> Reservations { get; } = new();
    public ObservableCollection<ReservationView> UpcomingReservations { get; } = new();

    private int _buildingCount;
    public int BuildingCount { get => _buildingCount; private set => SetProperty(ref _buildingCount, value); }
    private int _roomCount;
    public int RoomCount { get => _roomCount; private set => SetProperty(ref _roomCount, value); }
    private int _reservationCount;
    public int ReservationCount { get => _reservationCount; private set => SetProperty(ref _reservationCount, value); }
    private int _userCount;
    public int UserCount { get => _userCount; private set => SetProperty(ref _userCount, value); }

    public Budynek? SelectedBuilding
    {
        get => _selectedBuilding;
        set => SetProperty(ref _selectedBuilding, value);
    }

    public RoomView? SelectedRoom
    {
        get => _selectedRoom;
        set => SetProperty(ref _selectedRoom, value);
    }

    public void Refresh()
    {
        var buildings = _buildingService.PobierzWszystkieBudynki();
        var rooms = _roomService.PobierzWszystkieSale();
        var reservations = _reservationService.PobierzWszystkieRezerwacje();
        var users = _userService.PobierzWszystkichUzytkownikow();

        Buildings.Clear();
        foreach (var item in buildings) Buildings.Add(item);
        Rooms.Clear();
        foreach (var item in rooms)
        {
            Rooms.Add(new RoomView
            {
                Id = item.Id,
                Numer = item.Numer,
                Pojemnosc = item.Pojemnosc,
                BudynekId = item.BudynekId,
                BuildingName = buildings.FirstOrDefault(b => b.Id == item.BudynekId)?.Nazwa ?? "—",
                CzyAktywna = item.CzyAktywna
            });
        }
        Users.Clear();
        foreach (var item in users) Users.Add(item);

        Reservations.Clear();
        foreach (var reservation in reservations)
        {
            var room = rooms.FirstOrDefault(r => r.Id == reservation.SalaId);
            Reservations.Add(new ReservationView
            {
                Id = reservation.Id,
                Date = reservation.DataOd.ToString("dd.MM.yyyy"),
                Room = room?.Numer ?? reservation.SalaId.ToString(),
                DateFrom = reservation.DataOd.ToString("dd.MM.yyyy HH:mm"),
                DateTo = reservation.DataDo.ToString("dd.MM.yyyy HH:mm"),
                Purpose = reservation.Cel,
                Status = reservation.Status.ToString()
            });
        }

        UpcomingReservations.Clear();
        foreach (var item in Reservations
                     .Where(v => reservations.First(r => r.Id == v.Id).DataDo >= DateTime.Now)
                     .OrderBy(v => reservations.First(r => r.Id == v.Id).DataOd)
                     .Take(10))
        {
            UpcomingReservations.Add(item);
        }

        BuildingCount = buildings.Count;
        RoomCount = rooms.Count;
        ReservationCount = reservations.Count;
        UserCount = users.Count;
    }

    public void AddBuilding(string name, string address) =>
        _buildingService.DodajBudynek(new Budynek { Nazwa = name, Adres = address });

    public void UpdateBuilding(Budynek building) =>
        _buildingService.EdytujBudynek(building);

    public void DeleteBuilding(int id) =>
        _buildingService.UsunBudynek(id);

    public void AddRoom(string number, int capacity, int buildingId, bool active) =>
        _roomService.DodajSale(new Sala
        {
            Numer = number,
            Pojemnosc = capacity,
            BudynekId = buildingId,
            CzyAktywna = active
        });

    public void UpdateRoom(RoomView room) =>
        _roomService.EdytujSale(new Sala
        {
            Id = room.Id,
            Numer = room.Numer,
            Pojemnosc = room.Pojemnosc,
            BudynekId = room.BudynekId,
            CzyAktywna = room.CzyAktywna
        });

    public void DeleteRoom(int id) =>
        _roomService.UsunSale(id);

    public sealed class RoomView
    {
        public int Id { get; init; }
        public string Numer { get; init; } = string.Empty;
        public int Pojemnosc { get; init; }
        public int BudynekId { get; init; }
        public string BuildingName { get; init; } = string.Empty;
        public bool CzyAktywna { get; init; }
    }

    public sealed class ReservationView
    {
        public int Id { get; init; }
        public string Date { get; init; } = string.Empty;
        public string Room { get; init; } = string.Empty;
        public string DateFrom { get; init; } = string.Empty;
        public string DateTo { get; init; } = string.Empty;
        public string Purpose { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }
}
