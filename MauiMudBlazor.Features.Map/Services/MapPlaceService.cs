using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Services;

namespace MauiMudBlazor.Features.Map.Services;

public interface IMapPlaceService
{
    Task<List<MapPlaceViewModel>> GetFilteredAsync(MapPlaceFilter filter, CancellationToken cancellationToken = default);

    Task<MapPlaceViewModel> SaveAsync(MapPlaceViewModel model, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task UpdateNoteAsync(Guid id, string? note, bool isStarred, CancellationToken cancellationToken = default);

    Task SetAsBaseAsync(Guid placeId, CancellationToken cancellationToken = default);

    Task<int> ClearAllAsync(CancellationToken cancellationToken = default);

    Task<List<string>> GetDistinctCountriesAsync(CancellationToken cancellationToken = default);

    Task<List<string>> GetDistinctRegionsAsync(string? country, CancellationToken cancellationToken = default);

    List<MapMarkerDto> ToMarkers(IEnumerable<MapPlaceViewModel> places, Guid? selectedPlaceId = null);
}

public sealed class MapPlaceService(IMapPlaceRepository repository, ITagColorService tagColors) : IMapPlaceService
{
    public async Task<List<MapPlaceViewModel>> GetFilteredAsync(MapPlaceFilter filter, CancellationToken cancellationToken = default)
    {
        var entities = await repository.SearchAsync(filter.SearchText, filter.Country, filter.Region, placeTypes: null, cancellationToken);
        var models = entities.Select(MapPlaceMapper.ToViewModel).ToList();
        return ApplyDetailFilters(models, filter);
    }

    public async Task<MapPlaceViewModel> SaveAsync(MapPlaceViewModel model, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var existing = model.Id != Guid.Empty
            ? await repository.GetByIdAsync(model.Id, cancellationToken)
            : null;
        var isNew = existing is null;

        var entity = new MapPlace
        {
            Id = isNew ? (model.Id == Guid.Empty ? Guid.NewGuid() : model.Id) : model.Id,
            Name = model.Name.Trim(),
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            Country = model.Country.Trim(),
            Region = model.Region.Trim(),
            PlaceType = MapPlaceTypeHelper.NormalizeStoredPlaceType(model.PlaceType),
            Rating = model.Rating,
            TagsJson = MapPlaceTagHelper.SerializeTags(model.Tags),
            ExternalSlug = string.IsNullOrWhiteSpace(model.ExternalSlug) ? null : model.ExternalSlug.Trim(),
            IsBase = model.IsBase,
            DetailsJson = JsonSerializer.Serialize(model.Details, MapJsonOptions.Default),
            CreatedAtUtc = isNew ? now : existing!.CreatedAtUtc,
            ModifiedAtUtc = now
        };

        if (model.IsBase)
            await repository.ClearBaseFlagAsync(cancellationToken);

        if (isNew)
            await repository.AddAsync(entity, cancellationToken);
        else
            await repository.UpdateAsync(entity, cancellationToken);

        return MapPlaceMapper.ToViewModel(entity);
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.SoftDeleteAsync(id, cancellationToken);

    public async Task UpdateNoteAsync(Guid id, string? note, bool isStarred, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken)
                     ?? throw new InvalidOperationException("Place not found.");
        var vm = MapPlaceMapper.ToViewModel(entity);
        vm.Details.UserNote = note;
        vm.Details.IsStarred = isStarred;
        vm.Tags = MapPlaceTagHelper.SyncStarredTag(vm.Tags, isStarred);
        await SaveAsync(vm, cancellationToken);
    }

    public async Task SetAsBaseAsync(Guid placeId, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(placeId, cancellationToken)
                     ?? throw new InvalidOperationException("Place not found.");
        await repository.ClearBaseFlagAsync(cancellationToken);
        entity.IsBase = true;
        entity.ModifiedAtUtc = DateTime.UtcNow;
        await repository.UpdateAsync(entity, cancellationToken);
    }

    public Task<int> ClearAllAsync(CancellationToken cancellationToken = default) =>
        repository.ClearAllAsync(cancellationToken);

    public async Task<List<string>> GetDistinctCountriesAsync(CancellationToken cancellationToken = default) =>
        await repository.GetDistinctCountriesAsync(cancellationToken);

    public async Task<List<string>> GetDistinctRegionsAsync(string? country, CancellationToken cancellationToken = default) =>
        await repository.GetDistinctRegionsAsync(country, cancellationToken);

    public List<MapMarkerDto> ToMarkers(IEnumerable<MapPlaceViewModel> places, Guid? selectedPlaceId = null) =>
        places.Select(p => new MapMarkerDto
        {
            Id = p.Id,
            Name = p.Name,
            Lat = p.Latitude,
            Lon = p.Longitude,
            PlaceType = p.PlaceType,
            Color = tagColors.GetHexForTag(p.PlaceType),
            Rating = p.Rating,
            IsHighlighted = selectedPlaceId is Guid selectedId && p.Id == selectedId
        }).ToList();

    private static List<MapPlaceViewModel> ApplyDetailFilters(List<MapPlaceViewModel> models, MapPlaceFilter filter)
    {
        return models
            .Where(p => MapFilterTagHelper.MatchesFilter(p, filter))
            .OrderByDescending(p => p.Details.IsStarred || MapPlaceTagHelper.HasStarred(p.Tags))
            .ThenByDescending(p => MapPlaceTagHelper.GetPriorityRankFromTags(p.Tags))
            .ThenByDescending(p => p.Rating ?? -1)
            .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }
}
