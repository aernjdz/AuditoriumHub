using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.ServiceAbstractions.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class BudynekService : IBudynekService
    {
        public const int MaksymalnaDlugoscNazwy = 100;
        public const int MaksymalnaDlugoscAdresu = 250;

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BudynekService> _logger;

        public BudynekService(IUnitOfWork unitOfWork, ILogger<BudynekService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<BudynekService>.Instance;
        }

        public void DodajBudynek(Budynek budynek)
        {
            WalidujBudynek(budynek);

            _unitOfWork.Budynki.Add(budynek);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Created building {BuildingId}", budynek.Id);
        }

        public void EdytujBudynek(Budynek budynek)
        {
            ArgumentNullException.ThrowIfNull(budynek);

            var existing = _unitOfWork.Budynki.GetById(budynek.Id);

            if (existing == null)
                throw new InvalidOperationException(
                    $"Budynek o Id {budynek.Id} nie istnieje.");

            WalidujBudynek(budynek, budynek.Id);

            existing.Nazwa = budynek.Nazwa.Trim();
            existing.Adres = budynek.Adres.Trim();

            _unitOfWork.SaveChanges();
            _logger.LogInformation("Updated building {BuildingId}", existing.Id);
        }

        public void UsunBudynek(int budynekId)
        {
            var existing = _unitOfWork.Budynki.GetById(budynekId);

            if (existing == null)
                throw new InvalidOperationException(
                    $"Budynek o Id {budynekId} nie istnieje.");

            bool maSale = _unitOfWork.Sale.GetAll()
                .Any(s => s.BudynekId == budynekId);

            if (maSale)
                throw new InvalidOperationException(
                    "Nie można usunąć budynku, ponieważ posiada sale.");

            _unitOfWork.Budynki.Delete(budynekId);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deleted building {BuildingId}", budynekId);
        }

        public Budynek? PobierzBudynek(int budynekId)
        {
            return _unitOfWork.Budynki.GetById(budynekId);
        }

        public List<Budynek> PobierzWszystkieBudynki()
        {
            return _unitOfWork.Budynki.GetAll().OrderBy(b => b.Nazwa).ToList(); 
        }

        public List<Budynek> ZnajdzBudynki(string? fraza)
        {
            if (string.IsNullOrWhiteSpace(fraza))
                return PobierzWszystkieBudynki();

            var szukanaFraza = fraza.Trim();

            return _unitOfWork.Budynki.GetAll()
                .Where(b => b.Nazwa.Contains(szukanaFraza, StringComparison.OrdinalIgnoreCase)
                    || b.Adres.Contains(szukanaFraza, StringComparison.OrdinalIgnoreCase))
                .OrderBy(b => b.Nazwa)
                .ToList();
        }

        public List<Sala> PobierzSaleBudynku(int budynekId)
        {
            if (_unitOfWork.Budynki.GetById(budynekId) == null)
                throw new InvalidOperationException(
                    $"Budynek o Id {budynekId} nie istnieje.");

            return _unitOfWork.Sale.GetAll()
                .Where(s => s.BudynekId == budynekId)
                .OrderBy(s => s.Numer)
                .ToList();
        }

        private void WalidujBudynek(Budynek budynek, int? aktualizowanyId = null)
        {
            ArgumentNullException.ThrowIfNull(budynek);

            if (string.IsNullOrWhiteSpace(budynek.Nazwa))
                throw new ArgumentException("Nazwa budynku nie może być pusta.", nameof(budynek));

            if (budynek.Nazwa.Trim().Length > MaksymalnaDlugoscNazwy)
                throw new ArgumentException(
                    $"Nazwa budynku nie może przekraczać {MaksymalnaDlugoscNazwy} znaków.",
                    nameof(budynek));

            if (string.IsNullOrWhiteSpace(budynek.Adres))
                throw new ArgumentException("Adres budynku nie może być pusty.", nameof(budynek));

            if (budynek.Adres.Trim().Length > MaksymalnaDlugoscAdresu)
                throw new ArgumentException(
                    $"Adres budynku nie może przekraczać {MaksymalnaDlugoscAdresu} znaków.",
                    nameof(budynek));

            var nazwa = budynek.Nazwa.Trim();
            var duplikat = _unitOfWork.Budynki.GetAll()
                .Any(b => b.Id != aktualizowanyId
                    && string.Equals(b.Nazwa.Trim(), nazwa, StringComparison.OrdinalIgnoreCase));

            if (duplikat)
                throw new InvalidOperationException(
                    $"Budynek o nazwie \"{nazwa}\" już istnieje.");

            budynek.Nazwa = nazwa;
            budynek.Adres = budynek.Adres.Trim();
        }

    }
}

/*
 * TODO: BudynekService - przyszłe usprawnienia
 *
 * Zrealizowano:
 * 1. Wspólną walidację nazwy i adresu budynku.
 * 2. Sprawdzanie unikalności nazwy budynku.
 * 3. Walidację długości nazwy i adresu.
 * 4. Wyszukiwanie budynków po nazwie i adresie.
 * 5. Ochronę usuwania budynku posiadającego sale.
 *
 * Do realizacji przy przejściu na model relacyjny:
 * 6. Zapewnienie spójności relacji Budynek-Sala.
 * 7. Przy przejściu na EF Core skonfigurować
 *    klucze obce i ograniczenie usuwania (DeleteBehavior.Restrict).
 * 8. Obecna aktualizacja modyfikuje istniejącą referencję, co jest bezpieczne
 *    dla RepositoryMemory. Dla EF Core należy użyć śledzenia zmian i transakcji.
 */
