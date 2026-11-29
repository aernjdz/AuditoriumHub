using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.UnitOfWork;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.Services.Memory.Services;

namespace AuditoriumHub.Tests.Helpers;

public class TestDatabaseFactory
{
    public MemoryDbContext Context { get; }
    public UnitOfWorkMemory UnitOfWork { get; }

    public BudynekService BudynekService { get; }
    public SalaService SalaService { get; }
    public RezerwacjaService RezerwacjaService { get; }
    public UzytkownikService UzytkownikService { get; }
    public WyposazenieService WyposazenieService { get; }
    public HarmonogramService HarmonogramService { get; }

    public TestDatabaseFactory()
    {
        Context = new MemoryDbContext();
        UnitOfWork = new UnitOfWorkMemory(Context);

        BudynekService = new BudynekService(UnitOfWork);
        SalaService = new SalaService(UnitOfWork);
        RezerwacjaService = new RezerwacjaService(UnitOfWork);
        UzytkownikService = new UzytkownikService(UnitOfWork);
        WyposazenieService = new WyposazenieService(UnitOfWork);
        HarmonogramService = new HarmonogramService(UnitOfWork);
    }

    public Budynek AddBudynek(int id = 1, string nazwa = "Budynek A")
    {
        var budynek = new Budynek
        {
            Id = id,
            Nazwa = nazwa,
            Adres = $"ul. Testowa {id}"
        };

        BudynekService.DodajBudynek(budynek);
        return budynek;
    }

    public Sala AddSala(int id = 1, int budynekId = 1, int pojemnosc = 100,
        string numer = "101")
    {
        var budynek = UnitOfWork.Budynki.GetById(budynekId) ?? AddBudynek(budynekId);
        var sala = new Sala
        {
            Id = id,
            Numer = numer,
            Pojemnosc = pojemnosc,
            BudynekId = budynek.Id,
            Budynek = budynek
        };

        SalaService.DodajSale(sala);
        return sala;
    }

    public Prowadzacy AddUzytkownik(int id = 1, string email = "test@example.com")
    {
        var uzytkownik = new Prowadzacy
        {
            Id = id,
            Imie = "Jan",
            Nazwisko = "Testowy",
            Email = email
        };

        UzytkownikService.DodajUzytkownika(uzytkownik);
        return uzytkownik;
    }

    public Wyposazenie AddWyposazenie(int id = 1, string nazwa = "Projektor")
    {
        var wyposazenie = new Wyposazenie
        {
            Id = id,
            Nazwa = nazwa,
            Opis = "Wyposażenie testowe"
        };

        WyposazenieService.DodajWyposazenie(wyposazenie);
        return wyposazenie;
    }

    public Rezerwacja AddRezerwacja(int id = 1, int salaId = 1, int uzytkownikId = 1,
        DateTime? dataOd = null, int czasTrwaniaGodziny = 2)
    {
        var rezerwacja = new Rezerwacja
        {
            Id = id,
            SalaId = salaId,
            UzytkownikId = uzytkownikId,
            DataOd = dataOd ?? DateTime.Today.AddHours(10),
            DataDo = (dataOd ?? DateTime.Today.AddHours(10)).AddHours(czasTrwaniaGodziny),
            Cel = "Rezerwacja testowa"
        };

        RezerwacjaService.UtworzRezerwacje(rezerwacja);
        return rezerwacja;
    }

    public TestScenario CreateScenario()
    {
        AddBudynek();
        AddSala();
        AddUzytkownik(1, "one@example.com");
        AddUzytkownik(2, "two@example.com");
        AddWyposazenie();
        WyposazenieService.DodajWyposazenieDoSali(1, 1, 2);
        return new TestScenario(this);
    }
}

public sealed class TestScenario
{
    public TestDatabaseFactory Database { get; }
    public DateTime Data { get; } = new(2026, 11, 20);

    public TestScenario(TestDatabaseFactory database)
    {
        Database = database;
    }

    public Rezerwacja AddRezerwacja(int id, int uzytkownikId = 1,
        int godzina = 10, int czasTrwaniaGodziny = 2)
    {
        return Database.AddRezerwacja(
            id,
            salaId: 1,
            uzytkownikId,
            Data.AddHours(godzina),
            czasTrwaniaGodziny);
    }
}
