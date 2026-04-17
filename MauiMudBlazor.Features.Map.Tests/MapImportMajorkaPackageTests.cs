using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapImportMajorkaPackageTests
{
    [Fact]
    public async Task ImportFromRepoPackage_SucceedsWithExpectedCounts()
    {
        var repoRoot = FindRepoRoot();
        var miejscaPath = Path.Combine(repoRoot, "map-import", "majorka", "miejsca.json");
        Assert.True(File.Exists(miejscaPath), $"Brak paczki importu: {miejscaPath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-import-test-{Guid.NewGuid():N}.db");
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

            var result = await importService.ImportFromMiejscaJsonPathAsync(miejscaPath);

            Assert.True(result.Success, result.ErrorMessage ?? "Import failed");
            Assert.InRange(result.PlacesImported, 90, 105);
            Assert.Equal(6, result.TripsImported);

            await using (var verifyDb = new AppDbContext(options))
            {
                var basePlace = await verifyDb.MapPlaces.FirstOrDefaultAsync(p => p.IsBase && !p.IsRemoved);
                Assert.NotNull(basePlace);
                Assert.Equal("baza", basePlace.ExternalSlug);

                var calaMarcal = await verifyDb.MapPlaces
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ExternalSlug == "cala-marcal" && !p.IsRemoved);
                Assert.NotNull(calaMarcal);
                Assert.Equal("Plaża", calaMarcal.PlaceType);
                Assert.Equal(7.2, calaMarcal.Rating);
                Assert.Equal("Hiszpania", calaMarcal.Country);
                Assert.Equal("Majorka", calaMarcal.Region);
                Assert.Contains("priorytet:opcjonalnie", calaMarcal.TagsJson);
            }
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
            if (Directory.Exists(Path.Combine(dir, "map-import", "majorka")))
                return dir;
            dir = Directory.GetParent(dir)?.FullName ?? string.Empty;
        }

        throw new InvalidOperationException("Nie znaleziono katalogu map-import/majorka w drzewie repo.");
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
