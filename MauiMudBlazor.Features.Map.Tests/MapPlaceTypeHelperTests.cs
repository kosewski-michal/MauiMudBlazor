using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapPlaceTypeHelperTests
{
    [Fact]
    public void GetCrowdingLevel_MapsKnownValues()
    {
        Assert.Equal(1, MapPlaceTypeHelper.GetCrowdingLevel("niskie"));
        Assert.Equal(4, MapPlaceTypeHelper.GetCrowdingLevel("bardzo_wysokie"));
        Assert.Equal(0, MapPlaceTypeHelper.GetCrowdingLevel(null));
    }

    [Fact]
    public void GetPriorityRank_OrdersCorrectly()
    {
        Assert.True(MapPlaceTypeHelper.GetPriorityRank("trzeba") > MapPlaceTypeHelper.GetPriorityRank("warto"));
        Assert.True(MapPlaceTypeHelper.GetPriorityRank("warto") > MapPlaceTypeHelper.GetPriorityRank("opcjonalnie"));
    }

    [Theory]
    [InlineData("plaza", "Plaża")]
    [InlineData("muzeum", "Muzeum")]
    [InlineData("hotel", "Hotel (baza)")]
    public void SlugToTagNameOrDefault_MapsKnownSlugs(string slug, string expectedTag)
    {
        Assert.Equal(expectedTag, MapPlaceTypeHelper.SlugToTagNameOrDefault(slug));
    }

    [Theory]
    [InlineData("Plaża", "plaza")]
    [InlineData("Muzeum", "muzeum")]
    [InlineData("Hotel (baza)", "hotel")]
    public void TagNameToSlug_MapsKnownTags(string tagName, string expectedSlug)
    {
        Assert.Equal(expectedSlug, MapPlaceTypeHelper.TagNameToSlug(tagName));
    }

    [Fact]
    public void NormalizeStoredPlaceType_ConvertsLegacySlug()
    {
        Assert.Equal(AppLabels.MapTypeBeach, MapPlaceTypeHelper.NormalizeStoredPlaceType("plaza"));
        Assert.Equal(AppLabels.MapTypeBeach, MapPlaceTypeHelper.NormalizeStoredPlaceType(AppLabels.MapTypeBeach));
    }
}

