using AuditoriumHub.ServiceAbstractions.Services;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.DataModel.Enums;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class RezerwacjaService : IRezerwacjaService
    {
        public const int MaksymalnaDlugoscCelu = 500;

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RezerwacjaService> _logger;

        public RezerwacjaService(IUnitOfWork unitOfWork, ILogger<RezerwacjaService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<RezerwacjaService>.Instance;
        }

        public bool SprawdzKonflikt(int salaId, DateTime od, DateTime doDaty)
        {
            WalidujTermin(od, doDaty);

            return _unitOfWork.Rezerwacje.GetAll().Any(r =>
                r.SalaId == salaId &&
                r.Status == StatusRezerwacji.Aktywna &&
                od < r.DataDo && r.DataOd < doDaty);
        }

        public void UtworzRezerwacje(
            Rezerwacja rezerwacja,
            int? wykonujacyUzytkownikId = null)
        {
            ArgumentNullException.ThrowIfNull(rezerwacja);

            var sala = PobierzAktywnaSale(rezerwacja.SalaId);
            var uzytkownik = PobierzAktywnegoUzytkownika(rezerwacja.UzytkownikId);
            var wykonujacy = PobierzWykonujacego(
                wykonujacyUzytkownikId, uzytkownik);

            WalidujRezerwacje(rezerwacja);
            if (SprawdzKonflikt(rezerwacja.SalaId, rezerwacja.DataOd, rezerwacja.DataDo))
            {
                _logger.LogWarning("Rejected reservation due to a time conflict for room {RoomId}", rezerwacja.SalaId);
                throw new InvalidOperationException(
                    $"Sala o Id {rezerwacja.SalaId} jest już zarezerwowana w tym przedziale czasu.");
            }

            rezerwacja.Status = StatusRezerwacji.Aktywna;
            rezerwacja.Sala = sala;
            _unitOfWork.Rezerwacje.Add(rezerwacja);

            var historia = UtworzHistorie(
                rezerwacja.Id,
                wykonujacy.Id,
                "UTWORZENIE",
                $"Utworzono rezerwację sali {rezerwacja.SalaId}.");
            historia.RezerwacjaId = rezerwacja.Id;
            historia.Rezerwacja = rezerwacja;
            DodajHistorie(historia);
            if (!sala.Rezerwacje.Contains(rezerwacja))
                sala.Rezerwacje.Add(rezerwacja);

            _unitOfWork.SaveChanges();
            _logger.LogInformation("Created reservation {ReservationId} for room {RoomId}", rezerwacja.Id, rezerwacja.SalaId);
        }

        public void EdytujRezerwacje(
            Rezerwacja rezerwacja,
            int? wykonujacyUzytkownikId = null)
        {
            ArgumentNullException.ThrowIfNull(rezerwacja);

            var existing = _unitOfWork.Rezerwacje.GetById(rezerwacja.Id)
                ?? throw new InvalidOperationException("Rezerwacja nie istnieje.");

            if (existing.Status != StatusRezerwacji.Aktywna)
                throw new InvalidOperationException(
                    "Nie można edytować anulowanej rezerwacji.");

            var nowaSala = PobierzAktywnaSale(rezerwacja.SalaId);
            var nowyUzytkownik = PobierzAktywnegoUzytkownika(rezerwacja.UzytkownikId);
            var wykonujacy = PobierzWykonujacego(
                wykonujacyUzytkownikId, nowyUzytkownik);
            WalidujRezerwacje(rezerwacja);

            bool konflikt = _unitOfWork.Rezerwacje.GetAll().Any(r =>
                r.Id != existing.Id &&
                r.SalaId == rezerwacja.SalaId &&
                r.Status == StatusRezerwacji.Aktywna &&
                rezerwacja.DataOd < r.DataDo &&
                r.DataOd < rezerwacja.DataDo);

            if (konflikt)
                throw new InvalidOperationException(
                    "Sala jest już zarezerwowana w tym terminie.");

            var poprzedniaSala = _unitOfWork.Sale.GetById(existing.SalaId);
            var historia = UtworzHistorie(
                existing.Id,
                wykonujacy.Id,
                "EDYCJA",
                $"Zmieniono rezerwację: sala {existing.SalaId} -> {rezerwacja.SalaId}, " +
                $"użytkownik {existing.UzytkownikId} -> {rezerwacja.UzytkownikId}.");

            existing.SalaId = rezerwacja.SalaId;
            existing.UzytkownikId = rezerwacja.UzytkownikId;
            existing.Sala = nowaSala;
            existing.ZmienTermin(rezerwacja.DataOd, rezerwacja.DataDo);
            existing.Cel = rezerwacja.Cel.Trim();

            if (poprzedniaSala != null && poprzedniaSala.Id != nowaSala.Id)
                poprzedniaSala.Rezerwacje.Remove(existing);
            if (!nowaSala.Rezerwacje.Contains(existing))
                nowaSala.Rezerwacje.Add(existing);

            DodajHistorie(historia);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Updated reservation {ReservationId}", existing.Id);
        }

        public void AnulujRezerwacje(
            int rezerwacjaId,
            int? wykonujacyUzytkownikId = null)
        {
            var existing = _unitOfWork.Rezerwacje.GetById(rezerwacjaId)
                ?? throw new InvalidOperationException(
                    $"Rezerwacja o Id {rezerwacjaId} nie istnieje.");

            if (existing.Status != StatusRezerwacji.Aktywna)
                throw new InvalidOperationException(
                    $"Nie można anulować rezerwacji o Id {rezerwacjaId}, ponieważ nie jest aktywna.");

            var uzytkownik = PobierzAktywnegoUzytkownika(existing.UzytkownikId);
            var wykonujacy = PobierzWykonujacego(
                wykonujacyUzytkownikId, uzytkownik);
            var historia = UtworzHistorie(
                existing.Id,
                wykonujacy.Id,
                "ANULOWANIE",
                "Anulowano rezerwację.");

            existing.Anuluj();
            DodajHistorie(historia);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Cancelled reservation {ReservationId}", rezerwacjaId);
        }

        public Rezerwacja? PobierzRezerwacje(int rezerwacjaId)
        {
            return _unitOfWork.Rezerwacje.GetById(rezerwacjaId);
        }

        public List<Rezerwacja> PobierzWszystkieRezerwacje()
        {
            return _unitOfWork.Rezerwacje.GetAll();
        }

        private void WalidujRezerwacje(Rezerwacja rezerwacja)
        {
            WalidujTermin(rezerwacja.DataOd, rezerwacja.DataDo);

            if (string.IsNullOrWhiteSpace(rezerwacja.Cel))
                throw new ArgumentException(
                    "Cel rezerwacji nie może być pusty.", nameof(rezerwacja));
            if (rezerwacja.Cel.Trim().Length > MaksymalnaDlugoscCelu)
                throw new ArgumentException(
                    $"Cel rezerwacji nie może przekraczać {MaksymalnaDlugoscCelu} znaków.",
                    nameof(rezerwacja));
        }

        private static void WalidujTermin(DateTime od, DateTime doDaty)
        {
            if (od >= doDaty)
                throw new ArgumentException(
                    "Data rozpoczęcia musi być wcześniejsza niż data zakończenia.");
        }

        private Sala PobierzAktywnaSale(int salaId)
        {
            var sala = _unitOfWork.Sale.GetById(salaId)
                ?? throw new InvalidOperationException(
                    $"Sala o Id {salaId} nie istnieje.");

            if (!sala.CzyAktywna)
                throw new InvalidOperationException(
                    $"Sala o Id {salaId} jest nieaktywna.");

            return sala;
        }

        private Uzytkownik PobierzAktywnegoUzytkownika(int uzytkownikId)
        {
            var uzytkownik = _unitOfWork.Uzytkownicy.GetById(uzytkownikId)
                ?? throw new InvalidOperationException("Użytkownik nie istnieje.");

            if (!uzytkownik.CzyAktywny)
                throw new InvalidOperationException("Użytkownik jest nieaktywny.");

            return uzytkownik;
        }

        private Uzytkownik PobierzWykonujacego(
            int? wykonujacyUzytkownikId,
            Uzytkownik domyslny)
        {
            return wykonujacyUzytkownikId.HasValue
                ? PobierzAktywnegoUzytkownika(wykonujacyUzytkownikId.Value)
                : domyslny;
        }

        private HistoriaRezerwacji UtworzHistorie(
            int rezerwacjaId,
            int uzytkownikId,
            string rodzajOperacji,
            string opisZmiany)
        {
            return new HistoriaRezerwacji
            {
                RezerwacjaId = rezerwacjaId,
                UzytkownikId = uzytkownikId,
                DataZmiany = DateTime.UtcNow,
                RodzajOperacji = rodzajOperacji,
                OpisZmiany = opisZmiany
            };
        }

        private void DodajHistorie(HistoriaRezerwacji historia)
        {
            _unitOfWork.HistoriaRezerwacji.Add(historia);
        }

    }
}


/*
 * Zrealizowano:
 * 1. Historię utworzenia, edycji i anulowania rezerwacji.
 * 2. Rejestrowanie użytkownika wykonującego operację oraz daty UTC.
 * 3. Walidacje przed mutacją i bezpieczną edycję w repozytorium pamięciowym.
 * 4. Synchronizację SalaId z właściwością nawigacyjną Sala.
 * 5. Zmianę użytkownika rezerwacji z kontrolą istnienia i aktywności.
 * 6. Walidację celu i przedziałów czasowych.
 * 7. Testy historii, konfliktów, anulowania i ochrony przed błędną edycją.
 *
 * Do wykonania podczas migracji na EF Core/PostgreSQL:
 * - Change Tracking, transakcje i atomowe SaveChanges().
 */
