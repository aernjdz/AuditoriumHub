using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Security;
using AuditoriumHub.Services.Memory.Services;
using Microsoft.Extensions.Logging;

namespace AuditoriumHub.Seed;

public static class Seeder
{
    public static void Seed(AppDbContext context, ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        logger?.LogInformation("Ensuring database schema exists");
        context.Database.EnsureCreated();

        if (context.Uzytkownicy.Any())
        {
            logger?.LogInformation("Database already contains users; skipping demo seed");
            return;
        }

        logger?.LogInformation("Seeding demo data");

        context.Budynki.AddRange(
            new Budynek { Nazwa = "Budynek Główny", Adres = "ul. Akademicka 1" },
            new Budynek { Nazwa = "Centrum Konferencyjne", Adres = "ul. Uniwersytecka 15" });
        context.Uzytkownicy.AddRange(
            new Administrator
            {
                Imie = "Anna",
                Nazwisko = "Kowalska",
                Email = "anna.kowalska@auditoriumhub.pl",
                PasswordHash = PasswordHasher.Hash("Admin123!")
            },
            new Prowadzacy
            {
                Imie = "Piotr",
                Nazwisko = "Nowak",
                Email = "piotr.nowak@auditoriumhub.pl",
                PasswordHash = PasswordHasher.Hash("Prowadzacy123!")
            });
        context.Wyposazenia.AddRange(
            new Wyposazenie { Nazwa = "Projektor", Opis = "Projektor multimedialny Full HD" },
            new Wyposazenie { Nazwa = "Tablica interaktywna", Opis = "Tablica interaktywna z ekranem dotykowym" },
            new Wyposazenie { Nazwa = "System nagłośnienia", Opis = "Mikrofony i głośniki konferencyjne" });
        context.SaveChanges();

        var mainBuilding = context.Budynki.Single(b => b.Nazwa == "Budynek Główny");
        var conferenceBuilding = context.Budynki.Single(b => b.Nazwa == "Centrum Konferencyjne");
        context.Sale.AddRange(
            new Sala { Numer = "A-101", Pojemnosc = 120, BudynekId = mainBuilding.Id },
            new Sala { Numer = "A-202", Pojemnosc = 60, BudynekId = mainBuilding.Id },
            new Sala { Numer = "K-01", Pojemnosc = 250, BudynekId = conferenceBuilding.Id });
        context.SaveChanges();

        var rooms = context.Sale.OrderBy(s => s.Id).ToList();
        var equipment = context.Wyposazenia.OrderBy(w => w.Id).ToList();
        context.WyposazenieSali.AddRange(
            new WyposazenieSali { SalaId = rooms[0].Id, WyposazenieId = equipment[0].Id, Ilosc = 1 },
            new WyposazenieSali { SalaId = rooms[0].Id, WyposazenieId = equipment[2].Id, Ilosc = 1 },
            new WyposazenieSali { SalaId = rooms[1].Id, WyposazenieId = equipment[0].Id, Ilosc = 1 },
            new WyposazenieSali { SalaId = rooms[1].Id, WyposazenieId = equipment[1].Id, Ilosc = 1 },
            new WyposazenieSali { SalaId = rooms[2].Id, WyposazenieId = equipment[0].Id, Ilosc = 2 },
            new WyposazenieSali { SalaId = rooms[2].Id, WyposazenieId = equipment[2].Id, Ilosc = 2 });

        var users = context.Uzytkownicy.OrderBy(u => u.Id).ToList();
        var dzisiaj = DateTime.Today;
        context.Rezerwacje.AddRange(
            new Rezerwacja
            {
                SalaId = rooms[0].Id,
                UzytkownikId = users[1].Id,
                DataOd = dzisiaj.AddHours(10),
                DataDo = dzisiaj.AddHours(12),
                Cel = "Wykład inauguracyjny"
            },
            new Rezerwacja
            {
                SalaId = rooms[2].Id,
                UzytkownikId = users[0].Id,
                DataOd = dzisiaj.AddDays(1).AddHours(14),
                DataDo = dzisiaj.AddDays(1).AddHours(16),
                Cel = "Konferencja wydziałowa"
            });
        context.SaveChanges();
        logger?.LogInformation("Demo data seed completed");
    }

