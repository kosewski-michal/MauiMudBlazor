using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Models;

namespace MauiMudBlazor.Features.Map.Services;

public interface IMapTripService
{
    Task<List<MapTripViewModel>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<MapTripViewModel> SaveAsync(MapTripViewModel model, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> ClearAllAsync(CancellationToken cancellationToken = default);

    Task<List<MapGeoPoint>> ResolveStopCoordinatesAsync(
        MapTripViewModel trip,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById,
        GeoLocation? fallbackBase,
        CancellationToken cancellationToken = default);
}

public sealed class MapTripService(
    IMapTripRepository tripRepository,
    IMapPlaceRepository placeRepository) : IMapTripService
{
    public async Task<List<MapTripViewModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await tripRepository.GetAllActiveAsync(cancellationToken);
        return entities.Select(MapTripMapper.ToViewModel).ToList();
    }

    public async Task<MapTripViewModel> SaveAsync(MapTripViewModel model, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var isNew = model.Id == Guid.Empty;
        var entity = new MapTrip
        {
            Id = isNew ? Guid.NewGuid() : model.Id,
            Name = model.Name.Trim(),
            Country = model.Country.Trim(),
            Region = model.Region.Trim(),
            IsCustom = model.IsCustom,
            ExternalSlug = string.IsNullOrWhiteSpace(model.ExternalSlug) ? null : model.ExternalSlug.Trim(),
            DetailsJson = JsonSerializer.Serialize(model.Details, MapJsonOptions.Default),
            ModifiedAtUtc = now
        };

        if (isNew)
        {
            entity.CreatedAtUtc = now;
            await tripRepository.AddAsync(entity, cancellationToken);
        }
        else
        {
            var existing = await tripRepository.GetByIdAsync(model.Id, cancellationToken)
                           ?? throw new InvalidOperationException("Trip not found.");
            entity.CreatedAtUtc = existing.CreatedAtUtc;
            await tripRepository.UpdateAsync(entity, cancellationToken);
        }

        return MapTripMapper.ToViewModel(entity);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        tripRepository.SoftDeleteAsync(id, cancellationToken);

    public Task<int> ClearAllAsync(CancellationToken cancellationToken = default) =>
        tripRepository.ClearAllAsync(cancellationToken);

    public async Task<List<MapGeoPoint>> ResolveStopCoordinatesAsync(
        MapTripViewModel trip,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById,
        GeoLocation? fallbackBase,
        CancellationToken cancellationToken = default)
    {
        var basePlace = await placeRepository.GetBasePlaceAsync(cancellationToken);
        MapGeoPoint? basePoint = basePlace is null
            ? null
            : new MapGeoPoint { Lat = basePlace.Latitude, Lon = basePlace.Longitude };

        return MapTripStopHelper.ToCoordinates(trip, placesById, basePlace?.Id, basePoint, fallbackBase);
    }
}
