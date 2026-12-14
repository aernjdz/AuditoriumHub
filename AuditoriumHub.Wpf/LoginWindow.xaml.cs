using System.Windows;
using System.Windows.Controls;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.Wpf.ViewModels;

namespace AuditoriumHub.Wpf;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public Uzytkownik? AuthenticatedUser { get; private set; }

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        _viewModel.Password = ((PasswordBox)sender).Password;
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        AuthenticatedUser = _viewModel.TryLogin();
        if (AuthenticatedUser is not null)
        {
            DialogResult = true;
            Close();
        }
    }
}
