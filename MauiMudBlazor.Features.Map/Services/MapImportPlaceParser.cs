using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal static class MapImportPlaceParser
{
    public static MapPlace BuildNewPlaceEntity(
        JsonElement item,
        string dataDir,
        string country,
        string region,
        bool isBase,
        string slug,
        string? name)
    {
        var details = BuildDetails(item, dataDir);
        return new MapPlace
        {
            Id = Guid.NewGuid(),
            CreatedAtUtc = DateTime.UtcNow,
            Name = name ?? slug,
            Latitude = MapImportJson.GetDouble(item, "lat") ?? 0,
            Longitude = MapImportJson.GetDouble(item, "lon") ?? 0,
            Country = country,
            Region = region,
            PlaceType = MapPlaceTypeHelper.SlugToTagNameOrDefault(MapPlaceTagHelper.GetMainTagSlugFromImportItem(item)),
            Rating = MapImportJson.GetDouble(item, "ocena"),
            TagsJson = MapPlaceTagHelper.SerializeTags(MapPlaceTagHelper.BuildTagsFromImportItem(item)),
            ExternalSlug = slug,
            IsBase = isBase || string.Equals(slug, MapTripStopHelper.BaseSlug, StringComparison.OrdinalIgnoreCase),
            DetailsJson = JsonSerializer.Serialize(details, MapJsonOptions.Default),
            ModifiedAtUtc = DateTime.UtcNow,
            IsRemoved = false
        };
    }

    public static void ApplyOverwrite(
        MapPlace existing,
        JsonElement item,
        string dataDir,
        string country,
        string region,
        bool isBase,
        string slug)
    {
        var previousDetails = MapPlaceMapper.DeserializeDetails(existing.DetailsJson);
        var details = BuildDetails(item, dataDir);
        details.UserNote = previousDetails.UserNote;
        details.IsStarred = previousDetails.IsStarred;
        var tags = MapPlaceTagHelper.SyncStarredTag(MapPlaceTagHelper.BuildTagsFromImportItem(item), details.IsStarred);

        existing.Name = MapImportJson.GetString(item, "nazwa") ?? existing.Name;
        existing.Latitude = MapImportJson.GetDouble(item, "lat") ?? existing.Latitude;
        existing.Longitude = MapImportJson.GetDouble(item, "lon") ?? existing.Longitude;
        existing.Country = country;
        existing.Region = region;
        existing.PlaceType = MapPlaceTypeHelper.SlugToTagNameOrDefault(MapPlaceTagHelper.GetMainTagSlugFromImportItem(item));
        existing.Rating = MapImportJson.GetDouble(item, "ocena");
        existing.TagsJson = MapPlaceTagHelper.SerializeTags(tags);
        existing.ExternalSlug = string.IsNullOrWhiteSpace(slug) ? existing.ExternalSlug : slug;
        existing.IsBase = isBase || string.Equals(slug, MapTripStopHelper.BaseSlug, StringComparison.OrdinalIgnoreCase);
        existing.DetailsJson = JsonSerializer.Serialize(details, MapJsonOptions.Default);
        existing.ModifiedAtUtc = DateTime.UtcNow;
    }

    public static MapPlaceDetails BuildDetails(JsonElement item, string dataDir)
    {
        var rawPhotos = MapImportJson.ReadStringArray(item, "zdjecia");
        var details = new MapPlaceDetails
        {
            Description = MapImportJson.GetString(item, "opis"),
            PhotoUrls = MapPhotoUrlHelper.NormalizePhotoUrls(rawPhotos, dataDir),
            MapsUrl = MapImportJson.GetString(item, "maps_url"),
            CrowdingDescription = MapImportJson.GetString(item, "zatloczenie_opis"),
            ParkingDescription = MapImportJson.GetString(item, "parkowanie_opis"),
            DriveKm = MapImportJson.GetDouble(item, "dojazd_km"),
            DriveMinutes = MapImportJson.GetInt32(item, "dojazd_min")
        };

        if (item.TryGetProperty("autobus", out var busEl) && busEl.ValueKind == JsonValueKind.Object)
        {
            details.Bus = new MapPlaceBusInfo
            {
                Available = MapImportJson.GetBoolean(busEl, "dostepny"),
                Transfers = MapImportJson.GetInt32(busEl, "przesiadki") ?? 0,
                TimeMinutes = MapImportJson.GetInt32(busEl, "czas_min"),
                Description = MapImportJson.GetString(busEl, "opis"),
                TicketEur = MapImportJson.GetDecimal(busEl, "bilet_eur"),
                TicketNotes = MapImportJson.GetString(busEl, "bilet_uwagi")
            };
        }

        if (item.TryGetProperty("piesza_wycieczka", out var hikeEl) && hikeEl.ValueKind == JsonValueKind.Object)
        {
            details.Hike = new MapPlaceHikeInfo
            {
                Possible = MapImportJson.GetBoolean(hikeEl, "mozliwa"),
                BusAndHike = MapImportJson.GetBoolean(hikeEl, "autobus_i_pieszo"),
                TimeDescription = MapImportJson.GetString(hikeEl, "czas_opis"),
                Difficulty = MapImportJson.GetString(hikeEl, "trudnosc"),
                Description = MapImportJson.GetString(hikeEl, "opis")
            };
        }

        return details;
    }
}
