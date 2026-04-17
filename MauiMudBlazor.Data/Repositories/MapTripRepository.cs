using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class MapTripRepository(IDbContextFactory<AppDbContext> dbContextFactory) : IMapTripRepository
{
    private static IQueryable<MapTrip> ActiveQuery(AppDbContext db) =>
        db.MapTrips.AsNoTracking().Where(t => !t.IsRemoved);

    public async Task<List<MapTrip>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await ActiveQuery(db).OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task<MapTrip?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapTrips.FirstOrDefaultAsync(t => t.Id == id && !t.IsRemoved, cancellationToken);
    }

    public async Task<MapTrip?> GetByExternalSlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapTrips.FirstOrDefaultAsync(t => t.ExternalSlug == slug && !t.IsRemoved, cancellationToken);
    }

    public async Task<MapTrip> AddAsync(MapTrip trip, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.MapTrips.Add(trip);
        await db.SaveChangesAsync(cancellationToken);
        return trip;
    }

    public async Task UpdateAsync(MapTrip trip, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.MapTrips.Update(trip);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.MapTrips
            .Where(t => t.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.IsRemoved, true)
                .SetProperty(t => t.ModifiedAtUtc, DateTime.UtcNow), cancellationToken);
    }

    public async Task<int> ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.MapTrips.ExecuteDeleteAsync(cancellationToken);
    }
}