    public static void Seed(
        MemoryDbContext context,
        BudynekService budynekService,
        SalaService salaService,
        UzytkownikService uzytkownikService,
        RezerwacjaService rezerwacjaService,
        WyposazenieService wyposazenieService)
    {
        if (context.Budynki.Count > 0 || context.Sale.Count > 0 || context.Uzytkownicy.Count > 0)
            return;

        SeedBudynki(budynekService);
        SeedSale(salaService);
        SeedUzytkownicy(uzytkownikService);
        SeedWyposazenie(wyposazenieService);
        SeedRezerwacje(rezerwacjaService);
    }

    private static void SeedBudynki(BudynekService service)
    {
        service.DodajBudynek(new Budynek
        {
            Id = 1,
            Nazwa = "Budynek Główny",
            Adres = "ul. Akademicka 1"
        });

        service.DodajBudynek(new Budynek
        {
            Id = 2,
            Nazwa = "Centrum Konferencyjne",
            Adres = "ul. Uniwersytecka 15"
        });
    }

    private static void SeedSale(SalaService service)
    {
        service.DodajSale(new Sala
        {
            Id = 1,
            Numer = "A-101",
            Pojemnosc = 120,
            BudynekId = 1
        });

        service.DodajSale(new Sala
        {
            Id = 2,
            Numer = "A-202",
            Pojemnosc = 60,
            BudynekId = 1
        });

        service.DodajSale(new Sala
        {
            Id = 3,
            Numer = "K-01",
            Pojemnosc = 250,
            BudynekId = 2
        });
    }

    private static void SeedUzytkownicy(UzytkownikService service)
    {
        service.DodajUzytkownika(new Administrator
        {
            Id = 1,
            Imie = "Anna",
            Nazwisko = "Kowalska",
            Email = "anna.kowalska@auditoriumhub.pl",
            PasswordHash = PasswordHasher.Hash("Admin123!")
        });

        service.DodajUzytkownika(new Prowadzacy
        {
            Id = 2,
            Imie = "Piotr",
            Nazwisko = "Nowak",
            Email = "piotr.nowak@auditoriumhub.pl",
            PasswordHash = PasswordHasher.Hash("Prowadzacy123!")
        });
    }

    private static void SeedWyposazenie(WyposazenieService service)
    {
        service.DodajWyposazenie(new Wyposazenie
        {
            Id = 1,
            Nazwa = "Projektor",
            Opis = "Projektor multimedialny Full HD"
        });

        service.DodajWyposazenie(new Wyposazenie
        {
            Id = 2,
            Nazwa = "Tablica interaktywna",
            Opis = "Tablica interaktywna z ekranem dotykowym"
        });

        service.DodajWyposazenie(new Wyposazenie
        {
            Id = 3,
            Nazwa = "System nagłośnienia",
            Opis = "Mikrofony i głośniki konferencyjne"
        });

        service.DodajWyposazenieDoSali(1, 1, 1);
        service.DodajWyposazenieDoSali(1, 3, 1);
        service.DodajWyposazenieDoSali(2, 1, 1);
        service.DodajWyposazenieDoSali(2, 2, 1);
        service.DodajWyposazenieDoSali(3, 1, 2);
        service.DodajWyposazenieDoSali(3, 3, 2);
    }

    private static void SeedRezerwacje(RezerwacjaService service)
    {
        var dzisiaj = DateTime.Today;

        service.UtworzRezerwacje(new Rezerwacja
        {
            Id = 1,
            SalaId = 1,
            UzytkownikId = 2,
            DataOd = dzisiaj.AddHours(10),
            DataDo = dzisiaj.AddHours(12),
            Cel = "Wykład inauguracyjny"
        });

        service.UtworzRezerwacje(new Rezerwacja
        {
            Id = 2,
            SalaId = 3,
            UzytkownikId = 1,
            DataOd = dzisiaj.AddDays(1).AddHours(14),
            DataDo = dzisiaj.AddDays(1).AddHours(16),
            Cel = "Konferencja wydziałowa"
        });
    }
}
