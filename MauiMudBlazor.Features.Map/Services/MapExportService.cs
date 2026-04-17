using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Services;

public interface IMapExportService
{
    Task<MapExportResult> ExportToDirectoryAsync(string directoryPath, CancellationToken cancellationToken = default);
}

public sealed class MapExportService(
    IMapPlaceRepository placeRepository,
    IMapTripRepository tripRepository) : IMapExportService
{
    public async Task<MapExportResult> ExportToDirectoryAsync(string directoryPath, CancellationToken cancellationToken = default)
    {
        try
        {
            Directory.CreateDirectory(directoryPath);

            var places = await placeRepository.GetAllActiveAsync(cancellationToken);
            var trips = await tripRepository.GetAllActiveAsync(cancellationToken);

            var muzeumTag = AppLabels.MapTypeMuseum;
            var zamekTag = AppLabels.MapTypeCastle;

            var miejsca = places
                .Where(p => !p.IsBase)
                .Where(p => !string.Equals(p.PlaceType, muzeumTag, StringComparison.OrdinalIgnoreCase)
                            && !string.Equals(p.PlaceType, zamekTag, StringComparison.OrdinalIgnoreCase))
                .Select(ToExportPlace)
                .ToList();

            var muzea = places
                .Where(p => string.Equals(p.PlaceType, muzeumTag, StringComparison.OrdinalIgnoreCase))
                .Select(ToExportPlace)
                .ToList();

            var zamki = places
                .Where(p => string.Equals(p.PlaceType, zamekTag, StringComparison.OrdinalIgnoreCase))
                .Select(ToExportPlace)
                .ToList();

            var basePlace = places.FirstOrDefault(p => p.IsBase);
            if (basePlace is not null)
            {
                var meta = new Dictionary<string, object> { ["baza"] = ToExportPlace(basePlace) };
                await WriteJsonAsync(Path.Combine(directoryPath, "meta.json"), meta, cancellationToken);
            }

            await WriteJsonAsync(Path.Combine(directoryPath, "miejsca.json"), new { miejsca }, cancellationToken);

            if (muzea.Count > 0)
                await WriteJsonAsync(Path.Combine(directoryPath, "muzea.json"), new { muzea }, cancellationToken);

            if (zamki.Count > 0)
                await WriteJsonAsync(Path.Combine(directoryPath, "zamki.json"), new { zamki }, cancellationToken);

            var notes = places
                .Select(MapPlaceMapper.ToViewModel)
                .Where(p => !string.IsNullOrWhiteSpace(p.Details.UserNote) || p.Details.IsStarred)
                .ToDictionary(
                    p => p.ExternalSlug ?? p.Id.ToString("N"),
                    p => new Dictionary<string, object?>
                    {
                        ["note"] = p.Details.UserNote,
                        ["star"] = p.Details.IsStarred
                    });

            if (notes.Count > 0)
                await WriteJsonAsync(Path.Combine(directoryPath, "notatki.json"), new { miejsca = notes }, cancellationToken);

            var importedTrips = trips.Where(t => !t.IsCustom).Select(t => ToExportTrip(t, places)).ToList();
            var customTrips = trips.Where(t => t.IsCustom).Select(t => ToExportTrip(t, places)).ToList();

            if (importedTrips.Count > 0)
                await WriteJsonAsync(Path.Combine(directoryPath, "wycieczki.json"), new { wycieczki = importedTrips }, cancellationToken);

            if (customTrips.Count > 0)
                await WriteJsonAsync(Path.Combine(directoryPath, "wycieczki_wlasne.json"), new { wycieczki = customTrips }, cancellationToken);

            return new MapExportResult
            {
                Success = true,
                PlacesExported = places.Count,
                TripsExported = trips.Count,
                DirectoryPath = directoryPath
            };
        }
        catch (Exception ex)
        {
            return new MapExportResult { Success = false, ErrorMessage = ex.Message };
        }
    }

    private static object ToExportPlace(MapPlace entity)
    {
        var vm = MapPlaceMapper.ToViewModel(entity);
        var d = vm.Details;
        var result = new Dictionary<string, object?>
        {
            ["id"] = vm.ExternalSlug ?? vm.Id.ToString("N"),
            ["nazwa"] = vm.Name,
            ["lat"] = vm.Latitude,
            ["lon"] = vm.Longitude,
            ["kraj"] = vm.Country,
            ["region"] = vm.Region,
            ["tag_glowny"] = MapPlaceTypeHelper.TagNameToSlug(vm.PlaceType) ?? vm.PlaceType,
            ["tagi"] = vm.Tags,
            ["ocena"] = vm.Rating,
            ["opis"] = d.Description,
            ["zdjecia"] = d.PhotoUrls,
            ["maps_url"] = d.MapsUrl,
            ["zatloczenie_opis"] = d.CrowdingDescription,
            ["parkowanie_opis"] = d.ParkingDescription,
            ["dojazd_km"] = d.DriveKm,
            ["dojazd_min"] = d.DriveMinutes
        };

        if (d.Bus is not null)
        {
            result["autobus"] = new Dictionary<string, object?>
            {
                ["dostepny"] = d.Bus.Available,
                ["przesiadki"] = d.Bus.Transfers,
                ["czas_min"] = d.Bus.TimeMinutes,
                ["opis"] = d.Bus.Description,
                ["bilet_eur"] = d.Bus.TicketEur,
                ["bilet_uwagi"] = d.Bus.TicketNotes
            };
        }

        if (d.Hike is not null)
        {
            result["piesza_wycieczka"] = new Dictionary<string, object?>
            {
                ["mozliwa"] = d.Hike.Possible,
                ["autobus_i_pieszo"] = d.Hike.BusAndHike,
                ["czas_opis"] = d.Hike.TimeDescription,
                ["trudnosc"] = d.Hike.Difficulty,
                ["opis"] = d.Hike.Description
            };
        }

        return result;
    }

    private static object ToExportTrip(MapTrip entity, IReadOnlyList<MapPlace> places)
    {
        var vm = MapTripMapper.ToViewModel(entity);
        var d = vm.Details;
        var idToSlug = places.ToDictionary(p => p.Id, p => p.ExternalSlug ?? p.Id.ToString("N"));
        var stopSlugs = d.StopSlugs.Count > 0
            ? d.StopSlugs
            : d.StopPlaceIds.Select(id => idToSlug.GetValueOrDefault(id, id.ToString("N"))).ToList();

        var result = new Dictionary<string, object?>
        {
            ["id"] = vm.ExternalSlug ?? vm.Id.ToString("N"),
            ["nazwa"] = vm.Name,
            ["kraj"] = vm.Country,
            ["region"] = vm.Region,
            ["opis"] = d.Description,
            ["stopnie"] = stopSlugs,
            ["km_lacznie"] = d.TotalKm,
            ["czas_jazdy_min"] = d.DriveMinutes,
            ["czas_dnia_opis"] = d.DayDurationDescription,
            ["drogi"] = d.RoadQuality,
            ["drogi_opis"] = d.RoadQualityDescription,
            ["oplaty"] = d.Fees,
            ["oplaty_opis"] = d.FeesDescription,
            ["wskazowki"] = d.Tips
        };

        if (!string.IsNullOrWhiteSpace(d.ItakaComparisonJson))
            result["porownanie_itaka"] = JsonSerializer.Deserialize<object>(d.ItakaComparisonJson);

        if (d.Stages.Count > 0)
        {
            result["etapy"] = d.Stages.Select(s => new Dictionary<string, object?>
            {
                ["id"] = s.PlaceSlug,
                ["czas"] = s.Time,
                ["opis"] = s.Description
            }).ToList();
        }

        return result;
    }

    private static async Task WriteJsonAsync(string path, object payload, CancellationToken ct)
    {
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, payload, MapJsonOptions.Default, ct);
    }
}

public sealed class MapExportResult
{
    public bool Success { get; set; }

    public int PlacesExported { get; set; }

    public int TripsExported { get; set; }

    public string? DirectoryPath { get; set; }

    public string? ErrorMessage { get; set; }
}
