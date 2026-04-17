using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Models;

namespace MauiMudBlazor.Features.Map.Helpers;

public static class MapTripStopHelper
{
    public const string BaseSlug = "baza";

    public static Dictionary<string, Guid> BuildSlugToId(
        IEnumerable<MapPlaceViewModel> places,
        Guid? basePlaceId)
    {
        var slugToId = places
            .Where(p => !string.IsNullOrWhiteSpace(p.ExternalSlug))
            .GroupBy(p => p.ExternalSlug!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

        if (basePlaceId is Guid id)
            slugToId[BaseSlug] = id;

        return slugToId;
    }

    public static List<Guid> ResolveStopIds(IReadOnlyList<string> slugs, IReadOnlyDictionary<string, Guid> slugToId)
    {
        var result = new List<Guid>();
        foreach (var slug in slugs)
        {
            if (slugToId.TryGetValue(slug, out var id))
                result.Add(id);
        }

        return result;
    }

    public static List<Guid> ResolveStopIds(MapTripViewModel trip, IReadOnlyDictionary<string, Guid> slugToId)
    {
        if (trip.Details.StopPlaceIds.Count > 0)
            return [.. trip.Details.StopPlaceIds];

        if (trip.Details.Stages.Count > 0)
        {
            var ids = new List<Guid>();
            foreach (var stage in trip.Details.Stages)
            {
                if (stage.PlaceId is Guid stageId)
                {
                    ids.Add(stageId);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(stage.PlaceSlug))
                    continue;

                if (slugToId.TryGetValue(stage.PlaceSlug, out var id))
                    ids.Add(id);
            }

            if (ids.Count > 0)
                return ids;
        }

        return ResolveStopIds(trip.Details.StopSlugs, slugToId);
    }

    public static List<string> ToStopSlugs(
        IEnumerable<Guid> stopPlaceIds,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById)
    {
        return stopPlaceIds
            .Select(id =>
            {
                if (!placesById.TryGetValue(id, out var place))
                    return id.ToString("N");

                if (place.IsBase)
                    return BaseSlug;

                return place.ExternalSlug ?? id.ToString("N");
            })
            .ToList();
    }

    public static string ResolveStopName(Guid stopId, IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById)
    {
        if (placesById.TryGetValue(stopId, out var place))
            return place.Name;

        var text = stopId.ToString("N");
        return text.Length >= 8 ? text[..8] : text;
    }

    public static string ResolveStageName(
        string? slug,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById,
        string? baseFallback = null)
    {
        var place = FindPlaceBySlug(slug, placesById);
        if (place is not null)
            return place.Name;

        if (string.IsNullOrWhiteSpace(slug))
            return string.Empty;

        if (string.Equals(slug, BaseSlug, StringComparison.OrdinalIgnoreCase))
            return baseFallback ?? AppLabels.MapBaseFallback;

        return slug;
    }

    public static MapPlaceViewModel? FindPlaceBySlug(
        string? slug,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return null;

        if (string.Equals(slug, BaseSlug, StringComparison.OrdinalIgnoreCase))
            return placesById.Values.FirstOrDefault(p => p.IsBase);

        return placesById.Values.FirstOrDefault(p =>
            string.Equals(p.ExternalSlug, slug, StringComparison.OrdinalIgnoreCase));
    }

    public static List<MapGeoPoint> ToCoordinates(
        MapTripViewModel trip,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById,
        Guid? basePlaceId,
        MapGeoPoint? basePoint,
        GeoLocation? fallbackBase)
    {
        var slugToId = BuildSlugToId(placesById.Values, basePlaceId);
        var points = new List<MapGeoPoint>();

        foreach (var stopId in ResolveStopIds(trip, slugToId))
        {
            if (TryAddPlacePoint(points, stopId, placesById, basePlaceId, basePoint))
                continue;
        }

        if (points.Count >= 2)
            return points;

        foreach (var slug in trip.Details.StopSlugs)
        {
            if (string.Equals(slug, BaseSlug, StringComparison.OrdinalIgnoreCase))
            {
                if (basePoint is not null)
                    points.Add(basePoint);
                else if (fallbackBase is { Latitude: >= -90 and <= 90, Longitude: >= -180 and <= 180 })
                    points.Add(new MapGeoPoint { Lat = fallbackBase.Latitude, Lon = fallbackBase.Longitude });
                continue;
            }

            if (slugToId.TryGetValue(slug, out var id))
                TryAddPlacePoint(points, id, placesById, basePlaceId, basePoint);
        }

        return points;
    }

    private static bool TryAddPlacePoint(
        List<MapGeoPoint> points,
        Guid stopId,
        IReadOnlyDictionary<Guid, MapPlaceViewModel> placesById,
        Guid? basePlaceId,
        MapGeoPoint? basePoint)
    {
        if (placesById.TryGetValue(stopId, out var place))
        {
            points.Add(new MapGeoPoint { Lat = place.Latitude, Lon = place.Longitude });
            return true;
        }

        if (basePlaceId is Guid baseId && stopId == baseId && basePoint is not null)
        {
            points.Add(basePoint);
            return true;
        }

        return false;
    }
}
