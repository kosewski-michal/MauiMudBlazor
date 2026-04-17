using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapPlaceSearchTests
{
    [Theory]
    [InlineData("polska", "Polska", "Dolny Śląsk", true)]
    [InlineData("hiszpania", "Hiszpania", "Majorka", true)]
    [InlineData("majorka", "Hiszpania", "Majorka", true)]
    [InlineData("majorka", "Hiszpania", "Mallorca", true)]
    [InlineData("mallorca", "Hiszpania", "Majorka", true)]
    [InlineData("Płóczki", "Polska", "Dolny Śląsk", true)]
    [InlineData("portugalia", "Polska", "Dolny Śląsk", false)]
    public void Matches_CountryRegionAndAliases(string search, string country, string region, bool expected)
    {
        Assert.Equal(expected, MapPlaceSearch.Matches("Płóczki Górne", country, region, search));
    }

    [Fact]
    public async Task SearchAsync_FindsPlaceByCountryAndRegion()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"map-search-{Guid.NewGuid():N}.db");
        try
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={dbPath}")
                .Options;

            await using (var db = new AppDbContext(options))
                await db.Database.EnsureCreatedAsync();

            var factory = new TestDbContextFactory(options);
            var repo = new MapPlaceRepository(factory);
            await repo.AddAsync(new MapPlace
            {
                Id = Guid.NewGuid(),
                Name = "Płóczki Górne",
                Country = "Polska",
                Region = "Dolny Śląsk",
                CreatedAtUtc = DateTime.UtcNow,
                ModifiedAtUtc = DateTime.UtcNow
            });
            await repo.AddAsync(new MapPlace
            {
                Id = Guid.NewGuid(),
                Name = "Portocolom",
                Country = "Hiszpania",
                Region = "Majorka",
                CreatedAtUtc = DateTime.UtcNow,
                ModifiedAtUtc = DateTime.UtcNow
            });

            var byCountry = await repo.SearchAsync("polska", null, null, null);
            Assert.Single(byCountry);
            Assert.Equal("Płóczki Górne", byCountry[0].Name);

            var byRegion = await repo.SearchAsync("majorka", null, null, null);
            Assert.Single(byRegion);
            Assert.Equal("Portocolom", byRegion[0].Name);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (File.Exists(dbPath))
                File.Delete(dbPath);
        }
    }

    private sealed class TestDbContextFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);

        public Task<AppDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(CreateDbContext());
    }
}
