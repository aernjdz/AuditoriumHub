using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class UzytkownikServiceTests
{
    [Fact]
    public void DodajUzytkownika_NormalizujeEmail()
    {
        var db = new TestDatabaseFactory();

        var uzytkownik = db.AddUzytkownik(email: "  JAN@EXAMPLE.COM  ");

        Assert.Equal("jan@example.com", uzytkownik.Email);
    }

    [Fact]
    public void DodajUzytkownika_OdrzucaNiepoprawnyEmail()
    {
        var db = new TestDatabaseFactory();

        Assert.Throws<ArgumentException>(() => db.AddUzytkownik(email: "niepoprawny"));
    }

    [Fact]
    public void ZnajdzUzytkownikow_FiltrujePoRoliIAktywnosci()
    {
        var db = new TestDatabaseFactory();
        db.AddUzytkownik();
        db.UzytkownikService.DezaktywujUzytkownika(1);

        var wynik = db.UzytkownikService.ZnajdzUzytkownikow(
            rola: "Prowadzacy", tylkoAktywni: false);

        var uzytkownik = Assert.Single(wynik);
        Assert.Equal(1, uzytkownik.Id);
    }

    [Fact]
    public void AktywujIZmienRole_ModyfikujaUzytkownika()
    {
        var db = new TestDatabaseFactory();
        db.AddUzytkownik();
        db.UzytkownikService.DezaktywujUzytkownika(1);

        db.UzytkownikService.AktywujUzytkownika(1);
        db.UzytkownikService.ZmienRole(1, nameof(Administrator));

        var wynik = db.UzytkownikService.PobierzUzytkownika(1);
        Assert.True(wynik!.CzyAktywny);
        Assert.IsType<Administrator>(wynik);
    }

    [Fact]
    public void UsunUzytkownika_BlokujeUsuniecieGdyMaHistorie()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        db.AddRezerwacja();
        db.RezerwacjaService.AnulujRezerwacje(1);

        Assert.Throws<InvalidOperationException>(() => db.UzytkownikService.UsunUzytkownika(1));
    }
}
