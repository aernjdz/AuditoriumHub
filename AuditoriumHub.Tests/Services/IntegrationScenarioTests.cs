using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class IntegrationScenarioTests
{
    [Fact]
    public void EdytujRezerwacje_ZmieniaTerminICelIZapisujeHistorie()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        var rezerwacja = scenario.AddRezerwacja(1);
        var db = scenario.Database;

        db.RezerwacjaService.EdytujRezerwacje(new Rezerwacja
        {
            Id = rezerwacja.Id,
            SalaId = 1,
            UzytkownikId = 1,
            DataOd = scenario.Data.AddHours(8),
            DataDo = scenario.Data.AddHours(10),
            Cel = "Nowy termin"
        });

        var wynik = db.RezerwacjaService.PobierzRezerwacje(1);
        Assert.Equal(scenario.Data.AddHours(8), wynik!.DataOd);
        Assert.Equal("Nowy termin", wynik.Cel);
        Assert.Contains(db.UnitOfWork.HistoriaRezerwacji.GetAll(),
            h => h.RodzajOperacji == "EDYCJA");
    }

    [Fact]
    public void EdytujRezerwacje_MozeZmienicUzytkownika()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        scenario.AddRezerwacja(1);
        var db = scenario.Database;

        db.RezerwacjaService.EdytujRezerwacje(new Rezerwacja
        {
            Id = 1,
            SalaId = 1,
            UzytkownikId = 2,
            DataOd = scenario.Data.AddHours(8),
            DataDo = scenario.Data.AddHours(10),
            Cel = "Przekazana rezerwacja"
        });

        Assert.Equal(2, db.RezerwacjaService.PobierzRezerwacje(1)!.UzytkownikId);
    }

    [Fact]
    public void AnulujRezerwacje_PozwalaPonownieWykorzystacSale()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        scenario.AddRezerwacja(1);
        var db = scenario.Database;
        db.RezerwacjaService.AnulujRezerwacje(1);

        var druga = scenario.AddRezerwacja(2, godzina: 10);

        Assert.Equal(StatusRezerwacji.Aktywna, druga.Status);
    }

    [Fact]
    public void OchronaDanych_BlokujeUsuniecieSaliIUzytkownikaZRezerwacja()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        scenario.AddRezerwacja(1);
        var db = scenario.Database;

        Assert.Throws<InvalidOperationException>(() => db.SalaService.UsunSale(1));
        Assert.Throws<InvalidOperationException>(() => db.UzytkownikService.UsunUzytkownika(1));
    }

    [Fact]
    public void Harmonogram_FiltrujePoSaliUzytkownikuIBudynku()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        scenario.AddRezerwacja(1, godzina: 10);
        scenario.AddRezerwacja(2, uzytkownikId: 2, godzina: 14);
        var db = scenario.Database;

        Assert.Equal(2, db.HarmonogramService.PobierzDlaSali(1).Count);
        Assert.Single(db.HarmonogramService.PobierzDlaUzytkownika(2));
        Assert.Equal(2, db.HarmonogramService.PobierzDzienny(scenario.Data, budynekId: 1).Count);
    }

    [Fact]
    public void Harmonogram_ObslugujeSortowanieIPaginacje()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        scenario.AddRezerwacja(1, godzina: 10);
        scenario.AddRezerwacja(2, uzytkownikId: 2, godzina: 14);
        var db = scenario.Database;

        var wynik = db.HarmonogramService.PobierzDlaSali(
            1, numerStrony: 1, rozmiarStrony: 1, malejaco: true);

        var rezerwacja = Assert.Single(wynik);
        Assert.Equal(2, rezerwacja.Id);
    }

    [Fact]
    public void Harmonogram_PokazujeRezerwacjePrzechodzacaPrzezPolnoc()
    {
        var scenario = new TestDatabaseFactory().CreateScenario();
        var db = scenario.Database;
        scenario.AddRezerwacja(1, godzina: 23, czasTrwaniaGodziny: 2);

        var wynik = db.HarmonogramService.PobierzDzienny(scenario.Data.AddDays(1));

        var rezerwacja = Assert.Single(wynik);
        Assert.Equal(1, rezerwacja.Id);
    }
}
