using AuditoriumHub.Wpf.MVVM;
using AuditoriumHub.Wpf.Services;
using AuditoriumHub.DataModel.Entities.Users;

namespace AuditoriumHub.Wpf.ViewModels;

public sealed class LoginViewModel : ObservableObject
{
    private readonly IAuthenticationService _authenticationService;
    private string _email = "anna.kowalska@auditoriumhub.pl";
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;

    public LoginViewModel(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public Uzytkownik? TryLogin()
    {
        var user = _authenticationService.Authenticate(Email, Password);
        ErrorMessage = user is null
            ? "Nieprawidłowy e-mail lub hasło."
            : string.Empty;
        return user;
    }
}
