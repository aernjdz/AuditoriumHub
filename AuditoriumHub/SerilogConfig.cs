using Serilog;
using Serilog.Events;

namespace AuditoriumHub;

public static class SerilogConfig
{
    public static string Configure()
    {
        var configuredDirectory = Environment.GetEnvironmentVariable("AUDITORIUMHUB_LOG_DIRECTORY");
        var logDirectory = string.IsNullOrWhiteSpace(configuredDirectory)
            ? FindProjectDirectory() ?? AppContext.BaseDirectory
            : configuredDirectory;
        logDirectory = Path.GetFullPath(Path.Combine(logDirectory, "logs"));
        Directory.CreateDirectory(logDirectory);

        Serilog.Debugging.SelfLog.Enable(message => Console.Error.WriteLine($"Serilog: {message}"));

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                path: Path.Combine(logDirectory, "auditoriumhub-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                rollOnFileSizeLimit: true,
                fileSizeLimitBytes: 10_000_000)
            .CreateLogger();

        return logDirectory;
    }

    private static string? FindProjectDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory);
             directory != null;
             directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AuditoriumHub.csproj")))
                return directory.FullName;
        }

        return null;
    }
}
