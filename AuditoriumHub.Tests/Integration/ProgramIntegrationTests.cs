using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.Services.Memory.Services;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Integration;

public sealed class ProgramIntegrationTests
{
    [Fact(DisplayName = "Pełny scenariusz integracyjny z Program.cs")]
    public void PelnyScenariuszProgramu_PrzechodziWszystkieTesty()
    {
        var context = new TestDatabaseFactory();
        var budynekService = context.BudynekService;
        var salaService = context.SalaService;
        var uzytkownikService = context.UzytkownikService;
        var rezerwacjaService = context.RezerwacjaService;
        var harmonogramService = context.HarmonogramService;
        var wyposazenieService = context.WyposazenieService;

        var budynek = new Budynek
        {
            Id = 1,
            Nazwa = "Budynek A",
            Adres = "ul. Akademicka 1"
        };

        budynekService.DodajBudynek(budynek);
        Assert.Single(budynekService.PobierzWszystkieBudynki());

        var pobranyBudynek = budynekService.PobierzBudynek(1);
        Assert.NotNull(pobranyBudynek);
        Assert.Equal("Budynek A", pobranyBudynek.Nazwa);

        budynekService.EdytujBudynek(new Budynek
        {
            Id = 1,
            Nazwa = "Budynek Informatyki",
            Adres = "ul. Akademicka 1"
        });
        Assert.Equal("Budynek Informatyki", budynekService.PobierzBudynek(1)!.Nazwa);

        Assert.Throws<ArgumentException>(() => budynekService.DodajBudynek(
            new Budynek { Id = 2, Nazwa = "", Adres = "Test" }));
        Assert.Throws<InvalidOperationException>(() => budynekService.DodajBudynek(
            new Budynek { Id = 2, Nazwa = " budynek informatyki ", Adres = "ul. Testowa 2" }));
        Assert.Single(budynekService.ZnajdzBudynki("informatyki"));
        Assert.Single(budynekService.ZnajdzBudynki("akademicka"));
        Assert.Throws<ArgumentException>(() => budynekService.DodajBudynek(
            new Budynek
            {
                Id = 2,
                Nazwa = "Budynek B",
                Adres = new string('A', BudynekService.MaksymalnaDlugoscAdresu + 1)
            }));

        var sala = new Sala
        {
            Id = 1,
            Numer = "101",
            Pojemnosc = 30,
            BudynekId = 1,
            CzyAktywna = true
        };
        salaService.DodajSale(sala);
        Assert.Single(salaService.PobierzWszystkieSale());

        Assert.Throws<InvalidOperationException>(() => salaService.DodajSale(
            new Sala { Id = 2, Numer = "102", Pojemnosc = 20, BudynekId = 999 }));
        Assert.Throws<ArgumentException>(() => salaService.DodajSale(
            new Sala { Id = 2, Numer = "102", Pojemnosc = -5, BudynekId = 1 }));

        salaService.EdytujSale(new Sala
        {
            Id = 1,
            Numer = "101",
            Pojemnosc = 40,
            BudynekId = 1
        });
        Assert.Equal(40, salaService.PobierzSale(1)!.Pojemnosc);

        Assert.Throws<InvalidOperationException>(() => salaService.DodajSale(
            new Sala { Id = 2, Numer = " 101 ", Pojemnosc = 20, BudynekId = 1 }));
        Assert.Single(salaService.ZnajdzSale("10", 1, 30, true));
        Assert.Single(budynekService.PobierzSaleBudynku(1));
        Assert.Throws<InvalidOperationException>(() => budynekService.UsunBudynek(1));

        var prowadzacy = new Prowadzacy
        {
            Id = 1,
            Imie = "Jan",
            Nazwisko = "Kowalski",
            Email = "jan@example.com",
            CzyAktywny = true
        };
        uzytkownikService.DodajUzytkownika(prowadzacy);
        Assert.Single(uzytkownikService.PobierzWszystkichUzytkownikow());
        Assert.Throws<InvalidOperationException>(() => uzytkownikService.DodajUzytkownika(
            new Prowadzacy
            {
                Id = 2,
                Imie = "Adam",
                Nazwisko = "Nowak",
                Email = "JAN@example.com"
            }));
        Assert.Single(uzytkownikService.ZnajdzPoNazwisku("kow"));
        Assert.Equal("jan@example.com", prowadzacy.Email);
        Assert.Single(uzytkownikService.ZnajdzUzytkownikow(
            email: "JAN@EXAMPLE.COM", rola: "Prowadzacy", tylkoAktywni: true));
        Assert.Throws<ArgumentException>(() => uzytkownikService.DodajUzytkownika(
            new Prowadzacy
            {
                Id = 3,
                Imie = "Test",
                Nazwisko = "Błędny",
                Email = "niepoprawny-email"
            }));

        uzytkownikService.DodajUzytkownika(new Prowadzacy
        {
            Id = 2,
            Imie = "Adam",
            Nazwisko = "Nowak",
            Email = "adam@example.com",
            CzyAktywny = true
        });
        Assert.True(uzytkownikService.PobierzUzytkownika(2)!.CzyAktywny);
        uzytkownikService.DezaktywujUzytkownika(2);
        Assert.False(uzytkownikService.PobierzUzytkownika(2)!.CzyAktywny);
        uzytkownikService.AktywujUzytkownika(2);
        Assert.True(uzytkownikService.PobierzUzytkownika(2)!.CzyAktywny);
        uzytkownikService.ZmienRole(2, "Administrator");
        Assert.IsType<Administrator>(uzytkownikService.PobierzUzytkownika(2));

        var projektor = new Wyposazenie
        {
            Id = 1,
            Nazwa = "Projektor",
            Opis = "Projektor multimedialny"
        };
        wyposazenieService.DodajWyposazenie(projektor);
        Assert.Single(wyposazenieService.PobierzWszystkieWyposazenia());
        Assert.Throws<InvalidOperationException>(() => wyposazenieService.DodajWyposazenie(
            new Wyposazenie { Id = 2, Nazwa = " projektor ", Opis = "Duplikat" }));
        wyposazenieService.DodajWyposazenieDoSali(1, 1, 2);
        Assert.Equal(2, wyposazenieService.PobierzWyposazenieSali(1).Single().Ilosc);
        wyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 3);
        Assert.Equal(3, wyposazenieService.PobierzWyposazenieSali(1).Single().Ilosc);
        Assert.Single(wyposazenieService.ZnajdzSalePoWyposazeniu(
            new Dictionary<int, int> { [1] = 3 }));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            wyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 0));
        Assert.Single(salaService.ZnajdzWolneSale(
            new DateTime(2026, 12, 1, 10, 0, 0),
            new DateTime(2026, 12, 1, 12, 0, 0),
            20, 1, new Dictionary<int, int> { [1] = 2 }));
        Assert.Throws<InvalidOperationException>(() =>
            wyposazenieService.DodajWyposazenieDoSali(1, 1, 1));
        Assert.Throws<InvalidOperationException>(() => wyposazenieService.UsunWyposazenie(1));

        var data = new DateTime(2026, 11, 20);
        var rezerwacja1 = new Rezerwacja
        {
            Id = 1,
            SalaId = 1,
            UzytkownikId = 1,
            DataOd = data.AddHours(10),
            DataDo = data.AddHours(12),
            Cel = "Wykład z programowania"
        };
        rezerwacjaService.UtworzRezerwacje(rezerwacja1);
        Assert.Equal(StatusRezerwacji.Aktywna, rezerwacjaService.PobierzRezerwacje(1)!.Status);
        var historiaUtworzenia = context.UnitOfWork.HistoriaRezerwacji.GetAll();
        Assert.Single(historiaUtworzenia);
        Assert.Equal("UTWORZENIE", historiaUtworzenia[0].RodzajOperacji);
        Assert.Equal(1, historiaUtworzenia[0].UzytkownikId);

        Assert.Throws<InvalidOperationException>(() => salaService.EdytujSale(new Sala
        {
            Id = 1,
            Numer = "101",
            Pojemnosc = 20,
            BudynekId = 1
        }));

        var rezerwacja2 = new Rezerwacja
        {
            Id = 2,
            SalaId = 1,
            UzytkownikId = 1,
            DataOd = data.AddHours(11),
            DataDo = data.AddHours(13),
            Cel = "Ćwiczenia"
        };
        Assert.True(rezerwacjaService.SprawdzKonflikt(1, data.AddHours(11), data.AddHours(13)));
        Assert.Throws<InvalidOperationException>(() => rezerwacjaService.UtworzRezerwacje(rezerwacja2));
        Assert.Null(rezerwacjaService.PobierzRezerwacje(2));
        Assert.Throws<ArgumentException>(() => rezerwacjaService.SprawdzKonflikt(
            1, data.AddHours(15), data.AddHours(10)));
        Assert.Empty(salaService.ZnajdzWolneSale(data.AddHours(11), data.AddHours(12), 20));

        rezerwacjaService.EdytujRezerwacje(new Rezerwacja
        {
            Id = 1,
            SalaId = 1,
            UzytkownikId = 1,
            DataOd = data.AddHours(9),
            DataDo = data.AddHours(11),
            Cel = "Nowy termin wykładu"
        });
        Assert.Equal(data.AddHours(9), rezerwacjaService.PobierzRezerwacje(1)!.DataOd);
        Assert.Equal("Nowy termin wykładu", rezerwacjaService.PobierzRezerwacje(1)!.Cel);
        Assert.Single(context.UnitOfWork.HistoriaRezerwacji.GetAll()
            .Where(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "EDYCJA"));

        rezerwacjaService.EdytujRezerwacje(new Rezerwacja
        {
            Id = 1,
            SalaId = 1,
            UzytkownikId = 2,
            DataOd = data.AddHours(9),
            DataDo = data.AddHours(11),
            Cel = "Rezerwacja przekazana"
        });
        Assert.Equal(2, rezerwacjaService.PobierzRezerwacje(1)!.UzytkownikId);
        Assert.Equal(2, context.UnitOfWork.HistoriaRezerwacji.GetAll()
            .Count(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "EDYCJA"));

        rezerwacjaService.AnulujRezerwacje(1);
        Assert.Equal(StatusRezerwacji.Anulowana, rezerwacjaService.PobierzRezerwacje(1)!.Status);
        Assert.Single(context.UnitOfWork.HistoriaRezerwacji.GetAll()
            .Where(h => h.RezerwacjaId == 1 && h.RodzajOperacji == "ANULOWANIE"));
        Assert.Throws<InvalidOperationException>(() => rezerwacjaService.AnulujRezerwacje(1));
        rezerwacjaService.UtworzRezerwacje(rezerwacja2);
        Assert.Equal(StatusRezerwacji.Aktywna, rezerwacjaService.PobierzRezerwacje(2)!.Status);

        Assert.Single(harmonogramService.PobierzDzienny(data));
        Assert.Single(harmonogramService.PobierzTygodniowy(data));
        Assert.Single(harmonogramService.PobierzDlaSali(1));
        Assert.Single(harmonogramService.PobierzDlaUzytkownika(1));
        Assert.Single(harmonogramService.PobierzDzienny(data, budynekId: 1));
        Assert.Single(harmonogramService.PobierzDlaSaliDzien(1, data));
        Assert.Single(harmonogramService.PobierzDlaSaliTydzien(1, data));
        Assert.Single(harmonogramService.PobierzHistorieAnulowanych(
            budynekId: 1, salaId: 1, uzytkownikId: 2));
        Assert.Equal(2, harmonogramService.PobierzDlaSali(
            1, numerStrony: 1, rozmiarStrony: 1, malejaco: true).Single().Id);

        rezerwacjaService.UtworzRezerwacje(new Rezerwacja
        {
            Id = 3,
            SalaId = 1,
            UzytkownikId = 2,
            DataOd = data.AddDays(1).AddHours(23),
            DataDo = data.AddDays(2).AddHours(1),
            Cel = "Wydarzenie nocne"
        });
        Assert.Equal(3, harmonogramService.PobierzDzienny(data.AddDays(2)).Single().Id);
        Assert.Equal(2, harmonogramService.PobierzTygodniowy(data).Count);
        Assert.Empty(harmonogramService.PobierzTygodniowy(data.AddDays(7)));

        Assert.Throws<InvalidOperationException>(() => salaService.UsunSale(1));
        Assert.Throws<InvalidOperationException>(() => uzytkownikService.UsunUzytkownika(1));
        uzytkownikService.DezaktywujUzytkownika(1);
        Assert.False(uzytkownikService.PobierzUzytkownika(1)!.CzyAktywny);
        salaService.DezaktywujSale(1);
        Assert.False(salaService.PobierzSale(1)!.CzyAktywna);
        wyposazenieService.UsunWyposazenieZSali(1, 1);
        Assert.Empty(wyposazenieService.PobierzWyposazenieSali(1));
        wyposazenieService.UsunWyposazenie(1);
        Assert.Null(wyposazenieService.PobierzWyposazenie(1));
    }
}
