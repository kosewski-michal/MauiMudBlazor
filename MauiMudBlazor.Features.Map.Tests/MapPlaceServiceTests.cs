using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapPlaceServiceTests
{
    [Fact]
    public async Task GetFilteredAsync_SortsStarredAndPriorityFirst()
    {
        var repo = new FakePlaceRepository();
        await repo.AddAsync(CreatePlace("C", rating: 1, starred: false, priority: "opcjonalnie"));
        await repo.AddAsync(CreatePlace("A", rating: 8, starred: false, priority: "trzeba"));
        await repo.AddAsync(CreatePlace("B", rating: 5, starred: true, priority: "warto"));

        var service = new MapPlaceService(repo, new StubTagColors());
        var filter = new MapPlaceFilter();
        MapFilterTagHelper.ApplyToFilter(MapFilterTagHelper.GetDefaultSelectedTags(), filter);

        var result = await service.GetFilteredAsync(filter);

        Assert.Equal(["B", "A", "C"], result.Select(p => p.Name).ToList());
    }

    [Fact]
    public async Task UpdateNoteAsync_SyncsStarredTag()
    {
        var repo = new FakePlaceRepository();
        var place = await repo.AddAsync(CreatePlace("X", rating: 5, starred: false, priority: "warto"));
        var service = new MapPlaceService(repo, new StubTagColors());

        await service.UpdateNoteAsync(place.Id, "notatka", isStarred: true);

        var saved = await repo.GetByIdAsync(place.Id);
        Assert.NotNull(saved);
        var vm = MapPlaceMapper.ToViewModel(saved);
        Assert.True(vm.Details.IsStarred);
        Assert.Equal("notatka", vm.Details.UserNote);
        Assert.Contains(MapPlaceTagHelper.StarredTag, vm.Tags);
    }

    [Fact]
    public void ToMarkers_HighlightsSelectedPlace()
    {
        var service = new MapPlaceService(new FakePlaceRepository(), new StubTagColors());
        var selected = Guid.NewGuid();
        var places = new List<MapPlaceViewModel>
        {
            new() { Id = selected, Name = "A", PlaceType = AppLabels.MapTypeCity },
            new() { Id = Guid.NewGuid(), Name = "B", PlaceType = AppLabels.MapTypeBeach }
        };

        var markers = service.ToMarkers(places, selected);

        Assert.True(markers.Single(m => m.Id == selected).IsHighlighted);
        Assert.False(markers.Single(m => m.Id != selected).IsHighlighted);
    }

    private static MapPlace CreatePlace(string name, double rating, bool starred, string priority)
    {
        var tags = new List<string> { MapPlaceTagHelper.PriorityPrefix + priority };
        if (starred)
            tags.Add(MapPlaceTagHelper.StarredTag);

        return new MapPlace
        {
            Id = Guid.NewGuid(),
            Name = name,
            Country = "Hiszpania",
            Region = "Mallorca",
            PlaceType = AppLabels.MapTypeCity,
            Rating = rating,
            TagsJson = MapPlaceTagHelper.SerializeTags(tags),
            DetailsJson = JsonSerializer.Serialize(new MapPlaceDetails { IsStarred = starred }, MapJsonOptions.Default),
            CreatedAtUtc = DateTime.UtcNow,
            ModifiedAtUtc = DateTime.UtcNow
        };
    }

    private sealed class FakePlaceRepository : IMapPlaceRepository
    {
        private readonly List<MapPlace> _places = [];

        public Task<List<MapPlace>> GetAllActiveAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.Where(p => !p.IsRemoved).ToList());

        public Task<MapPlace?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.FirstOrDefault(p => p.Id == id && !p.IsRemoved));

        public Task<MapPlace?> GetByExternalSlugAsync(string slug, CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.FirstOrDefault(p => p.ExternalSlug == slug && !p.IsRemoved));

        public Task<MapPlace?> GetByNameAsync(string name, CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase) && !p.IsRemoved));

        public Task<MapPlace?> GetBasePlaceAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.FirstOrDefault(p => p.IsBase && !p.IsRemoved));

        public Task<MapPlace> AddAsync(MapPlace place, CancellationToken cancellationToken = default)
        {
            _places.Add(place);
            return Task.FromResult(place);
        }

        public Task UpdateAsync(MapPlace place, CancellationToken cancellationToken = default)
        {
            var index = _places.FindIndex(p => p.Id == place.Id);
            if (index >= 0)
                _places[index] = place;
            return Task.CompletedTask;
        }

        public Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var place = _places.FirstOrDefault(p => p.Id == id);
            if (place is not null)
                place.IsRemoved = true;
            return Task.CompletedTask;
        }

        public Task<int> ClearAllAsync(CancellationToken cancellationToken = default)
        {
            var count = _places.Count;
            _places.Clear();
            return Task.FromResult(count);
        }

        public Task<List<MapPlace>> SearchAsync(
            string? searchText,
            string? country,
            string? region,
            IReadOnlyCollection<string>? placeTypes,
            CancellationToken cancellationToken = default)
        {
            IEnumerable<MapPlace> query = _places.Where(p => !p.IsRemoved);
            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(p => p.Country == country);
            if (!string.IsNullOrWhiteSpace(region))
                query = query.Where(p => p.Region == region);
            if (!string.IsNullOrWhiteSpace(searchText))
                query = query.Where(p => MapPlaceSearch.Matches(p.Name, p.Country, p.Region, searchText));
            return Task.FromResult(query.ToList());
        }

        public Task<List<string>> GetDistinctCountriesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.Select(p => p.Country).Distinct().ToList());

        public Task<List<string>> GetDistinctRegionsAsync(string? country, CancellationToken cancellationToken = default) =>
            Task.FromResult(_places.Select(p => p.Region).Distinct().ToList());

        public Task ClearBaseFlagAsync(CancellationToken cancellationToken = default)
        {
            foreach (var place in _places)
                place.IsBase = false;
            return Task.CompletedTask;
        }
    }

    private sealed class StubTagColors : ITagColorService
    {
        public string GetColor(string tag) => "#000";
        public string GetIcon(string tag) => string.Empty;
        public string GetChipStyle(string tagLabel) => string.Empty;
        public List<string> GetTagOrder() => [];
        public void SetTagOrder(List<string>? tagOrder) { }
        public List<string> GetOrderedTags(string? category = null) => [];
        public string GetHexForTag(string tagLabel) => "#607d8b";
        public void SetHexForTag(string tagLabel, string hex) { }
        public void SetIconForTag(string tagLabel, string icon) { }
        public Task<string> GetIconAsync(string tag) => Task.FromResult(string.Empty);
        public Task<string> GetHexForTagAsync(string tagLabel) => Task.FromResult("#607d8b");
        public Task SetHexForTagAsync(string tagLabel, string hex) => Task.CompletedTask;
        public Task SetIconForTagAsync(string tagLabel, string icon) => Task.CompletedTask;
        public Task<List<string>> GetTagOrderAsync() => Task.FromResult(new List<string>());
        public Task SetTagOrderAsync(List<string>? tagOrder) => Task.CompletedTask;
        public Task<List<string>> GetOrderedTagsAsync(string? category = null) => Task.FromResult(new List<string>());
        public Task EnsureCustomTagsExistAsync(IEnumerable<string> tagNames) => Task.CompletedTask;
        public Task ReloadFromDatabaseAsync() => Task.CompletedTask;
    }
}
