using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Features.Map.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapImportBundleTests
{
    [Fact]
    public async Task ImportCombinedBundle_SucceedsWithExpectedCounts()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "majorka", "majorka-pelna.json");
        Assert.True(File.Exists(bundlePath), $"Brak paczki: {bundlePath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-bundle-test-{Guid.NewGuid():N}.db");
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
            Assert.InRange(result.PlacesImported, 90, 105);
            Assert.Equal(6, result.TripsImported);
            Assert.Equal(0, result.PlacesSkipped);
            Assert.Equal(0, result.TripsSkipped);

            await using (var verifyDb = new AppDbContext(options))
            {
                var placeCount = await verifyDb.MapPlaces.CountAsync(p => !p.IsRemoved);
                var tripCount = await verifyDb.MapTrips.CountAsync(t => !t.IsRemoved);
                Assert.InRange(placeCount, 90, 105);
                Assert.Equal(6, tripCount);
                var portocolom = await verifyDb.MapPlaces
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ExternalSlug == "portocolom" && !p.IsRemoved);
                Assert.NotNull(portocolom);
                Assert.Equal(8.4, portocolom.Rating);
                Assert.Equal("Hiszpania", portocolom.Country);
                Assert.Equal("Majorka", portocolom.Region);
                Assert.Contains("priorytet:warto", portocolom.TagsJson);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task ImportCombinedBundle_SkipsDuplicatesOnSecondImport()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "majorka", "majorka-pelna.json");
        Assert.True(File.Exists(bundlePath), $"Brak paczki: {bundlePath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-bundle-dup-{Guid.NewGuid():N}.db");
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

            var first = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(first.Success);
            Assert.True(first.PlacesImported > 0);
            Assert.True(first.TripsImported > 0);

            var second = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(second.Success);
            Assert.Equal(0, second.PlacesImported);
            Assert.Equal(0, second.TripsImported);
            Assert.Equal(first.PlacesImported, second.PlacesSkipped);
            Assert.Equal(first.TripsImported, second.TripsSkipped);

            await using (var verifyDb = new AppDbContext(options))
            {
                var placeCount = await verifyDb.MapPlaces.CountAsync(p => !p.IsRemoved);
                var tripCount = await verifyDb.MapTrips.CountAsync(t => !t.IsRemoved);
                Assert.Equal(first.PlacesImported, placeCount);
                Assert.Equal(first.TripsImported, tripCount);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task ImportCombinedBundle_WithOverwrite_UpdatesExistingPlacesAndTrips()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "majorka", "majorka-pelna.json");
        Assert.True(File.Exists(bundlePath), $"Brak paczki: {bundlePath}");

        var dbPath = Path.Combine(Path.GetTempPath(), $"map-bundle-overwrite-{Guid.NewGuid():N}.db");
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

            var first = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(first.Success);
            Assert.True(first.PlacesImported > 0);
            Assert.True(first.TripsImported > 0);

            await using (var verifyDb = new AppDbContext(options))
            {
                var portocolom = await verifyDb.MapPlaces
                    .AsNoTracking()
                    .FirstAsync(p => p.ExternalSlug == "portocolom" && !p.IsRemoved);
                portocolom.DetailsJson = "{\"Description\":\"stary opis\",\"PhotoUrls\":[],\"UserNote\":\"moja notatka\",\"IsStarred\":true}";
                verifyDb.Update(portocolom);

                var trip = await verifyDb.MapTrips
                    .FirstAsync(t => t.ExternalSlug == "tramuntana-unesco" && !t.IsRemoved);
                trip.Name = "stara nazwa wycieczki";
                trip.DetailsJson = "{\"Description\":\"stary opis wycieczki\"}";
                verifyDb.Update(trip);
                await verifyDb.SaveChangesAsync();
            }

            var overwrite = await importService.ImportFromMiejscaJsonPathAsync(
                bundlePath,
                new MapImportOptions { OverwriteExisting = true });
            Assert.True(overwrite.Success);
            Assert.Equal(0, overwrite.PlacesImported);
            Assert.Equal(0, overwrite.TripsImported);
            Assert.True(overwrite.PlacesUpdated > 0);
            Assert.True(overwrite.TripsUpdated > 0);

            await using (var verifyDb = new AppDbContext(options))
            {
                var portocolom = await verifyDb.MapPlaces
                    .AsNoTracking()
                    .FirstAsync(p => p.ExternalSlug == "portocolom" && !p.IsRemoved);
                var details = System.Text.Json.JsonSerializer.Deserialize<MauiMudBlazor.Features.Map.Models.MapPlaceDetails>(
                    portocolom.DetailsJson,
                    MauiMudBlazor.Features.Map.Helpers.MapJsonOptions.Default)!;
                Assert.Contains("portów", details.Description ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                Assert.Equal("moja notatka", details.UserNote);
                Assert.True(details.IsStarred);

                var trip = await verifyDb.MapTrips
                    .AsNoTracking()
                    .FirstAsync(t => t.ExternalSlug == "tramuntana-unesco" && !t.IsRemoved);
                var tripDetails = System.Text.Json.JsonSerializer.Deserialize<MauiMudBlazor.Features.Map.Models.MapTripDetails>(
                    trip.DetailsJson,
                    MauiMudBlazor.Features.Map.Helpers.MapJsonOptions.Default)!;
                Assert.NotEqual("stara nazwa wycieczki", trip.Name);
                Assert.Contains("UNESCO", tripDetails.Description ?? string.Empty, StringComparison.OrdinalIgnoreCase);
                Assert.True(tripDetails.StopSlugs.Count >= 2);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
        }
    }

    [Fact]
    public async Task ClearAll_RemovesPlacesAndTrips_ThenReimportAddsThemAgain()
    {
        var repoRoot = FindRepoRoot();
        var bundlePath = Path.Combine(repoRoot, "map-import", "majorka", "majorka-pelna.json");
        var dbPath = Path.Combine(Path.GetTempPath(), $"map-clear-all-{Guid.NewGuid():N}.db");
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
            var first = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(first.Success);
            Assert.True(first.PlacesImported > 0);
            Assert.True(first.TripsImported > 0);
            var tripsRemoved = await tripRepo.ClearAllAsync();
            var placesRemoved = await placeRepo.ClearAllAsync();
            Assert.Equal(first.PlacesImported, placesRemoved);
            Assert.Equal(first.TripsImported, tripsRemoved);
            await using (var verifyDb = new AppDbContext(options))
            {
                Assert.Equal(0, await verifyDb.MapPlaces.CountAsync());
                Assert.Equal(0, await verifyDb.MapTrips.CountAsync());
            }
            var second = await importService.ImportFromMiejscaJsonPathAsync(bundlePath);
            Assert.True(second.Success);
            Assert.Equal(first.PlacesImported, second.PlacesImported);
            Assert.Equal(first.TripsImported, second.TripsImported);
            Assert.Equal(0, second.PlacesSkipped);
            Assert.Equal(0, second.TripsSkipped);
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

