using AuditoriumHub.DataModel.Entities;

namespace AuditoriumHub.ServiceAbstractions.Services
{
    public interface IHarmonogramService
    {
        List<Rezerwacja> PobierzDzienny(
            DateTime data,
            int? budynekId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzTygodniowy(
            DateTime data,
            int? budynekId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzDlaSali(
            int salaId,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzDlaSaliDzien(
            int salaId,
            DateTime data,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzDlaSaliTydzien(
            int salaId,
            DateTime data,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzDlaUzytkownika(
            int uzytkownikId,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);

        List<Rezerwacja> PobierzHistorieAnulowanych(
            int? budynekId = null,
            int? salaId = null,
            int? uzytkownikId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false);
    }
}
