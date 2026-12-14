using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.ServiceAbstractions.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class WyposazenieService : IWyposazenieService
    {
        /*
         * Zrealizowano:
         * 1. Zmianę ilości wyposażenia w sali.
         * 2. Wspólną walidację wyposażenia.
         * 3. Unikalność nazwy wyposażenia.
         * 4. Wyszukiwanie sal po wymaganym wyposażeniu i ilości.
         * 5. Testy przypisywania, zmiany ilości i usuwania wyposażenia.
         * 6. Synchronizację właściwości nawigacyjnych.
         *
         * Odłożono do migracji na EF Core:
         * 7. Automatyczne generowanie kluczy przez bazę danych.
         * 8. Konfigurację relacji i unikalnego indeksu (SalaId, WyposazenieId).
         */
        public const int MaksymalnaDlugoscNazwy = 100;
        public const int MaksymalnaDlugoscOpisu = 500;

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<WyposazenieService> _logger;

        public WyposazenieService(IUnitOfWork unitOfWork, ILogger<WyposazenieService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<WyposazenieService>.Instance;
        }

        public void DodajWyposazenie(Wyposazenie wyposazenie)
        {
            WalidujWyposazenie(wyposazenie);

            _unitOfWork.Wyposazenia.Add(wyposazenie);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Created equipment {EquipmentId}", wyposazenie.Id);
        }

        public void EdytujWyposazenie(Wyposazenie wyposazenie)
        {
            ArgumentNullException.ThrowIfNull(wyposazenie);

            var existing = _unitOfWork.Wyposazenia.GetById(wyposazenie.Id)
                ?? throw new InvalidOperationException("Wyposażenie nie istnieje.");

            WalidujWyposazenie(wyposazenie, wyposazenie.Id);

            existing.Nazwa = wyposazenie.Nazwa.Trim();
            existing.Opis = wyposazenie.Opis.Trim();
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Updated equipment {EquipmentId}", existing.Id);
        }

        public void UsunWyposazenie(int wyposazenieId)
        {
            if (_unitOfWork.Wyposazenia.GetById(wyposazenieId) == null)
                throw new InvalidOperationException("Wyposażenie nie istnieje.");

            if (_unitOfWork.WyposazenieSali.GetAll()
                    .Any(w => w.WyposazenieId == wyposazenieId))
            {
                throw new InvalidOperationException(
                    "Nie można usunąć wyposażenia przypisanego do sal.");
            }

            _unitOfWork.Wyposazenia.Delete(wyposazenieId);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deleted equipment {EquipmentId}", wyposazenieId);
        }

        public Wyposazenie? PobierzWyposazenie(int wyposazenieId)
        {
            return _unitOfWork.Wyposazenia.GetById(wyposazenieId);
        }

        public List<Wyposazenie> PobierzWszystkieWyposazenia()
        {
            return _unitOfWork.Wyposazenia.GetAll();
        }

        public void DodajWyposazenieDoSali(int salaId, int wyposazenieId, int ilosc)
        {
            var sala = _unitOfWork.Sale.GetById(salaId)
                ?? throw new InvalidOperationException("Sala nie istnieje.");
            var wyposazenie = _unitOfWork.Wyposazenia.GetById(wyposazenieId)
                ?? throw new InvalidOperationException("Wyposażenie nie istnieje.");

            WalidujIlosc(ilosc);

            if (_unitOfWork.WyposazenieSali.GetAll().Any(w =>
                    w.SalaId == salaId && w.WyposazenieId == wyposazenieId))
            {
                throw new InvalidOperationException(
                    "Wyposażenie jest już przypisane do tej sali.");
            }

            var przypisanie = new WyposazenieSali
            {
                SalaId = salaId,
                WyposazenieId = wyposazenieId,
                Ilosc = ilosc,
                Sala = sala,
                Wyposazenie = wyposazenie
            };

            _unitOfWork.WyposazenieSali.Add(przypisanie);
            sala.WyposazenieSal.Add(przypisanie);
            wyposazenie.WyposazenieSal.Add(przypisanie);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Assigned equipment {EquipmentId} to room {RoomId} with quantity {Quantity}", wyposazenieId, salaId, ilosc);
        }

        public void ZmienIloscWyposazeniaWSali(
            int salaId, int wyposazenieId, int ilosc)
        {
            WalidujIlosc(ilosc);

            var przypisanie = ZnajdzPrzypisanie(salaId, wyposazenieId);
            przypisanie.ZmienIlosc(ilosc);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Changed equipment {EquipmentId} quantity in room {RoomId} to {Quantity}", wyposazenieId, salaId, ilosc);
        }

        public void UsunWyposazenieZSali(int salaId, int wyposazenieId)
        {
            var przypisanie = ZnajdzPrzypisanie(salaId, wyposazenieId);

            _unitOfWork.WyposazenieSali.Delete(przypisanie.Id);
            przypisanie.Sala?.WyposazenieSal.Remove(przypisanie);
            przypisanie.Wyposazenie?.WyposazenieSal.Remove(przypisanie);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Removed equipment {EquipmentId} from room {RoomId}", wyposazenieId, salaId);
        }

        public List<WyposazenieSali> PobierzWyposazenieSali(int salaId)
        {
            if (_unitOfWork.Sale.GetById(salaId) == null)
                throw new InvalidOperationException("Sala nie istnieje.");

            return _unitOfWork.WyposazenieSali.GetAll()
                .Where(w => w.SalaId == salaId)
                .ToList();
        }

        public List<Sala> ZnajdzSalePoWyposazeniu(
            IReadOnlyDictionary<int, int> wymaganeWyposazenie,
            bool tylkoAktywne = true)
        {
            ArgumentNullException.ThrowIfNull(wymaganeWyposazenie);
            if (wymaganeWyposazenie.Count == 0)
                throw new ArgumentException(
                    "Należy podać co najmniej jedno wymagane wyposażenie.",
                    nameof(wymaganeWyposazenie));

            foreach (var wymaganie in wymaganeWyposazenie)
            {
                if (wymaganie.Key <= 0)
                    throw new ArgumentException("Id wyposażenia musi być większe od zera.", nameof(wymaganeWyposazenie));
                WalidujIlosc(wymaganie.Value);
                if (_unitOfWork.Wyposazenia.GetById(wymaganie.Key) == null)
                    throw new InvalidOperationException(
                        $"Wyposażenie o Id {wymaganie.Key} nie istnieje.");
            }

            var przypisania = _unitOfWork.WyposazenieSali.GetAll();

            return _unitOfWork.Sale.GetAll()
                .Where(s => !tylkoAktywne || s.CzyAktywna)
                .Where(s => wymaganeWyposazenie.All(wymaganie => przypisania.Any(przypisanie =>
                    przypisanie.SalaId == s.Id &&
                    przypisanie.WyposazenieId == wymaganie.Key &&
                    przypisanie.Ilosc >= wymaganie.Value)))
                .OrderBy(s => s.Numer)
                .ToList();
        }

        private void WalidujWyposazenie(
            Wyposazenie wyposazenie,
            int? aktualizowaneId = null)
        {
            ArgumentNullException.ThrowIfNull(wyposazenie);

            if (string.IsNullOrWhiteSpace(wyposazenie.Nazwa))
                throw new ArgumentException(
                    "Nazwa wyposażenia nie może być pusta.", nameof(wyposazenie));
            if (wyposazenie.Nazwa.Trim().Length > MaksymalnaDlugoscNazwy)
                throw new ArgumentException(
                    $"Nazwa wyposażenia nie może przekraczać {MaksymalnaDlugoscNazwy} znaków.",
                    nameof(wyposazenie));
            if (wyposazenie.Opis?.Trim().Length > MaksymalnaDlugoscOpisu)
                throw new ArgumentException(
                    $"Opis wyposażenia nie może przekraczać {MaksymalnaDlugoscOpisu} znaków.",
                    nameof(wyposazenie));

            var nazwa = wyposazenie.Nazwa.Trim();
            if (_unitOfWork.Wyposazenia.GetAll().Any(w =>
                    w.Id != aktualizowaneId &&
                    string.Equals(w.Nazwa.Trim(), nazwa, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Wyposażenie o takiej nazwie już istnieje.");
            }

            wyposazenie.Nazwa = nazwa;
            wyposazenie.Opis = wyposazenie.Opis?.Trim() ?? string.Empty;
        }

        private static void WalidujIlosc(int ilosc)
        {
            if (ilosc <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(ilosc), ilosc, "Ilość musi być większa od zera.");
        }

        private WyposazenieSali ZnajdzPrzypisanie(int salaId, int wyposazenieId)
        {
            if (_unitOfWork.Sale.GetById(salaId) == null)
                throw new InvalidOperationException("Sala nie istnieje.");
            if (_unitOfWork.Wyposazenia.GetById(wyposazenieId) == null)
                throw new InvalidOperationException("Wyposażenie nie istnieje.");

            return _unitOfWork.WyposazenieSali.GetAll()
                .FirstOrDefault(w => w.SalaId == salaId && w.WyposazenieId == wyposazenieId)
                ?? throw new InvalidOperationException(
                    "Wyposażenie nie jest przypisane do sali.");
        }

    }
}
