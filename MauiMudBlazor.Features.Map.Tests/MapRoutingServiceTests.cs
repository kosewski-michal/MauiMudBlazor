using System.Net;
using System.Text;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Features.Map.Services;

namespace MauiMudBlazor.Features.Map.Tests;

public sealed class MapRoutingServiceTests
{
    [Fact]
    public void BuildRouteUrl_IncludesRadiusesForEachWaypoint()
    {
        var waypoints = new[]
        {
            new MapGeoPoint { Lat = 39.57, Lon = 2.65 },
            new MapGeoPoint { Lat = 39.60, Lon = 3.01 }
        };

        var url = MapRoutingService.BuildRouteUrl(waypoints);

        Assert.Contains("/route/v1/driving/2.65,39.57;3.01,39.6?", url);
        Assert.Contains("overview=full", url);
        Assert.Contains("geometries=geojson", url);
        Assert.Contains("radiuses=10000;10000", url);
    }

    [Fact]
    public async Task GetDrivingRouteAsync_ReturnsOsrmPolyline_WhenFullRouteSucceeds()
    {
        var handler = new StubOsrmHandler((uri, _) =>
        {
            Assert.Contains("radiuses=10000;10000", uri.Query);
            return OsrmOk(
                distance: 12000,
                duration: 900,
                coords: [[2.65, 39.57], [2.80, 39.58], [3.01, 39.60]]);
        });

        var result = await CreateService(handler).GetDrivingRouteAsync(TwoWaypoints());

        Assert.False(result.UsedFallback);
        Assert.Equal(12000, result.DistanceMeters);
        Assert.Equal(900, result.DurationSeconds);
        Assert.Equal(3, result.Polyline.Count);
        Assert.Equal(2.80, result.Polyline[1].Lon);
        Assert.Equal(39.58, result.Polyline[1].Lat);
    }

    [Fact]
    public async Task GetDrivingRouteAsync_StitchesLegs_WhenFullRouteFails()
    {
        var handler = new StubOsrmHandler((uri, _) =>
        {
            var waypointCount = CountWaypoints(uri);
            if (waypointCount > 2)
                return OsrmCode("NoRoute");

            if (uri.AbsolutePath.Contains("2.65,39.57;3.01,39.6", StringComparison.Ordinal))
            {
                return OsrmOk(4000, 300, [[2.65, 39.57], [2.80, 39.58], [3.01, 39.60]]);
            }

            return OsrmOk(5000, 400, [[3.01, 39.60], [3.10, 39.70], [3.20, 39.80]]);
        });

        var waypoints = new[]
        {
            new MapGeoPoint { Lat = 39.57, Lon = 2.65 },
            new MapGeoPoint { Lat = 39.60, Lon = 3.01 },
            new MapGeoPoint { Lat = 39.80, Lon = 3.20 }
        };

        var result = await CreateService(handler).GetDrivingRouteAsync(waypoints);

        Assert.False(result.UsedFallback);
        Assert.Equal(9000, result.DistanceMeters);
        Assert.Equal(700, result.DurationSeconds);
        Assert.Equal(5, result.Polyline.Count);
        Assert.Equal(2.65, result.Polyline[0].Lon);
        Assert.Equal(3.20, result.Polyline[^1].Lon);
    }

    [Fact]
    public async Task GetDrivingRouteAsync_UsesStraightFallback_WhenAllRequestsFail()
    {
        var handler = new StubOsrmHandler((_, _) => OsrmCode("NoRoute"));
        var waypoints = TwoWaypoints();

        var result = await CreateService(handler).GetDrivingRouteAsync(waypoints);

        Assert.True(result.UsedFallback);
        Assert.Equal(2, result.Polyline.Count);
        Assert.Equal(waypoints[0].Lat, result.Polyline[0].Lat);
        Assert.Equal(waypoints[1].Lon, result.Polyline[1].Lon);
    }

    [Fact]
    public async Task GetDrivingRouteAsync_MarksPartialFallback_WhenOneLegFails()
    {
        var handler = new StubOsrmHandler((uri, _) =>
        {
            if (CountWaypoints(uri) > 2)
                return OsrmCode("NoRoute");

            if (uri.AbsolutePath.Contains("2.65,39.57;3.01,39.6", StringComparison.Ordinal))
                return OsrmOk(4000, 300, [[2.65, 39.57], [3.01, 39.60]]);

            return OsrmCode("NoSegment");
        });

        var waypoints = new[]
        {
            new MapGeoPoint { Lat = 39.57, Lon = 2.65 },
            new MapGeoPoint { Lat = 39.60, Lon = 3.01 },
            new MapGeoPoint { Lat = 39.80, Lon = 3.20 }
        };

        var result = await CreateService(handler).GetDrivingRouteAsync(waypoints);

        Assert.True(result.UsedFallback);
        Assert.Equal(4000, result.DistanceMeters);
        Assert.Equal(3, result.Polyline.Count);
        Assert.Equal(3.20, result.Polyline[^1].Lon);
        Assert.Equal(39.80, result.Polyline[^1].Lat);
    }

    private static MapRoutingService CreateService(HttpMessageHandler handler) =>
        new(new HttpClient(handler));

    private static MapGeoPoint[] TwoWaypoints() =>
    [
        new MapGeoPoint { Lat = 39.57, Lon = 2.65 },
        new MapGeoPoint { Lat = 39.60, Lon = 3.01 }
    ];

    private static int CountWaypoints(Uri uri)
    {
        var path = uri.AbsolutePath;
        var coords = path[(path.LastIndexOf('/') + 1)..];
        return coords.Count(c => c == ';') + 1;
    }

    private static HttpResponseMessage OsrmOk(double distance, double duration, double[][] coords)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var coordJson = string.Join(",", coords.Select(c => $"[{c[0].ToString(inv)},{c[1].ToString(inv)}]"));
        var json =
            "{\"code\":\"Ok\",\"routes\":[{\"distance\":" + distance.ToString(inv) +
            ",\"duration\":" + duration.ToString(inv) +
            ",\"geometry\":{\"coordinates\":[" + coordJson + "]}}]}";
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    private static HttpResponseMessage OsrmCode(string code) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"code\":\"" + code + "\"}", Encoding.UTF8, "application/json")
        };

    private sealed class StubOsrmHandler(Func<Uri, HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request.RequestUri!, request));
    }
}
