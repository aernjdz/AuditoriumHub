using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.ServiceAbstractions.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class HarmonogramService : IHarmonogramService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<HarmonogramService> _logger;

        public HarmonogramService(IUnitOfWork unitOfWork, ILogger<HarmonogramService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<HarmonogramService>.Instance;
        }

        public List<Rezerwacja> PobierzDzienny(
            DateTime data,
            int? budynekId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            return PobierzWZakresie(
                data.Date,
                data.Date.AddDays(1),
                budynekId,
                null,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco);
        }

        public List<Rezerwacja> PobierzTygodniowy(
            DateTime data,
            int? budynekId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            var dniOdPoniedzialku = ((int)data.DayOfWeek + 6) % 7;
            var poczatek = data.Date.AddDays(-dniOdPoniedzialku);

            return PobierzWZakresie(
                poczatek,
                poczatek.AddDays(7),
                budynekId,
                null,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco);
        }

        public List<Rezerwacja> PobierzDlaSali(
            int salaId,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            SprawdzSale(salaId);

            return PobierzWZakresie(
                null,
                null,
                null,
                salaId,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco);
        }

        public List<Rezerwacja> PobierzDlaSaliDzien(
            int salaId,
            DateTime data,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            SprawdzSale(salaId);

            return PobierzWZakresie(
                data.Date,
                data.Date.AddDays(1),
                null,
                salaId,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco);
        }

        public List<Rezerwacja> PobierzDlaSaliTydzien(
            int salaId,
            DateTime data,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            SprawdzSale(salaId);
            var dniOdPoniedzialku = ((int)data.DayOfWeek + 6) % 7;
            var poczatek = data.Date.AddDays(-dniOdPoniedzialku);

            return PobierzWZakresie(
                poczatek,
                poczatek.AddDays(7),
                null,
                salaId,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco);
        }

        public List<Rezerwacja> PobierzDlaUzytkownika(
            int uzytkownikId,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            if (_unitOfWork.Uzytkownicy.GetById(uzytkownikId) == null)
                throw new InvalidOperationException("Użytkownik nie istnieje.");

            return PobierzWZakresie(
                null,
                null,
                null,
                null,
                StatusRezerwacji.Aktywna,
                numerStrony,
                rozmiarStrony,
                malejaco,
                rezerwacja => rezerwacja.UzytkownikId == uzytkownikId);
        }

        public List<Rezerwacja> PobierzHistorieAnulowanych(
            int? budynekId = null,
            int? salaId = null,
            int? uzytkownikId = null,
            int numerStrony = 1,
            int rozmiarStrony = 50,
            bool malejaco = false)
        {
            if (salaId.HasValue)
                SprawdzSale(salaId.Value);
            SprawdzBudynek(budynekId);
            if (uzytkownikId.HasValue &&
                _unitOfWork.Uzytkownicy.GetById(uzytkownikId.Value) == null)
            {
                throw new InvalidOperationException("Użytkownik nie istnieje.");
            }

            return PobierzWZakresie(
                null,
                null,
                budynekId,
                salaId,
                StatusRezerwacji.Anulowana,
                numerStrony,
                rozmiarStrony,
                malejaco,
                rezerwacja => !uzytkownikId.HasValue ||
                              rezerwacja.UzytkownikId == uzytkownikId.Value);
        }

        private List<Rezerwacja> PobierzWZakresie(
            DateTime? poczatek,
            DateTime? koniec,
            int? budynekId,
            int? salaId,
            StatusRezerwacji status,
            int numerStrony,
            int rozmiarStrony,
            bool malejaco,
            Func<Rezerwacja, bool>? dodatkowyFiltr = null)
        {
            WalidujPaginacje(numerStrony, rozmiarStrony);
            SprawdzBudynek(budynekId);

            var rezerwacje = _unitOfWork.Rezerwacje.GetAll()
                .Where(r => r.Status == status);

            if (poczatek.HasValue && koniec.HasValue)
            {
                rezerwacje = rezerwacje.Where(r =>
                    r.DataOd < koniec.Value && r.DataDo > poczatek.Value);
            }

            if (salaId.HasValue)
                rezerwacje = rezerwacje.Where(r => r.SalaId == salaId.Value);

            if (budynekId.HasValue)
            {
                var saleBudynku = _unitOfWork.Sale.GetAll()
                    .Where(s => s.BudynekId == budynekId.Value)
                    .Select(s => s.Id)
                    .ToHashSet();
                rezerwacje = rezerwacje.Where(r => saleBudynku.Contains(r.SalaId));
            }

            if (dodatkowyFiltr != null)
                rezerwacje = rezerwacje.Where(dodatkowyFiltr);

            var posortowane = malejaco
                ? rezerwacje.OrderByDescending(r => r.DataOd).ThenByDescending(r => r.Id)
                : rezerwacje.OrderBy(r => r.DataOd).ThenBy(r => r.Id);

            var wynik = posortowane
                .Skip((numerStrony - 1) * rozmiarStrony)
                .Take(rozmiarStrony)
                .ToList();
            _logger.LogDebug("Loaded {ReservationCount} schedule entries for page {PageNumber}", wynik.Count, numerStrony);
            return wynik;
        }

        private void SprawdzBudynek(int? budynekId)
        {
            if (budynekId.HasValue &&
                _unitOfWork.Budynki.GetById(budynekId.Value) == null)
            {
                throw new InvalidOperationException("Budynek nie istnieje.");
            }
        }

        private void SprawdzSale(int salaId)
        {
            if (_unitOfWork.Sale.GetById(salaId) == null)
                throw new InvalidOperationException("Sala nie istnieje.");
        }

        private static void WalidujPaginacje(int numerStrony, int rozmiarStrony)
        {
            if (numerStrony <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(numerStrony), "Numer strony musi być większy od zera.");
            if (rozmiarStrony <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(rozmiarStrony), "Rozmiar strony musi być większy od zera.");
        }
    }
}

/*
 * Zrealizowano:
 * 1. Filtrowanie harmonogramu według budynku.
 * 2. Harmonogram konkretnej sali w wybranym dniu lub tygodniu.
 * 3. Osobny widok historii anulowanych rezerwacji.
 * 4. Paginację i sortowanie wyników.
 * 5. Testy przejścia przez północ oraz granicy tygodnia.
 *
 * Do wykonania podczas migracji na EF Core:
 * 6. Przeniesienie filtrowania do zapytań wykonywanych przez bazę danych.
 */
