using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class SalaServiceTests
{
    [Fact]
    public void DodajSale_PowiazujeSaleZBudynkiem()
    {
        var db = new TestDatabaseFactory();

        var sala = db.AddSala();

        Assert.Same(db.UnitOfWork.Budynki.GetById(1), sala.Budynek);
        Assert.Contains(sala, db.UnitOfWork.Budynki.GetById(1)!.Sale);
    }

    [Fact]
    public void DodajSale_OdrzucaDuplikatNumeruWJednymBudynku()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();

        Assert.Throws<InvalidOperationException>(() => db.AddSala(2, 1, 200, "101"));
    }

    [Fact]
    public void ZnajdzSale_FiltrujePoPojemnosciIAktywnosci()
    {
        var db = new TestDatabaseFactory();
        db.AddSala(1, 1, 100, "101");
        db.AddSala(2, 1, 200, "201");
        db.SalaService.DezaktywujSale(1);

        var wynik = db.SalaService.ZnajdzSale(minimalnaPojemnosc: 150, tylkoAktywne: true);

        var sala = Assert.Single(wynik);
        Assert.Equal(2, sala.Id);
    }

    [Fact]
    public void ZnajdzWolneSale_NieZwracaSaliZKolidujacaRezerwacja()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        var od = DateTime.Today.AddHours(10);
        db.AddRezerwacja(dataOd: od);

        var wynik = db.SalaService.ZnajdzWolneSale(od.AddMinutes(30), od.AddHours(1), 50);

        Assert.Empty(wynik);
    }
}
