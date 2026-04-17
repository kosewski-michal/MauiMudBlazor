using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface IMapTripRepository
{
    Task<List<MapTrip>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task<MapTrip?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<MapTrip?> GetByExternalSlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<MapTrip> AddAsync(MapTrip trip, CancellationToken cancellationToken = default);

    Task UpdateAsync(MapTrip trip, CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> ClearAllAsync(CancellationToken cancellationToken = default);
}
