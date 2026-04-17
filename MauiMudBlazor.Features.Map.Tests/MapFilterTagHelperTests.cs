using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapFilterTagHelperTests
{
    [Fact]
    public void GetDefaultSelectedTags_IncludesAllDefinitions()
    {
        var tags = MapFilterTagHelper.GetDefaultSelectedTags();

        Assert.Equal(MapFilterTagHelper.GetAllTags().Count, tags.Count);
        Assert.Contains(MapFilterTagHelper.TypePrefix + AppLabels.MapTypeBeach, tags);
        Assert.Contains(MapFilterTagHelper.PriorityPrefix + "opcjonalnie", tags);
        Assert.Contains(MapFilterTagHelper.FlagFreeParking, tags);
    }

    [Fact]
    public void IsDefaultSelection_WhenAllSelected_ReturnsTrue()
    {
        var tags = MapFilterTagHelper.GetDefaultSelectedTags();

        Assert.True(MapFilterTagHelper.IsDefaultSelection(tags));
    }

    [Fact]
    public void ToggleTag_DeselectsAndReselects()
    {
        var defaults = MapFilterTagHelper.GetDefaultSelectedTags();
        var optional = MapFilterTagHelper.PriorityPrefix + "opcjonalnie";

        var deselected = MapFilterTagHelper.ToggleTag(defaults, optional);
        Assert.DoesNotContain(optional, deselected);

        var reselected = MapFilterTagHelper.ToggleTag(deselected, optional);
        Assert.Contains(optional, reselected);
    }

    [Fact]
    public void ToggleTag_PlaceTypes_AllowMultipleSelected()
    {
        var defaults = MapFilterTagHelper.GetDefaultSelectedTags();
        var beach = MapFilterTagHelper.TypePrefix + AppLabels.MapTypeBeach;
        var nature = MapFilterTagHelper.TypePrefix + AppLabels.MapTypeNature;

        var step1 = MapFilterTagHelper.ToggleTag(defaults, beach);
        var step2 = MapFilterTagHelper.ToggleTag(step1, nature);

        Assert.DoesNotContain(beach, step2);
        Assert.DoesNotContain(nature, step2);
    }

    [Fact]
    public void MatchesFilter_DefaultSelection_ShowsAllPlaces()
    {
        var filter = CreateFilterWithTags(MapFilterTagHelper.GetDefaultSelectedTags());
        var place = CreatePlace(priority: "opcjonalnie", placeType: AppLabels.MapTypeBeach);

        Assert.True(MapFilterTagHelper.MatchesFilter(place, filter));
    }

    [Fact]
    public void MatchesFilter_DeselectedPriority_ExcludesMatchingPlace()
    {
        var tags = MapFilterTagHelper.GetDefaultSelectedTags();
        tags = MapFilterTagHelper.ToggleTag(tags, MapFilterTagHelper.PriorityPrefix + "opcjonalnie");
        var filter = CreateFilterWithTags(tags);

        var optionalPlace = CreatePlace(priority: "opcjonalnie");
        var mustPlace = CreatePlace(priority: "trzeba");

        Assert.False(MapFilterTagHelper.MatchesFilter(optionalPlace, filter));
        Assert.True(MapFilterTagHelper.MatchesFilter(mustPlace, filter));
    }

    [Fact]
    public void MatchesFilter_DeselectedType_ExcludesMatchingPlace()
    {
        var tags = MapFilterTagHelper.GetDefaultSelectedTags();
        tags = MapFilterTagHelper.ToggleTag(tags, MapFilterTagHelper.TypePrefix + AppLabels.MapTypeBeach);
        var filter = CreateFilterWithTags(tags);

        var beach = CreatePlace(placeType: AppLabels.MapTypeBeach);
        var city = CreatePlace(placeType: AppLabels.MapTypeCity);

        Assert.False(MapFilterTagHelper.MatchesFilter(beach, filter));
        Assert.True(MapFilterTagHelper.MatchesFilter(city, filter));
    }

    [Fact]
    public void ApplyToFilter_StoresSelectedTagsOnFilter()
    {
        var filter = new MapPlaceFilter();
        var tags = MapFilterTagHelper.GetDefaultSelectedTags();

        MapFilterTagHelper.ApplyToFilter(tags, filter);

        Assert.Equal(tags.Count, filter.SelectedFilterTags.Count);
    }

    private static MapPlaceFilter CreateFilterWithTags(IReadOnlyCollection<string> tagIds)
    {
        var filter = new MapPlaceFilter();
        MapFilterTagHelper.ApplyToFilter(tagIds, filter);
        return filter;
    }

    private static MapPlaceViewModel CreatePlace(
        string priority = "warto",
        string? placeType = null)
    {
        return new MapPlaceViewModel
        {
            Id = Guid.NewGuid(),
            Name = "Test",
            PlaceType = placeType ?? AppLabels.MapTypeCity,
            Tags = [MapPlaceTagHelper.PriorityPrefix + priority]
        };
    }
}
