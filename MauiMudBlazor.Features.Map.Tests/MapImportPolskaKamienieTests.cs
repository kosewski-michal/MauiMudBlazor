using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapImportPolskaKamienieTests
{
    [Fact]
    public async Task ImportPolskaKamienieBundle_SetsPolandAndKnownPlace()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "polska-kamienie", "polska-kamienie.json");
        Assert.True(File.Exists(bundlePath), $"Brak paczki: {bundlePath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-polska-kamienie-{Guid.NewGuid():N}.db");
        try
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={dbPath}")
                .Options;

            await using (var db = new AppDbContext(options))
                await db.Database.EnsureCreatedAsync();

            var factory = new TestDbContextFactory(options);
            var importService = new MapImportService(
                new MapPlaceRepository(factory),
                new MapTripRepository(factory));

            var result = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);

            Assert.True(result.Success, result.ErrorMessage ?? "Import failed");
            Assert.InRange(result.PlacesImported, 28, 32);
            Assert.Equal(3, result.TripsImported);
            Assert.Equal(0, result.PlacesSkipped);
            Assert.Equal(0, result.TripsSkipped);

            await using var verifyDb = new AppDbContext(options);
            var ploczki = await verifyDb.MapPlaces
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ExternalSlug == "ploczki-gorne" && !p.IsRemoved);
            Assert.NotNull(ploczki);
            Assert.Equal("Polska", ploczki.Country);
            Assert.Equal("Dolny Śląsk", ploczki.Region);
            Assert.Equal(9.4, ploczki.Rating);

            var jantar = await verifyDb.MapPlaces
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ExternalSlug == "jantar" && !p.IsRemoved);
            Assert.NotNull(jantar);
            Assert.Equal("Polska", jantar.Country);
            Assert.Equal("Pomorze", jantar.Region);

            var basePlace = await verifyDb.MapPlaces
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IsBase && !p.IsRemoved);
            Assert.NotNull(basePlace);
            Assert.Equal("baza", basePlace.ExternalSlug);
            Assert.Equal("Polska", basePlace.Country);

            var trip = await verifyDb.MapTrips
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.ExternalSlug == "agaty-kaczawskie" && !t.IsRemoved);
            Assert.NotNull(trip);
            Assert.Equal("Polska", trip.Country);
            Assert.Equal("Dolny Śląsk", trip.Region);

            var amberTrip = await verifyDb.MapTrips
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.ExternalSlug == "bursztyn-mierzeja" && !t.IsRemoved);
            Assert.NotNull(amberTrip);
            Assert.Equal("Polska", amberTrip.Country);
            Assert.Equal("Pomorze", amberTrip.Region);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
        }
    }

    private static string FindRepoRoot()
    {
        var dir = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (Directory.Exists(Path.Combine(dir, "map-import", "polska-kamienie")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        throw new InvalidOperationException("Nie znaleziono katalogu map-import/polska-kamienie w drzewie repo.");
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
