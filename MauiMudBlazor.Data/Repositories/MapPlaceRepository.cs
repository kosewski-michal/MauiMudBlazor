using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class MapPlaceRepository(IDbContextFactory<AppDbContext> dbContextFactory) : IMapPlaceRepository
{
    private static IQueryable<MapPlace> ActiveQuery(AppDbContext db) =>
        db.MapPlaces.AsNoTracking().Where(p => !p.IsRemoved);

    public async Task<List<MapPlace>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await ActiveQuery(db).OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<MapPlace?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapPlaces.FirstOrDefaultAsync(p => p.Id == id && !p.IsRemoved, cancellationToken);
    }

    public async Task<MapPlace?> GetByExternalSlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapPlaces.FirstOrDefaultAsync(p => p.ExternalSlug == slug && !p.IsRemoved, cancellationToken);
    }

    public async Task<MapPlace?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0)
            return null;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var lower = trimmed.ToLower();
        return await ActiveQuery(db).FirstOrDefaultAsync(p => p.Name.ToLower() == lower, cancellationToken);
    }

    public async Task<MapPlace?> GetBasePlaceAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapPlaces.FirstOrDefaultAsync(p => p.IsBase && !p.IsRemoved, cancellationToken);
    }

    public async Task<MapPlace> AddAsync(MapPlace place, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.MapPlaces.Add(place);
        await db.SaveChangesAsync(cancellationToken);
        return place;
    }

    public async Task UpdateAsync(MapPlace place, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.MapPlaces.Update(place);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.MapPlaces
            .Where(p => p.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsRemoved, true)
                .SetProperty(p => p.ModifiedAtUtc, DateTime.UtcNow), cancellationToken);
    }

    public async Task<List<MapPlace>> SearchAsync(
        string? searchText,
        string? country,
        string? region,
        IReadOnlyCollection<string>? placeTypes,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var query = ActiveQuery(db);

        if (!string.IsNullOrWhiteSpace(country))
            query = query.Where(p => p.Country == country);

        if (!string.IsNullOrWhiteSpace(region))
            query = query.Where(p => p.Region == region);

        if (placeTypes is { Count: > 0 })
            query = query.Where(p => placeTypes.Contains(p.PlaceType));

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var tokens = MapPlaceSearch.GetTokens(searchText);
            var t0 = tokens[0];
            var t1 = tokens.Count > 1 ? tokens[1] : t0;
            var hasAlt = tokens.Count > 1;
            query = query.Where(p =>
                p.Name.ToLower().Contains(t0)
                || p.Country.ToLower().Contains(t0)
                || p.Region.ToLower().Contains(t0)
                || (hasAlt && (p.Name.ToLower().Contains(t1)
                               || p.Country.ToLower().Contains(t1)
                               || p.Region.ToLower().Contains(t1))));
        }

        return await query.OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<List<string>> GetDistinctCountriesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await ActiveQuery(db)
            .Select(p => p.Country)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<string>> GetDistinctRegionsAsync(string? country, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var query = ActiveQuery(db);
        if (!string.IsNullOrWhiteSpace(country))
            query = query.Where(p => p.Country == country);

        return await query
            .Select(p => p.Region)
            .Distinct()
            .OrderBy(r => r)
            .ToListAsync(cancellationToken);
    }

    public async Task ClearBaseFlagAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.MapPlaces
            .Where(p => p.IsBase && !p.IsRemoved)
            .ExecuteUpdateAsync(s => s
                .SetProperty(p => p.IsBase, false)
                .SetProperty(p => p.ModifiedAtUtc, DateTime.UtcNow), cancellationToken);
    }

    public async Task<int> ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapPlaces.ExecuteDeleteAsync(cancellationToken);
    }
}
