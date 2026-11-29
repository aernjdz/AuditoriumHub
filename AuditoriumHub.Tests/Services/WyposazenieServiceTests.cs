using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class WyposazenieServiceTests
{
    [Fact]
    public void DodajWyposazenieDoSali_TworzyPrzypisanie()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddWyposazenie();

        db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 2);

        var przypisanie = Assert.Single(db.WyposazenieService.PobierzWyposazenieSali(1));
        Assert.Equal(2, przypisanie.Ilosc);
    }

    [Fact]
    public void ZmienIloscWyposazeniaWSali_AktualizujeIlosc()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddWyposazenie();
        db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 2);

        db.WyposazenieService.ZmienIloscWyposazeniaWSali(1, 1, 5);

        Assert.Equal(5, db.WyposazenieService.PobierzWyposazenieSali(1).Single().Ilosc);
    }

    [Fact]
    public void ZnajdzSalePoWyposazeniu_WeryfikujeWymaganaIlosc()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddWyposazenie();
        db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 2);

        Assert.Single(db.WyposazenieService.ZnajdzSalePoWyposazeniu(
            new Dictionary<int, int> { [1] = 2 }));
        Assert.Empty(db.WyposazenieService.ZnajdzSalePoWyposazeniu(
            new Dictionary<int, int> { [1] = 3 }));
    }

    [Fact]
    public void UsunWyposazenie_BlokujeUsunieciePrzypisanego()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddWyposazenie();
        db.WyposazenieService.DodajWyposazenieDoSali(1, 1, 1);

        Assert.Throws<InvalidOperationException>(() => db.WyposazenieService.UsunWyposazenie(1));
    }
}
