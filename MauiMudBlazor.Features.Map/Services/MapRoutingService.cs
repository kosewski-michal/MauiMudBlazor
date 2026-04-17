using System.Globalization;
using System.Text.Json;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

public interface IMapRoutingService
{
    Task<MapRoutingResult> GetDrivingRouteAsync(IReadOnlyList<MapGeoPoint> waypoints, CancellationToken cancellationToken = default);
}

public sealed class MapRoutingService(HttpClient httpClient) : IMapRoutingService
{
    internal const int SnapRadiusMeters = 10_000;

    public async Task<MapRoutingResult> GetDrivingRouteAsync(
        IReadOnlyList<MapGeoPoint> waypoints,
        CancellationToken cancellationToken = default)
    {
        if (waypoints.Count < 2)
            return Fallback(waypoints);

        var full = await TryRouteAsync(waypoints, cancellationToken);
        if (full is not null)
            return full;

        return await RouteByLegsAsync(waypoints, cancellationToken);
    }

    internal static string BuildRouteUrl(IReadOnlyList<MapGeoPoint> waypoints)
    {
        var coords = string.Join(";", waypoints.Select(FormatCoord));
        var radiuses = string.Join(";", Enumerable.Repeat(SnapRadiusMeters.ToString(CultureInfo.InvariantCulture), waypoints.Count));
        return $"https://router.project-osrm.org/route/v1/driving/{coords}?overview=full&geometries=geojson&radiuses={radiuses}";
    }

    private async Task<MapRoutingResult> RouteByLegsAsync(
        IReadOnlyList<MapGeoPoint> waypoints,
        CancellationToken cancellationToken)
    {
        var polyline = new List<MapGeoPoint>();
        var distance = 0d;
        var duration = 0d;
        var anyFallback = false;

        for (var i = 0; i < waypoints.Count - 1; i++)
        {
            var from = waypoints[i];
            var to = waypoints[i + 1];
            var leg = await TryRouteAsync([from, to], cancellationToken);
            if (leg is not null)
            {
                AppendPolyline(polyline, leg.Polyline);
                distance += leg.DistanceMeters;
                duration += leg.DurationSeconds;
                continue;
            }

            anyFallback = true;
            if (polyline.Count == 0)
                polyline.Add(from);
            polyline.Add(to);
        }

        if (polyline.Count < 2)
            return Fallback(waypoints);

        return new MapRoutingResult
        {
            DistanceMeters = distance,
            DurationSeconds = duration,
            Polyline = polyline,
            UsedFallback = anyFallback
        };
    }

    private async Task<MapRoutingResult?> TryRouteAsync(
        IReadOnlyList<MapGeoPoint> waypoints,
        CancellationToken cancellationToken)
    {
        var url = BuildRouteUrl(waypoints);

        try
        {
            using var response = await httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = doc.RootElement;
            if (!root.TryGetProperty("code", out var code) || code.GetString() != "Ok")
                return null;

            var route = root.GetProperty("routes")[0];
            var geometry = route.GetProperty("geometry").GetProperty("coordinates");
            var polyline = new List<MapGeoPoint>();
            foreach (var point in geometry.EnumerateArray())
            {
                polyline.Add(new MapGeoPoint
                {
                    Lon = point[0].GetDouble(),
                    Lat = point[1].GetDouble()
                });
            }

            if (polyline.Count < 2)
                return null;

            return new MapRoutingResult
            {
                DistanceMeters = route.GetProperty("distance").GetDouble(),
                DurationSeconds = route.GetProperty("duration").GetDouble(),
                Polyline = polyline,
                UsedFallback = false
            };
        }
        catch
        {
            return null;
        }
    }

    private static void AppendPolyline(List<MapGeoPoint> target, IReadOnlyList<MapGeoPoint> source)
    {
        if (source.Count == 0)
            return;

        if (target.Count == 0)
        {
            target.AddRange(source);
            return;
        }

        target.AddRange(source.Skip(1));
    }

    private static string FormatCoord(MapGeoPoint point) =>
        $"{point.Lon.ToString(CultureInfo.InvariantCulture)},{point.Lat.ToString(CultureInfo.InvariantCulture)}";

    private static MapRoutingResult Fallback(IReadOnlyList<MapGeoPoint> waypoints) =>
        new()
        {
            Polyline = waypoints.ToList(),
            UsedFallback = true
        };
}
