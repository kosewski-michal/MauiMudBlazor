using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapExportServiceTests
{
    [Fact]
    public async Task Export_AfterImport_WritesExpectedFiles_AndRoundTrips()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "majorka", "majorka-pelna.json");
        Assert.True(File.Exists(bundlePath), $"Brak paczki: {bundlePath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-export-test-{Guid.NewGuid():N}.db");
        var exportDir = Path.Combine(Path.GetTempPath(), $"map-export-out-{Guid.NewGuid():N}");
        try
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={dbPath}")
                .Options;

            await using (var db = new AppDbContext(options))
                await db.Database.EnsureCreatedAsync();

            var factory = new TestDbContextFactory(options);
            var placeRepo = new MapPlaceRepository(factory);
            var tripRepo = new MapTripRepository(factory);
            var importService = new MapImportService(placeRepo, tripRepo);
            var exportService = new MapExportService(placeRepo, tripRepo);

            var imported = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(imported.Success, imported.ErrorMessage);

            var exported = await exportService.ExportToDirectoryAsync(exportDir);
            Assert.True(exported.Success, exported.ErrorMessage);
            Assert.True(exported.PlacesExported > 0);
            Assert.True(exported.TripsExported > 0);
            Assert.True(File.Exists(Path.Combine(exportDir, "miejsca.json")));
            Assert.True(File.Exists(Path.Combine(exportDir, "muzea.json")));
            Assert.True(File.Exists(Path.Combine(exportDir, "zamki.json")));
            Assert.True(File.Exists(Path.Combine(exportDir, "wycieczki.json")));

            var db2Path = Path.Combine(Path.GetTempPath(), $"map-export-rt-{Guid.NewGuid():N}.db");
            try
            {
                var options2 = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite($"Data Source={db2Path}")
                    .Options;
                await using (var db2 = new AppDbContext(options2))
                    await db2.Database.EnsureCreatedAsync();

                var factory2 = new TestDbContextFactory(options2);
                var import2 = new MapImportService(new MapPlaceRepository(factory2), new MapTripRepository(factory2));
                var second = await import2.ImportFromMiejscaJsonPathAsync(Path.Combine(exportDir, "miejsca.json"));
                Assert.True(second.Success, second.ErrorMessage);
                Assert.True(second.PlacesImported > 0);
            }
            finally
            {
                SqliteConnection.ClearAllPools();
                if (File.Exists(db2Path))
                    File.Delete(db2Path);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
            if (Directory.Exists(exportDir))
                Directory.Delete(exportDir, recursive: true);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "map-import", "majorka", "majorka-pelna.json")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        throw new InvalidOperationException("Nie znaleziono map-import/majorka/majorka-pelna.json w drzewie repo.");
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
