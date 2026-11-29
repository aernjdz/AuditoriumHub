using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class BudynekServiceTests
{
    [Fact]
    public void DodajBudynek_NormalizujeDaneIUdostepniaBudynek()
    {
        var db = new TestDatabaseFactory();

        db.BudynekService.DodajBudynek(new Budynek
        {
            Id = 1,
            Nazwa = "  Budynek A  ",
            Adres = "  ul. Testowa 1  "
        });

        var wynik = db.BudynekService.PobierzBudynek(1);
        Assert.NotNull(wynik);
        Assert.Equal("Budynek A", wynik.Nazwa);
        Assert.Equal("ul. Testowa 1", wynik.Adres);
    }

    [Fact]
    public void DodajBudynek_OdrzucaDuplikatNazwyBezWzgleduNaWielkoscLiter()
    {
        var db = new TestDatabaseFactory();
        db.AddBudynek();

        Assert.Throws<InvalidOperationException>(() => db.BudynekService.DodajBudynek(
            new Budynek { Id = 2, Nazwa = "budynek a", Adres = "ul. Inna 2" }));
    }

    [Fact]
    public void ZnajdzBudynki_SzukaPoNazwieLubAdresie()
    {
        var db = new TestDatabaseFactory();
        db.AddBudynek(1, "Budynek A");
        db.AddBudynek(2, "Budynek B");

        var wynik = db.BudynekService.ZnajdzBudynki("testowa 2");

        var budynek = Assert.Single(wynik);
        Assert.Equal(2, budynek.Id);
    }

    [Fact]
    public void UsunBudynek_BlokujeUsuniecieGdyPosiadaSale()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();

        Assert.Throws<InvalidOperationException>(() => db.BudynekService.UsunBudynek(1));
    }
}
