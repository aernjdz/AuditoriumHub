using AuditoriumHub.DataModel.Entities.Users;
namespace AuditoriumHub.ServiceAbstractions.Services
{
    public interface IUzytkownikService
    {
        void EdytujUzytkownika(Uzytkownik uzytkownik);
        void UsunUzytkownika(int id);
        void DezaktywujUzytkownika(int id);
        void AktywujUzytkownika(int id);
        void ZmienRole(int id, string rola);

        Uzytkownik? PobierzUzytkownika(int id);
        List<Uzytkownik> PobierzWszystkichUzytkownikow();

        List<Uzytkownik> ZnajdzPoNazwisku(string nazwisko);
        List<Uzytkownik> ZnajdzUzytkownikow(
            string? imie = null,
            string? nazwisko = null,
            string? email = null,
            int? id = null,
            string? rola = null,
            bool? tylkoAktywni = null);
    }
}
