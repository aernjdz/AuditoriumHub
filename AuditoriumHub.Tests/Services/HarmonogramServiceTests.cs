using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class HarmonogramServiceTests
{
    [Fact]
    public void PobierzDzienny_ZwracaAktywneRezerwacjeWZakresieDnia()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        var data = DateTime.Today.AddHours(10);
        db.AddRezerwacja(dataOd: data);

        var wynik = db.HarmonogramService.PobierzDzienny(DateTime.Today);

        var rezerwacja = Assert.Single(wynik);
        Assert.Equal(1, rezerwacja.Id);
    }

    [Fact]
    public void PobierzDlaUzytkownika_FiltrujePoUzytkowniku()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik(1, "one@example.com");
        db.AddUzytkownik(2, "two@example.com");
        db.AddRezerwacja(uzytkownikId: 1);
        db.AddRezerwacja(2, 1, 2, DateTime.Today.AddHours(14));

        var wynik = db.HarmonogramService.PobierzDlaUzytkownika(2);

        var rezerwacja = Assert.Single(wynik);
        Assert.Equal(2, rezerwacja.Id);
    }

    [Fact]
    public void PobierzHistorieAnulowanych_ZwracaTylkoAnulowane()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        db.AddRezerwacja();
        db.AddRezerwacja(2, 1, 1, DateTime.Today.AddHours(14));
        db.RezerwacjaService.AnulujRezerwacje(1);

        var wynik = db.HarmonogramService.PobierzHistorieAnulowanych();

        var rezerwacja = Assert.Single(wynik);
        Assert.Equal(StatusRezerwacji.Anulowana, rezerwacja.Status);
    }

    [Fact]
    public void PobierzDzienny_OdrzucaNiepoprawnaPaginacje()
    {
        var db = new TestDatabaseFactory();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            db.HarmonogramService.PobierzDzienny(DateTime.Today, numerStrony: 0));
    }
}
