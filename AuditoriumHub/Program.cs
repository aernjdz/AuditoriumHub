using AuditoriumHub;
using AuditoriumHub.DataAccess.Memory.Context;
using AuditoriumHub.DataAccess.Memory.UnitOfWork;
using AuditoriumHub.Seed;
using AuditoriumHub.Services.Memory.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

var logDirectory = SerilogConfig.Configure();
var loggerFactory = LoggerFactory.Create(builder =>
    builder.AddSerilog(Log.Logger, dispose: false));
var appLogger = loggerFactory.CreateLogger("AuditoriumHub");

try
{
    appLogger.LogInformation("Application starting");
    appLogger.LogInformation("Log files are being written to {LogDirectory}", logDirectory);

    var connectionString = Environment.GetEnvironmentVariable("AUDITORIUMHUB_CONNECTION_STRING")
        ?? "Server=(localdb)\\MSSQLLocalDB;Database=AuditoriumHub;Trusted_Connection=True;TrustServerCertificate=True";
    var options = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer(connectionString)
        .Options;

    using var context = new AppDbContext(options);
    Seeder.Seed(context, loggerFactory.CreateLogger("AuditoriumHub.Seed"));

    var unitOfWork = new UnitOfWorkDbContext(
        context,
        loggerFactory.CreateLogger<UnitOfWorkDbContext>());
    var budynekService = new BudynekService(unitOfWork, loggerFactory.CreateLogger<BudynekService>());
    var salaService = new SalaService(unitOfWork, loggerFactory.CreateLogger<SalaService>());
    var uzytkownikService = new UzytkownikService(unitOfWork, loggerFactory.CreateLogger<UzytkownikService>());
    var rezerwacjaService = new RezerwacjaService(unitOfWork, loggerFactory.CreateLogger<RezerwacjaService>());
    var harmonogramService = new HarmonogramService(unitOfWork, loggerFactory.CreateLogger<HarmonogramService>());
    var wyposazenieService = new WyposazenieService(unitOfWork, loggerFactory.CreateLogger<WyposazenieService>());

    var consoleInterface = new ConsoleInterface(
        budynekService,
        salaService,
        uzytkownikService,
        rezerwacjaService,
        harmonogramService,
        wyposazenieService,
        loggerFactory.CreateLogger<ConsoleInterface>());

    appLogger.LogInformation("Application initialized; starting console interface");
    consoleInterface.Run();
    appLogger.LogInformation("Application stopped");
}
catch (Exception exception)
{
    appLogger.LogCritical(exception, "Application terminated because of an unhandled error");
    throw;
}
finally
{
    loggerFactory.Dispose();
    Log.CloseAndFlush();
}
