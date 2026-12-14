using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.ServiceAbstractions.Repositories;
using AuditoriumHub.ServiceAbstractions.Services;
using AuditoriumHub.DataModel.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuditoriumHub.Services.Memory.Services
{
    public class SalaService : ISalaService
    {
        public const int MaksymalnaDlugoscNumeru = 20;

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SalaService> _logger;

        public SalaService(IUnitOfWork unitOfWork, ILogger<SalaService>? logger = null)
        {
            _unitOfWork = unitOfWork;
            _logger = logger ?? NullLogger<SalaService>.Instance;
        }

        public void DodajSale(Sala sala)
        {
            WalidujSale(sala);

            var budynek = _unitOfWork.Budynki.GetById(sala.BudynekId)!;
            PowiazZBudynkiem(sala, budynek);

            _unitOfWork.Sale.Add(sala);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Created room {RoomId} in building {BuildingId}", sala.Id, sala.BudynekId);
        }

        public void EdytujSale(Sala sala)
        {
            ArgumentNullException.ThrowIfNull(sala, nameof(sala));

            var existing = _unitOfWork.Sale.GetById(sala.Id);
            if (existing == null)
                throw new InvalidOperationException($"Sala o Id {sala.Id} nie istnieje.");

            var aktywneRezerwacje = MaAktywneRezerwacje(sala.Id);
            if (aktywneRezerwacje &&
                (existing.BudynekId != sala.BudynekId ||
                 existing.CzyAktywna != sala.CzyAktywna ||
                 sala.Pojemnosc < existing.Pojemnosc))
            {
                throw new InvalidOperationException(
                    "Nie można zmienić budynku, statusu ani zmniejszyć pojemności sali z aktywnymi rezerwacjami.");
            }

            WalidujSale(sala, sala.Id);

            var staryBudynek = _unitOfWork.Budynki.GetById(existing.BudynekId);
            var nowyBudynek = _unitOfWork.Budynki.GetById(sala.BudynekId)!;

            if (staryBudynek != null && staryBudynek.Id != nowyBudynek.Id)
                staryBudynek.Sale.Remove(existing);

            existing.Numer = sala.Numer.Trim();
            existing.Pojemnosc = sala.Pojemnosc;
            existing.CzyAktywna = sala.CzyAktywna;
            existing.BudynekId = sala.BudynekId;
            PowiazZBudynkiem(existing, nowyBudynek);

            _unitOfWork.SaveChanges();
            _logger.LogInformation("Updated room {RoomId}", existing.Id);
        }

        public void UsunSale(int salaId)
        {
            var sala = _unitOfWork.Sale.GetById(salaId);
            if (sala == null)
                throw new InvalidOperationException($"Sala o Id {salaId} nie istnieje.");

            var rezerwacje = _unitOfWork.Rezerwacje.GetAll()
                .Where(r => r.SalaId == salaId)
                .ToList();

            if (rezerwacje.Any())
                throw new InvalidOperationException(
                    "Nie można usunąć sali posiadającej rezerwacje, także anulowane.");

            var rezerwacjaIds = rezerwacje.Select(r => r.Id)
                .Concat(sala.Rezerwacje.Select(r => r.Id))
                .ToHashSet();
            if (_unitOfWork.HistoriaRezerwacji.GetAll()
                    .Any(h => rezerwacjaIds.Contains(h.RezerwacjaId)))
            {
                throw new InvalidOperationException(
                    "Nie można usunąć sali posiadającej historię rezerwacji.");
            }

            if (_unitOfWork.WyposazenieSali.GetAll().Any(w => w.SalaId == salaId))
                throw new InvalidOperationException(
                    "Nie można usunąć sali z przypisanym wyposażeniem.");

            _unitOfWork.Sale.Delete(salaId);
            var budynek = _unitOfWork.Budynki.GetById(sala.BudynekId);
            budynek?.Sale.Remove(sala);
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deleted room {RoomId}", salaId);
        }

        public void DezaktywujSale(int salaId)
        {
            var sala = PobierzSaleLubWyjatek(salaId);
            sala.CzyAktywna = false;
            _unitOfWork.SaveChanges();
            _logger.LogInformation("Deactivated room {RoomId}", salaId);
        }

        public Sala? PobierzSale(int salaId)
        {
            return _unitOfWork.Sale.GetById(salaId);
        }

        public List<Sala> PobierzWszystkieSale()
        {
            return _unitOfWork.Sale.GetAll();
        }

        public List<Sala> ZnajdzSale(
            string? numer = null,
            int? budynekId = null,
            int? minimalnaPojemnosc = null,
            bool? tylkoAktywne = null)
        {
            if (budynekId.HasValue && _unitOfWork.Budynki.GetById(budynekId.Value) == null)
                throw new InvalidOperationException("Budynek o podanym ID nie istnieje.");

            if (minimalnaPojemnosc is <= 0)
                throw new ArgumentException("Minimalna pojemność musi być większa od zera.", nameof(minimalnaPojemnosc));

            var wynik = _unitOfWork.Sale.GetAll().AsEnumerable();
            if (!string.IsNullOrWhiteSpace(numer))
            {
                var szukanyNumer = numer.Trim();
                wynik = wynik.Where(s => s.Numer.Contains(szukanyNumer, StringComparison.OrdinalIgnoreCase));
            }

            if (budynekId.HasValue)
                wynik = wynik.Where(s => s.BudynekId == budynekId.Value);
            if (minimalnaPojemnosc.HasValue)
                wynik = wynik.Where(s => s.Pojemnosc >= minimalnaPojemnosc.Value);
            if (tylkoAktywne.HasValue)
                wynik = wynik.Where(s => s.CzyAktywna == tylkoAktywne.Value);

            return wynik.OrderBy(s => s.Numer).ToList();
        }

        public List<Sala> ZnajdzWolneSale(
            DateTime od,
            DateTime doDaty,
            int pojemnosc,
            int? budynekId = null,
            IReadOnlyDictionary<int, int>? wymaganeWyposazenie = null)
        {
            if (od >= doDaty)
                throw new ArgumentException("Data początkowa musi być wcześniejsza niż data końcowa.");
            if (pojemnosc <= 0)
                throw new ArgumentException("Pojemność sali musi być większa od zera.", nameof(pojemnosc));
            if (budynekId.HasValue && _unitOfWork.Budynki.GetById(budynekId.Value) == null)
                throw new InvalidOperationException("Budynek o podanym ID nie istnieje.");

            var wymagania = wymaganeWyposazenie ?? new Dictionary<int, int>();
            if (wymagania.Any(w => w.Key <= 0 || w.Value <= 0))
                throw new ArgumentException("Id wyposażenia i wymagane ilości muszą być większe od zera.", nameof(wymaganeWyposazenie));

            var rezerwacje = _unitOfWork.Rezerwacje.GetAll();
            var przypisania = _unitOfWork.WyposazenieSali.GetAll();

            return _unitOfWork.Sale.GetAll()
                .Where(s => s.CzyAktywna)
                .Where(s => !budynekId.HasValue || s.BudynekId == budynekId.Value)
                .Where(s => s.Pojemnosc >= pojemnosc)
                .Where(s => !rezerwacje.Any(r =>
                    r.SalaId == s.Id &&
                    r.Status == StatusRezerwacji.Aktywna &&
                    od < r.DataDo && r.DataOd < doDaty))
                .Where(s => wymagania.All(wymaganie => przypisania.Any(w =>
                    w.SalaId == s.Id &&
                    w.WyposazenieId == wymaganie.Key &&
                    w.Ilosc >= wymaganie.Value)))
                .OrderBy(s => s.Numer)
                .ToList();
        }

        private void WalidujSale(Sala sala, int? aktualizowaneId = null)
        {
            ArgumentNullException.ThrowIfNull(sala, nameof(sala));

            if (_unitOfWork.Budynki.GetById(sala.BudynekId) == null)
                throw new InvalidOperationException("Budynek o podanym ID nie istnieje.");
            if (string.IsNullOrWhiteSpace(sala.Numer))
                throw new ArgumentException("Numer sali nie może być pusty.", nameof(sala));

            var numer = sala.Numer.Trim();
            if (numer.Length > MaksymalnaDlugoscNumeru)
                throw new ArgumentException(
                    $"Numer sali nie może przekraczać {MaksymalnaDlugoscNumeru} znaków.", nameof(sala));
            if (sala.Pojemnosc <= 0)
                throw new ArgumentException("Pojemność sali musi być większa od zera.", nameof(sala));

            if (_unitOfWork.Sale.GetAll().Any(s =>
                    s.Id != aktualizowaneId &&
                    s.BudynekId == sala.BudynekId &&
                    string.Equals(s.Numer.Trim(), numer, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException(
                    "Sala o takim numerze już istnieje w tym budynku.");
            }

            sala.Numer = numer;
        }

        private bool MaAktywneRezerwacje(int salaId)
        {
            return _unitOfWork.Rezerwacje.GetAll().Any(r =>
                r.SalaId == salaId && r.Status == StatusRezerwacji.Aktywna);
        }

        private Sala PobierzSaleLubWyjatek(int salaId)
        {
            return _unitOfWork.Sale.GetById(salaId)
                ?? throw new InvalidOperationException($"Sala o Id {salaId} nie istnieje.");
        }

        private static void PowiazZBudynkiem(Sala sala, Budynek budynek)
        {
            sala.BudynekId = budynek.Id;
            sala.Budynek = budynek;
            if (!budynek.Sale.Contains(sala))
                budynek.Sale.Add(sala);
        }
    }
}
