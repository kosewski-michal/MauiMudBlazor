using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MauiMudBlazor.Data.Db;

public sealed class AppDbInitializer(IServiceProvider serviceProvider)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _initialized;

    /// <summary>
    ///     Applies pending EF migrations so the SQLite schema stays in sync (<c>__EFMigrationsHistory</c>).
    /// </summary>
    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized)
            return;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_initialized)
                return;

            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            // Log database connection info
            var connectionString = db.Database.GetConnectionString();
            Console.WriteLine("=== Database Migration Info ===");
            Console.WriteLine($"Connection string: {connectionString}");
            Console.WriteLine($"Database provider: {db.Database.ProviderName}");
            Console.WriteLine("Applying migrations...");
            
            await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
            await TagCategorySchemaEnsurer.EnsureAsync(db, cancellationToken).ConfigureAwait(false);

            Console.WriteLine("Migrations completed successfully!");
            Console.WriteLine("==============================\n");

            _initialized = true;
        }
        finally
        {
            _gate.Release();
        }
    }
}
