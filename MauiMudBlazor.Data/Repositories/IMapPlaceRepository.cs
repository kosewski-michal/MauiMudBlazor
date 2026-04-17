using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface IMapPlaceRepository
{
    Task<List<MapPlace>> GetAllActiveAsync(CancellationToken cancellationToken = default);

    Task<MapPlace?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<MapPlace?> GetByExternalSlugAsync(string slug, CancellationToken cancellationToken = default);

    Task<MapPlace?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<MapPlace?> GetBasePlaceAsync(CancellationToken cancellationToken = default);

    Task<MapPlace> AddAsync(MapPlace place, CancellationToken cancellationToken = default);

    Task UpdateAsync(MapPlace place, CancellationToken cancellationToken = default);

    Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> ClearAllAsync(CancellationToken cancellationToken = default);

    Task<List<MapPlace>> SearchAsync(
        string? searchText,
        string? country,
        string? region,
        IReadOnlyCollection<string>? placeTypes,
        CancellationToken cancellationToken = default);

    Task<List<string>> GetDistinctCountriesAsync(CancellationToken cancellationToken = default);

    Task<List<string>> GetDistinctRegionsAsync(string? country, CancellationToken cancellationToken = default);

    Task ClearBaseFlagAsync(CancellationToken cancellationToken = default);
}
