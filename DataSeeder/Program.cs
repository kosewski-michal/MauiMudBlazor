using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;

namespace DataSeeder;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("=== DataSeeder - Program do zasilenia bazy danych ===\n");

        var config = LoadConfiguration(args);
        config.Validate();

        var dbPath = ResolveDatabasePath(config.DatabasePath);
        Console.WriteLine($"Database path: {dbPath}\n");

        // Set up dependency injection
        var services = new ServiceCollection();
        ConfigureServices(services, dbPath);
        
        using var serviceProvider = services.BuildServiceProvider();

        if (config.IsSampleMode)
        {
            Console.WriteLine("Mode: sample (current month)\n");
            var sample = new CurrentMonthSeed(serviceProvider);
            await sample.SeedAsync(config.ClearExisting);
        }
        else
        {
            Console.WriteLine("Mode: random (bulk generator)\n");
            var seeder = new DataSeederServiceWithRepositories(config, serviceProvider);
            await seeder.SeedAsync();
        }

        Console.WriteLine("\nDone.");
    }

    private static void ConfigureServices(IServiceCollection services, string dbPath)
    {
        // Add logging
        services.AddLogging(builder => 
        {
            builder.AddConsole();
            // Configure logging to suppress EF Core SQL logs
            builder.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Error);
            builder.AddFilter("Microsoft.EntityFrameworkCore.Query", LogLevel.Error);
            builder.AddFilter("Microsoft.EntityFrameworkCore.Infrastructure", LogLevel.Error);
            builder.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Error);
        });
        
        // Add DbContext with SQLite
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));
        
        // Add repositories
        services.AddScoped<ICalendarEventRepository, CalendarEventRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<ITodoRepository, TodoRepository>();
    }

    private static SeedConfiguration LoadConfiguration(string[] args)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", true, true)
            .AddCommandLine(args);

        var configuration = builder.Build();

        var config = new SeedConfiguration();
        configuration.Bind(config);

        return config;
    }

    private static string ResolveDatabasePath(string databasePath)
    {
        if (databasePath.Equals("auto", StringComparison.OrdinalIgnoreCase))
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            var mauiDbPath = FindMauiAppDbInLocalAppData(localAppData)
                           ?? Path.Combine(localAppData, CurrentApplicationId, "Data", "app.db");

            Directory.CreateDirectory(Path.GetDirectoryName(mauiDbPath)!);
            Console.WriteLine($"Using MAUI-compatible database path: {mauiDbPath}");
            return mauiDbPath;
        }

        if (Path.IsPathRooted(databasePath))
        {
            Console.WriteLine($"Using custom database path: {databasePath}");
            Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
            return databasePath;
        }

        var relativeDb = Path.Combine(Directory.GetCurrentDirectory(), databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(relativeDb)!);
        Console.WriteLine($"Using relative database path: {relativeDb}");
        return relativeDb;
    }

    private const string CurrentApplicationId = "com.kosewskim.misjaogarnijzycie";

    private static readonly string[] ApplicationIdSearchOrder =
    [
        CurrentApplicationId,
        "com.kosewski.misjaogarnijzycie",
        "com.companyname.mauimudblazor",
    ];

    private static string? FindMauiAppDbInLocalAppData(string localAppData)
    {
        foreach (var applicationId in ApplicationIdSearchOrder)
        {
            foreach (var dir in EnumerateDirectoriesSafe(localAppData, applicationId))
            {
                var candidate = Path.Combine(dir, "Data", "app.db");
                if (File.Exists(candidate))
                    return candidate;
            }
        }

        return null;
    }

    private static IEnumerable<string> EnumerateDirectoriesSafe(string root, string searchPattern)
    {
        var dirs = new Stack<string>();
        dirs.Push(root);

        while (dirs.Count > 0)
        {
            var current = dirs.Pop();
            string[] children;
            try
            {
                children = Directory.GetDirectories(current);
            }
            catch
            {
                continue;
            }

            foreach (var child in children)
            {
                if (string.Equals(Path.GetFileName(child), searchPattern, StringComparison.OrdinalIgnoreCase))
                    yield return child;

                dirs.Push(child);
            }
        }
    }
}
