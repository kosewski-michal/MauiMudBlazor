using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapTripStopHelperTests
{
    [Fact]
    public void ResolveStopIds_MapsBaseSlug_WhenPresentInDictionary()
    {
        var baseId = Guid.NewGuid();
        var beachId = Guid.NewGuid();
        var slugToId = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase)
        {
            [MapTripStopHelper.BaseSlug] = baseId,
            ["cala-mesquida"] = beachId
        };

        var result = MapTripStopHelper.ResolveStopIds(
            [MapTripStopHelper.BaseSlug, "cala-mesquida", MapTripStopHelper.BaseSlug],
            slugToId);

        Assert.Equal([baseId, beachId, baseId], result);
    }

    [Fact]
    public void ResolveStopIds_SkipsUnknownSlugs()
    {
        var slugToId = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase)
        {
            ["known"] = Guid.NewGuid()
        };

        var result = MapTripStopHelper.ResolveStopIds(["unknown", "known"], slugToId);

        Assert.Single(result);
    }

    [Fact]
    public void ResolveStopIds_PrefersStopPlaceIds()
    {
        var first = Guid.NewGuid();
        var trip = new MapTripViewModel
        {
            Details = new MapTripDetails
            {
                StopPlaceIds = [first],
                StopSlugs = ["other"],
                Stages = [new MapTripStage { PlaceSlug = "stage" }]
            }
        };

        var result = MapTripStopHelper.ResolveStopIds(trip, new Dictionary<string, Guid>());

        Assert.Equal([first], result);
    }

    [Fact]
    public void ResolveStopIds_UsesStages_WhenStopPlaceIdsEmpty()
    {
        var baseId = Guid.NewGuid();
        var beachId = Guid.NewGuid();
        var slugToId = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase)
        {
            [MapTripStopHelper.BaseSlug] = baseId,
            ["cala"] = beachId
        };
        var trip = new MapTripViewModel
        {
            Details = new MapTripDetails
            {
                Stages =
                [
                    new MapTripStage { PlaceSlug = MapTripStopHelper.BaseSlug },
                    new MapTripStage { PlaceId = beachId }
                ]
            }
        };

        var result = MapTripStopHelper.ResolveStopIds(trip, slugToId);

        Assert.Equal([baseId, beachId], result);
    }

    [Fact]
    public void BuildSlugToId_IncludesBaseSlug()
    {
        var baseId = Guid.NewGuid();
        var places = new List<MapPlaceViewModel>
        {
            new() { Id = baseId, IsBase = true, ExternalSlug = "hotel-x" },
            new() { Id = Guid.NewGuid(), ExternalSlug = "cala" }
        };

        var map = MapTripStopHelper.BuildSlugToId(places, baseId);

        Assert.Equal(baseId, map[MapTripStopHelper.BaseSlug]);
        Assert.Equal(baseId, map["hotel-x"]);
        Assert.True(map.ContainsKey("cala"));
    }

    [Fact]
    public void ToCoordinates_UsesFallbackGeo_ForMissingBase()
    {
        var trip = new MapTripViewModel
        {
            Details = new MapTripDetails { StopSlugs = [MapTripStopHelper.BaseSlug, "missing"] }
        };

        var points = MapTripStopHelper.ToCoordinates(
            trip,
            new Dictionary<Guid, MapPlaceViewModel>(),
            basePlaceId: null,
            basePoint: null,
            fallbackBase: new Shared.Models.GeoLocation { Latitude = 39.5, Longitude = 3.1 });

        Assert.Single(points);
        Assert.Equal(39.5, points[0].Lat);
        Assert.Equal(3.1, points[0].Lon);
    }

    [Fact]
    public void ResolveStageName_ReturnsBaseFallback_WhenMissing()
    {
        var name = MapTripStopHelper.ResolveStageName(
            MapTripStopHelper.BaseSlug,
            new Dictionary<Guid, MapPlaceViewModel>(),
            "Baza");

        Assert.Equal("Baza", name);
    }
}
