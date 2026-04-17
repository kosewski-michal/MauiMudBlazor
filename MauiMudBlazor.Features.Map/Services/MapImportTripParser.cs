using System.Text.Json;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal static class MapImportTripParser
{
    public static async Task<MapTripDetails> BuildDetailsAsync(
        JsonElement tripEl,
        string dataDir,
        IReadOnlyDictionary<string, Guid> slugToId,
        JsonElement? trasyRoot,
        CancellationToken ct)
    {
        var stopSlugs = MapImportJson.ReadStringArray(tripEl, "stopnie");
        var details = new MapTripDetails
        {
            Description = MapImportJson.GetString(tripEl, "opis"),
            StopSlugs = stopSlugs,
            StopPlaceIds = MapTripStopHelper.ResolveStopIds(stopSlugs, slugToId),
            TotalKm = MapImportJson.GetDouble(tripEl, "km_lacznie") ?? 0,
            DriveMinutes = MapImportJson.GetInt32(tripEl, "czas_jazdy_min") ?? 0,
            DayDurationDescription = MapImportJson.GetString(tripEl, "czas_dnia_opis"),
            RoadQuality = MapImportJson.GetString(tripEl, "drogi"),
            RoadQualityDescription = MapImportJson.GetString(tripEl, "drogi_opis"),
            Fees = MapImportJson.GetString(tripEl, "oplaty"),
            FeesDescription = MapImportJson.GetString(tripEl, "oplaty_opis"),
            Tips = MapImportJson.GetString(tripEl, "wskazowki")
        };

        if (tripEl.TryGetProperty("porownanie_itaka", out var itakaEl) &&
            itakaEl.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
        {
            details.ItakaComparisonJson = itakaEl.GetRawText();
        }

        if (tripEl.TryGetProperty("trasa_plik", out var routeFileEl))
        {
            var routeFile = routeFileEl.GetString();
            if (!string.IsNullOrWhiteSpace(routeFile))
            {
                details.RoutePolyline = trasyRoot is JsonElement trasy
                    ? LoadRouteFromBundle(trasy, routeFile)
                    : await LoadRoutePolylineAsync(Path.Combine(dataDir, "trasy", routeFile), ct);
                details.RoutePolylineImported = details.RoutePolyline.Count >= 2;
            }
        }

        if (tripEl.TryGetProperty("etapy", out var etapy) && etapy.ValueKind == JsonValueKind.Array)
        {
            foreach (var stage in etapy.EnumerateArray())
            {
                details.Stages.Add(new MapTripStage
                {
                    PlaceSlug = MapImportJson.GetString(stage, "id"),
                    Time = MapImportJson.GetString(stage, "czas"),
                    Description = MapImportJson.GetString(stage, "opis")
                });
            }
        }

        return details;
    }

    private static List<MapGeoPoint> LoadRouteFromBundle(JsonElement trasyRoot, string routeFile)
    {
        if (!trasyRoot.TryGetProperty(routeFile, out var routeEl))
            return [];

        if (!routeEl.TryGetProperty("punkty", out var points) || points.ValueKind != JsonValueKind.Array)
            return [];

        return points.EnumerateArray()
            .Select(p => new MapGeoPoint { Lat = p[0].GetDouble(), Lon = p[1].GetDouble() })
            .ToList();
    }

    private static async Task<List<MapGeoPoint>> LoadRoutePolylineAsync(string routePath, CancellationToken ct)
    {
        if (!File.Exists(routePath))
            return [];

        await using var stream = File.OpenRead(routePath);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        if (!doc.RootElement.TryGetProperty("punkty", out var points) || points.ValueKind != JsonValueKind.Array)
            return [];

        return points.EnumerateArray()
            .Select(p => new MapGeoPoint { Lat = p[0].GetDouble(), Lon = p[1].GetDouble() })
            .ToList();
    }
}
