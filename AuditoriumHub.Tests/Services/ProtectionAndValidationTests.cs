using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class ProtectionAndValidationTests
{
    [Fact]
    public void EdytujSale_BlokujeZmniejszeniePojemnosciZAktywnaRezerwacja()
    {
        var db = new TestDatabaseFactory();
        db.AddSala(pojemnosc: 100);
        db.AddUzytkownik();
        db.AddRezerwacja();

        Assert.Throws<InvalidOperationException>(() => db.SalaService.EdytujSale(new Sala
        {
            Id = 1,
            Numer = "101",
            Pojemnosc = 50,
            BudynekId = 1
        }));
    }

    [Fact]
    public void Wyposazenie_BlokujePonownePrzypisanieINieprawidlowaIlosc()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddWyposazenie();
        db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 1);

        Assert.Throws<InvalidOperationException>(() =>
            db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            db.WyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 0));
    }

    [Fact]
    public void ZnajdzWolneSale_WymagaPoprawnegoZakresuDat()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();

        Assert.Throws<ArgumentException>(() => db.SalaService.ZnajdzWolneSale(
            DateTime.Today.AddHours(12), DateTime.Today.AddHours(10), 10));
    }

    [Fact]
    public void DezaktywowanyUzytkownikNieMozeUtworzycRezerwacji()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        db.UzytkownikService.DezaktywujUzytkownika(1);

        Assert.Throws<InvalidOperationException>(() => db.AddRezerwacja());
    }
}
