using AuditoriumHub.Tests.Helpers;

namespace AuditoriumHub.Tests.Services;

public class RezerwacjaServiceTests
{
    [Fact]
    public void UtworzRezerwacje_ZapisujeHistorie()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();

        db.AddRezerwacja();

        var historia = Assert.Single(db.UnitOfWork.HistoriaRezerwacji.GetAll());
        Assert.Equal("UTWORZENIE", historia.RodzajOperacji);
    }

    [Fact]
    public void UtworzRezerwacje_OdrzucaKonfliktTerminow()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        var od = DateTime.Today.AddHours(10);
        db.AddRezerwacja(dataOd: od);

        Assert.Throws<InvalidOperationException>(() => db.RezerwacjaService.UtworzRezerwacje(
            new AuditoriumHub.DataModel.Entities.Rezerwacja
            {
                Id = 2,
                SalaId = 1,
                UzytkownikId = 1,
                DataOd = od.AddHours(1),
                DataDo = od.AddHours(3),
                Cel = "Konflikt"
            }));
    }

    [Fact]
    public void AnulujRezerwacje_ZmieniaStatusIZapisujeHistorie()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();
        db.AddRezerwacja();

        db.RezerwacjaService.AnulujRezerwacje(1);

        Assert.Equal(AuditoriumHub.DataModel.Enums.StatusRezerwacji.Anulowana,
            db.RezerwacjaService.PobierzRezerwacje(1)!.Status);
        Assert.Contains(db.UnitOfWork.HistoriaRezerwacji.GetAll(),
            h => h.RodzajOperacji == "ANULOWANIE");
    }

    [Fact]
    public void UtworzRezerwacje_OdrzucaNiepoprawnyTermin()
    {
        var db = new TestDatabaseFactory();
        db.AddSala();
        db.AddUzytkownik();

        Assert.Throws<ArgumentException>(() => db.RezerwacjaService.UtworzRezerwacje(
            new AuditoriumHub.DataModel.Entities.Rezerwacja
            {
                Id = 1,
                SalaId = 1,
                UzytkownikId = 1,
                DataOd = DateTime.Today.AddHours(12),
                DataDo = DateTime.Today.AddHours(10),
                Cel = "Błędny termin"
            }));
    }
}
