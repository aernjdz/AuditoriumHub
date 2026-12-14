using System;
using System.IO;
using System.Windows;
using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.UnitOfWork;
using AuditoriumHub.DataModel.Entities;
using AuditoriumHub.DataModel.Entities.Users;
using AuditoriumHub.DataModel.Security;
using AuditoriumHub.Services.Memory.Services;
using AuditoriumHub.Wpf.Services;
using AuditoriumHub.Wpf.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

namespace AuditoriumHub.Wpf;

public partial class App : Application
{
    private ILoggerFactory? _loggerFactory;
    private AppDbContext? _context;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        Directory.CreateDirectory(logDirectory);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(Path.Combine(logDirectory, "auditoriumhub-.log"), rollingInterval: RollingInterval.Day)
            .CreateLogger();

        _loggerFactory = LoggerFactory.Create(builder => builder.AddSerilog(Log.Logger, dispose: false));

        try
        {
            var connectionString = Environment.GetEnvironmentVariable("AUDITORIUMHUB_CONNECTION_STRING")
                ?? "Server=(localdb)\\MSSQLLocalDB;Database=AuditoriumHub;Trusted_Connection=True;TrustServerCertificate=True";
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            if (!_context.Uzytkownicy.Any())
            {
                _context.Uzytkownicy.Add(new Administrator
                {
                    Imie = "Anna",
                    Nazwisko = "Kowalska",
                    Email = "anna.kowalska@auditoriumhub.pl",
                    PasswordHash = PasswordHasher.Hash("Admin123!"),
                    CzyAktywny = true
                });
                _context.SaveChanges();
            }

            if (!_context.Budynki.Any())
            {
                var building = new Budynek { Nazwa = "Budynek Główny", Adres = "ul. Akademicka 1" };
                _context.Budynki.Add(building);
                _context.SaveChanges();
                _context.Sale.Add(new Sala
                {
                    Numer = "A-101",
                    Pojemnosc = 120,
                    BudynekId = building.Id,
                    CzyAktywna = true
                });
                _context.SaveChanges();
            }

            var unitOfWork = new UnitOfWorkDbContext(
                _context,
                _loggerFactory.CreateLogger<UnitOfWorkDbContext>());

            var budynekService = new BudynekService(unitOfWork, _loggerFactory.CreateLogger<BudynekService>());
            var salaService = new SalaService(unitOfWork, _loggerFactory.CreateLogger<SalaService>());
            var uzytkownikService = new UzytkownikService(unitOfWork, _loggerFactory.CreateLogger<UzytkownikService>());
            var rezerwacjaService = new RezerwacjaService(unitOfWork, _loggerFactory.CreateLogger<RezerwacjaService>());

            IAuthenticationService authenticationService = new AuthenticationService(uzytkownikService);
            var login = new LoginWindow(new LoginViewModel(authenticationService));
            if (login.ShowDialog() != true || login.AuthenticatedUser is null)
            {
                Shutdown();
                return;
            }

            var mainViewModel = new MainViewModel(
                login.AuthenticatedUser,
                budynekService,
                salaService,
                uzytkownikService,
                rezerwacjaService);

            var window = new MainWindow(mainViewModel);
            MainWindow = window;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            window.Show();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Nie udało się uruchomić aplikacji:\n{exception.Message}",
                "AuditoriumHub",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _context?.Dispose();
        _loggerFactory?.Dispose();
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
