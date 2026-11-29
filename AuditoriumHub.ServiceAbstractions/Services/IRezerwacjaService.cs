using AuditoriumHub.DataModel.Entities;


namespace AuditoriumHub.ServiceAbstractions.Services
{
    public interface IRezerwacjaService
    {
        void UtworzRezerwacje(
            Rezerwacja rezerwacja,
            int? wykonujacyUzytkownikId = null);
        void EdytujRezerwacje(
            Rezerwacja rezerwacja,
            int? wykonujacyUzytkownikId = null);
        void AnulujRezerwacje(
            int rezerwacjaId,
            int? wykonujacyUzytkownikId = null);

        Rezerwacja? PobierzRezerwacje(int rezerwacjaId);
        List<Rezerwacja> PobierzWszystkieRezerwacje();

        bool SprawdzKonflikt(
            int salaId,
            DateTime od,
            DateTime doDaty);

    }
}
