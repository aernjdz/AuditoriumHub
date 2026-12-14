using System.Text.RegularExpressions;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.ServiceAbstractions.Services;
using AuditoriumHub.ServiceAbstractions.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class UzytkownikService : IUzytkownikService
    {
        public const int MaksymalnaDlugoscImienia = 100;
        public const int MaksymalnaDlugoscNazwiska = 100;
        public const int MaksymalnaDlugoscEmaila = 254;

        private static readonly Regex FormatEmaila = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UzytkownikService> _logger;

        public UzytkownikService(IUnitOfWork unitOfWork, ILogger<UzytkownikService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<UzytkownikService>.Instance;
        }

        public void DodajUzytkownika(Uzytkownik uzytkownik)
        {
            WalidujUzytkownika(uzytkownik);

            if (EmailJestZajety(uzytkownik.Email))
                throw new InvalidOperationException(
                    "Użytkownik o podanym adresie email już istnieje.");

            _unitOfWork.Uzytkownicy.Add(uzytkownik);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Created user {UserId} with role {Role}", uzytkownik.Id, uzytkownik.GetType().Name);
        }

        public void EdytujUzytkownika(Uzytkownik uzytkownik)
        {
            ArgumentNullException.ThrowIfNull(uzytkownik);

            var existing = _unitOfWork.Uzytkownicy.GetById(uzytkownik.Id)
                ?? throw new InvalidOperationException("Użytkownik nie istnieje.");

            WalidujUzytkownika(uzytkownik);
            if (EmailJestZajety(uzytkownik.Email, uzytkownik.Id))
                throw new InvalidOperationException("Adres email jest już używany.");

            existing.Imie = uzytkownik.Imie.Trim();
            existing.Nazwisko = uzytkownik.Nazwisko.Trim();
            existing.Email = NormalizujEmail(uzytkownik.Email);
            existing.PasswordHash = uzytkownik.PasswordHash;
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Updated user {UserId}", existing.Id);
        }

        public void UsunUzytkownika(int id)
        {
            if (_unitOfWork.Uzytkownicy.GetById(id) == null)
                throw new InvalidOperationException("Użytkownik nie istnieje.");

            bool maRezerwacje = _unitOfWork.Rezerwacje.GetAll()
                .Any(r => r.UzytkownikId == id);
            bool maHistorie = _unitOfWork.HistoriaRezerwacji.GetAll()
                .Any(h => h.UzytkownikId == id);

            if (maRezerwacje || maHistorie)
                throw new InvalidOperationException(
                    "Nie można usunąć użytkownika posiadającego rezerwacje lub historię zmian.");

            _unitOfWork.Uzytkownicy.Delete(id);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deleted user {UserId}", id);
        }

        public void DezaktywujUzytkownika(int id)
        {
            var existing = PobierzIstniejacego(id);
            existing.Dezaktywuj();
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deactivated user {UserId}", id);
        }

        public void AktywujUzytkownika(int id)
        {
            var existing = PobierzIstniejacego(id);
            existing.CzyAktywny = true;
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Activated user {UserId}", id);
        }

        public void ZmienRole(int id, string rola)
        {
            var existing = PobierzIstniejacego(id);
            var nowaRola = NormalizujRole(rola);

            if (existing.GetType() == nowaRola)
                return;

            Uzytkownik zmieniony = nowaRola == typeof(Administrator)
                ? new Administrator()
                : new Prowadzacy();

            zmieniony.Id = existing.Id;
            zmieniony.Imie = existing.Imie;
            zmieniony.Nazwisko = existing.Nazwisko;
            zmieniony.Email = existing.Email;
            zmieniony.PasswordHash = existing.PasswordHash;
            zmieniony.CzyAktywny = existing.CzyAktywny;

            _unitOfWork.Uzytkownicy.Update(zmieniony);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Changed role for user {UserId} to {Role}", id, nowaRola.Name);
        }

        public Uzytkownik? PobierzUzytkownika(int id)
        {
            return _unitOfWork.Uzytkownicy.GetById(id);
        }

        public List<Uzytkownik> PobierzWszystkichUzytkownikow()
        {
            return _unitOfWork.Uzytkownicy.GetAll();
        }

        public List<Uzytkownik> ZnajdzPoNazwisku(string nazwisko)
        {
            if (string.IsNullOrWhiteSpace(nazwisko))
                return new List<Uzytkownik>();

            return ZnajdzUzytkownikow(nazwisko: nazwisko);
        }

        public List<Uzytkownik> ZnajdzUzytkownikow(
            string? imie = null,
            string? nazwisko = null,
            string? email = null,
            int? id = null,
            string? rola = null,
            bool? tylkoAktywni = null)
        {
            Type? typRoli = null;
            if (!string.IsNullOrWhiteSpace(rola))
                typRoli = NormalizujRole(rola);

            var wynik = _unitOfWork.Uzytkownicy.GetAll().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(imie))
                wynik = wynik.Where(u => u.Imie.Contains(
                    imie.Trim(), StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(nazwisko))
                wynik = wynik.Where(u => u.Nazwisko.Contains(
                    nazwisko.Trim(), StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(email))
            {
                var szukanyEmail = NormalizujEmail(email);
                wynik = wynik.Where(u => u.Email.Contains(
                    szukanyEmail, StringComparison.OrdinalIgnoreCase));
            }
            if (id.HasValue)
                wynik = wynik.Where(u => u.Id == id.Value);
            if (typRoli != null)
                wynik = wynik.Where(u => u.GetType() == typRoli);
            if (tylkoAktywni.HasValue)
                wynik = wynik.Where(u => u.CzyAktywny == tylkoAktywni.Value);

            return wynik.OrderBy(u => u.Nazwisko)
                .ThenBy(u => u.Imie)
                .ToList();
        }

        private void WalidujUzytkownika(Uzytkownik uzytkownik)
        {
            ArgumentNullException.ThrowIfNull(uzytkownik);

            if (string.IsNullOrWhiteSpace(uzytkownik.Imie) ||
                string.IsNullOrWhiteSpace(uzytkownik.Nazwisko) ||
                string.IsNullOrWhiteSpace(uzytkownik.Email))
            {
                throw new ArgumentException(
                    "Imię, nazwisko i email są wymagane.", nameof(uzytkownik));
            }

            if (uzytkownik.Imie.Trim().Length > MaksymalnaDlugoscImienia)
                throw new ArgumentException("Imię jest zbyt długie.", nameof(uzytkownik));
            if (uzytkownik.Nazwisko.Trim().Length > MaksymalnaDlugoscNazwiska)
                throw new ArgumentException("Nazwisko jest zbyt długie.", nameof(uzytkownik));

            var email = NormalizujEmail(uzytkownik.Email);
            if (email.Length > MaksymalnaDlugoscEmaila || !FormatEmaila.IsMatch(email))
                throw new ArgumentException("Adres email ma nieprawidłowy format.", nameof(uzytkownik));

            uzytkownik.Imie = uzytkownik.Imie.Trim();
            uzytkownik.Nazwisko = uzytkownik.Nazwisko.Trim();
            uzytkownik.Email = email;
        }

        private bool EmailJestZajety(string email, int? pomijanyId = null)
        {
            var znormalizowany = NormalizujEmail(email);
            return _unitOfWork.Uzytkownicy.GetAll().Any(u =>
                u.Id != pomijanyId &&
                string.Equals(NormalizujEmail(u.Email), znormalizowany,
                    StringComparison.OrdinalIgnoreCase));
        }

        private Uzytkownik PobierzIstniejacego(int id)
        {
            return _unitOfWork.Uzytkownicy.GetById(id)
                ?? throw new InvalidOperationException("Użytkownik nie istnieje.");
        }

        private static string NormalizujEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }

        private static Type NormalizujRole(string rola)
        {
            var znormalizowana = rola.Trim();
            if (znormalizowana.Equals(nameof(Administrator), StringComparison.OrdinalIgnoreCase))
                return typeof(Administrator);
            if (znormalizowana.Equals(nameof(Prowadzacy), StringComparison.OrdinalIgnoreCase))
                return typeof(Prowadzacy);

            throw new ArgumentException(
                "Rola musi być równa Administrator albo Prowadzacy.", nameof(rola));
        }
    }
}

/*
 * TODO zrealizowane w warstwie pamięciowej.
 * Integracja z PostgreSQL/EF Core, TPH, indeksy bazodanowe i asynchroniczne
 * metody pozostają zakresem przyszłej migracji infrastruktury.
 */
