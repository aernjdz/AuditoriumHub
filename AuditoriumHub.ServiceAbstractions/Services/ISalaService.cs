using AuditoriumHub.DataModel.Entities;

namespace AuditoriumHub.ServiceAbstractions.Services
{
    public interface ISalaService
    {
        void DodajSale(Sala sala);
        void EdytujSale(Sala sala);
        void UsunSale(int salaId);
        void DezaktywujSale(int salaId);

        Sala? PobierzSale(int salaId);
        List<Sala> PobierzWszystkieSale();

        List<Sala> ZnajdzWolneSale(
            DateTime od,
            DateTime doDaty,
            int pojemnosc,
            int? budynekId = null,
            IReadOnlyDictionary<int, int>? wymaganeWyposazenie = null);
        
        List<Sala> ZnajdzSale(
            string? numer = null,
            int? budynekId = null,
            int? minimalnaPojemnosc = null,
            bool? tylkoAktywne = null);
    }
}
