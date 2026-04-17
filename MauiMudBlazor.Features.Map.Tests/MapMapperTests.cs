using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Services;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapMapperTests
{
    [Fact]
    public void MapPlaceMapper_CorruptDetailsJson_ReturnsEmptyDetails()
    {
        var entity = new MapPlace
        {
            Id = Guid.NewGuid(),
            Name = "X",
            DetailsJson = "{not-json",
            TagsJson = "[]"
        };

        var vm = MapPlaceMapper.ToViewModel(entity);

        Assert.NotNull(vm.Details);
        Assert.Null(vm.Details.Description);
        Assert.Empty(vm.Tags);
    }

    [Fact]
    public void MapTripMapper_CorruptDetailsJson_ReturnsEmptyDetails()
    {
        var entity = new MapTrip
        {
            Id = Guid.NewGuid(),
            Name = "T",
            DetailsJson = "<<<"
        };

        var vm = MapTripMapper.ToViewModel(entity);

        Assert.NotNull(vm.Details);
        Assert.Empty(vm.Details.StopPlaceIds);
    }

    [Fact]
    public void SyncStarredTag_AddsAndRemovesStar()
    {
        var withStar = MapPlaceTagHelper.SyncStarredTag(["priorytet:warto"], isStarred: true);
        Assert.Contains(MapPlaceTagHelper.StarredTag, withStar);

        var without = MapPlaceTagHelper.SyncStarredTag(withStar, isStarred: false);
        Assert.DoesNotContain(MapPlaceTagHelper.StarredTag, without);
        Assert.Contains("priorytet:warto", without);
    }
}
