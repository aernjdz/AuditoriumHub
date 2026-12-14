using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Security;
using AuditoriumHub.ServiceAbstractions.Services;

namespace AuditoriumHub.Wpf.Services;

public sealed class AuthenticationService(IUzytkownikService userService) : IAuthenticationService
{
    public Uzytkownik? Authenticate(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        var user = userService.PobierzWszystkichUzytkownikow()
            .FirstOrDefault(item => item.CzyAktywny
                && string.Equals(item.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));

        return user is not null && PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }
}
