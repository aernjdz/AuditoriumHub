using AuditoriumHub.DataModel.Entities.Users;

namespace AuditoriumHub.Wpf.Services;

public interface IAuthenticationService
{
    Uzytkownik? Authenticate(string email, string password);
}
