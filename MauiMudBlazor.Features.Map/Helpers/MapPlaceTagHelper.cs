using System.Text.Json;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Helpers;

public static class MapPlaceTagHelper
{
    public const string PriorityPrefix = "priorytet:";
    public const string CrowdingPrefix = "zatloczenie:";
    public const string ParkingPrefix = "parkowanie:";
    public const string BusTag = "autobus";
    public const string CarTag = "samochod";
    public const string HikeTag = "piesza";
    public const string BusHikeTag = "autobus-i-pieszo";
    public const string StarredTag = "gwiazdka";

    public static List<string> ParseTagsJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, MapJsonOptions.Default)?
                       .Where(t => !string.IsNullOrWhiteSpace(t))
                       .Select(t => t.Trim())
                       .Distinct(StringComparer.OrdinalIgnoreCase)
                       .ToList()
                   ?? [];
        }
        catch
        {
            return [];
        }
    }

    public static string SerializeTags(IEnumerable<string> tags) =>
        JsonSerializer.Serialize(tags.Distinct(StringComparer.OrdinalIgnoreCase).ToList(), MapJsonOptions.Default);

    public static List<string> BuildTagsFromImportItem(JsonElement item)
    {
        if (item.TryGetProperty("tagi", out var tagiEl) && tagiEl.ValueKind == JsonValueKind.Array)
        {
            var tags = tagiEl.EnumerateArray()
                .Select(t => t.GetString()?.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Select(t => t!)
                .ToList();

            if (tags.Count > 0)
                return NormalizeTags(tags);
        }

        return BuildTagsFromLegacyImportFields(item);
    }

    public static List<string> BuildTagsFromLegacyImportFields(JsonElement item) =>
        BuildTagsFromJsonElement(item);

    public static List<string> BuildTagsFromLegacyDetailsJson(string detailsJson, bool isStarred = false)
    {
        if (string.IsNullOrWhiteSpace(detailsJson))
            return isStarred ? [StarredTag] : [];

        try
        {
            using var doc = JsonDocument.Parse(detailsJson);
            var tags = BuildTagsFromJsonElement(doc.RootElement);
            if (isStarred && !tags.Contains(StarredTag, StringComparer.OrdinalIgnoreCase))
                tags.Add(StarredTag);
            return tags;
        }
        catch
        {
            return isStarred ? [StarredTag] : [];
        }
    }

    private static List<string> BuildTagsFromJsonElement(JsonElement item)
    {
        var tags = new List<string>();

        var priority = GetJsonString(item, "priorytet") ?? GetJsonString(item, "Priority");
        if (!string.IsNullOrWhiteSpace(priority))
            tags.Add(PriorityPrefix + priority.Trim());

        var crowding = GetJsonString(item, "zatloczenie") ?? GetJsonString(item, "Crowding");
        if (!string.IsNullOrWhiteSpace(crowding))
            tags.Add(CrowdingPrefix + crowding.Trim());

        var parking = GetJsonString(item, "parkowanie") ?? GetJsonString(item, "Parking");
        if (!string.IsNullOrWhiteSpace(parking))
            tags.Add(ParkingPrefix + parking.Trim());

        if (item.TryGetProperty("autobus", out var busPl) && busPl.ValueKind == JsonValueKind.Object)
            AppendBusTags(tags, busPl);
        else if (item.TryGetProperty("Bus", out var busEn) && busEn.ValueKind == JsonValueKind.Object)
            AppendBusTags(tags, busEn);

        AppendCarTagFromImport(tags, item);

        if (item.TryGetProperty("piesza_wycieczka", out var hikePl) && hikePl.ValueKind == JsonValueKind.Object)
            AppendHikeTags(tags, hikePl);
        else if (item.TryGetProperty("Hike", out var hikeEn) && hikeEn.ValueKind == JsonValueKind.Object)
            AppendHikeTags(tags, hikeEn);

        return NormalizeTags(tags);
    }

    private static void AppendBusTags(List<string> tags, JsonElement busEl)
    {
        var available = busEl.TryGetProperty("dostepny", out var avPl) && avPl.GetBoolean()
                        || busEl.TryGetProperty("Available", out var avEn) && avEn.GetBoolean();
        if (!available)
            return;

        tags.Add(BusTag);
        if (busEl.TryGetProperty("przesiadki", out var trPl) && trPl.TryGetInt32(out var transfersPl))
            tags.Add(GetBusTransfersTag(transfersPl));
        else if (busEl.TryGetProperty("Transfers", out var trEn) && trEn.TryGetInt32(out var transfersEn))
            tags.Add(GetBusTransfersTag(transfersEn));
    }

    private static void AppendCarTagFromImport(List<string> tags, JsonElement item)
    {
        if (tags.Any(t => string.Equals(t, CarTag, StringComparison.OrdinalIgnoreCase)))
            return;

        if (tags.Any(t => string.Equals(t, BusTag, StringComparison.OrdinalIgnoreCase)))
            return;

        if (!item.TryGetProperty("autobus", out var busEl) || busEl.ValueKind != JsonValueKind.Object)
            return;

        var available = busEl.TryGetProperty("dostepny", out var avPl) && avPl.GetBoolean()
                        || busEl.TryGetProperty("Available", out var avEn) && avEn.GetBoolean();
        if (available)
            return;

        var description = GetJsonString(busEl, "opis") ?? GetJsonString(busEl, "Description") ?? string.Empty;
        if (description.Contains("samochod", StringComparison.OrdinalIgnoreCase)
            || description.Contains("samochodem", StringComparison.OrdinalIgnoreCase)
            || description.Contains("Brak sensownego autobusu", StringComparison.OrdinalIgnoreCase)
            || description.Contains("Brak połączenia autobusowego", StringComparison.OrdinalIgnoreCase)
            || description.Contains("Brak przystanku", StringComparison.OrdinalIgnoreCase)
            || description.Contains("Tylko samochodem", StringComparison.OrdinalIgnoreCase))
        {
            tags.Add(CarTag);
        }
    }

    public static bool HasCar(IReadOnlyList<string> tags) =>
        tags.Any(t => string.Equals(t, CarTag, StringComparison.OrdinalIgnoreCase));

    private static void AppendHikeTags(List<string> tags, JsonElement hikeEl)
    {
        var possible = hikeEl.TryGetProperty("mozliwa", out var mpPl) && mpPl.GetBoolean()
                       || hikeEl.TryGetProperty("Possible", out var mpEn) && mpEn.GetBoolean();
        if (possible)
            tags.Add(HikeTag);

        var busHike = hikeEl.TryGetProperty("autobus_i_pieszo", out var bhPl) && bhPl.GetBoolean()
                      || hikeEl.TryGetProperty("BusAndHike", out var bhEn) && bhEn.GetBoolean();
        if (busHike)
            tags.Add(BusHikeTag);
    }

    public static double? TryParseLegacyRating(string detailsJson)
    {
        if (string.IsNullOrWhiteSpace(detailsJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(detailsJson);
            if (doc.RootElement.TryGetProperty("Rating", out var ratingEl) && ratingEl.ValueKind == JsonValueKind.Number)
                return ratingEl.GetDouble();
        }
        catch
        {
            // ignored
        }

        return null;
    }

    public static List<string> SyncStarredTag(IEnumerable<string> tags, bool isStarred)
    {
        var result = tags
            .Where(t => !string.Equals(t, StarredTag, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (isStarred)
            result.Add(StarredTag);
        return NormalizeTags(result);
    }

    public static string? GetMainTagSlugFromImportItem(JsonElement item) =>
        GetJsonString(item, "tag_glowny") ?? GetJsonString(item, "kategoria");

    public static string GetBusTransfersTag(int transfers) => transfers switch
    {
        0 => MapTagVocabulary.BusTransfers0,
        1 => MapTagVocabulary.BusTransfers1,
        _ => MapTagVocabulary.BusTransfers2
    };

    public static string? GetPrioritySlug(IReadOnlyList<string> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.StartsWith(PriorityPrefix, StringComparison.OrdinalIgnoreCase))
                return tag[PriorityPrefix.Length..];
        }

        return null;
    }

    public static string? GetCrowdingSlug(IReadOnlyList<string> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.StartsWith(CrowdingPrefix, StringComparison.OrdinalIgnoreCase))
                return tag[CrowdingPrefix.Length..];
        }

        return null;
    }

    public static string? GetParkingSlug(IReadOnlyList<string> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.StartsWith(ParkingPrefix, StringComparison.OrdinalIgnoreCase))
                return tag[ParkingPrefix.Length..];
        }

        return null;
    }

    public static int GetCrowdingLevelFromTags(IReadOnlyList<string> tags) =>
        MapPlaceTypeHelper.GetCrowdingLevel(GetCrowdingSlug(tags));

    public static int GetPriorityRankFromTags(IReadOnlyList<string> tags) =>
        MapPlaceTypeHelper.GetPriorityRank(GetPrioritySlug(tags));

    public static bool HasFreeParking(IReadOnlyList<string> tags) =>
        tags.Any(t => string.Equals(t, ParkingPrefix + MapTagVocabulary.ParkingFree, StringComparison.OrdinalIgnoreCase));

    public static bool HasStarred(IReadOnlyList<string> tags) =>
        tags.Any(t => string.Equals(t, StarredTag, StringComparison.OrdinalIgnoreCase));

    public static bool HasBusHike(IReadOnlyList<string> tags) =>
        tags.Any(t => string.Equals(t, BusHikeTag, StringComparison.OrdinalIgnoreCase));

    public static bool HasBus(IReadOnlyList<string> tags) =>
        tags.Any(t => string.Equals(t, BusTag, StringComparison.OrdinalIgnoreCase));

    public static int? GetBusTransfersFromTags(IReadOnlyList<string> tags)
    {
        foreach (var tag in tags)
        {
            if (string.Equals(tag, MapTagVocabulary.BusTransfers0, StringComparison.OrdinalIgnoreCase))
                return 0;
            if (string.Equals(tag, MapTagVocabulary.BusTransfers1, StringComparison.OrdinalIgnoreCase))
                return 1;
            if (string.Equals(tag, MapTagVocabulary.BusTransfers2, StringComparison.OrdinalIgnoreCase))
                return 2;
        }

        return null;
    }

    public static string GetDisplayLabel(string tagSlug)
    {
        if (tagSlug.StartsWith(PriorityPrefix, StringComparison.OrdinalIgnoreCase))
            return MapPlaceTypeHelper.GetPriorityLabel(tagSlug[PriorityPrefix.Length..]);

        if (tagSlug.StartsWith(CrowdingPrefix, StringComparison.OrdinalIgnoreCase))
            return MapPlaceTypeHelper.GetCrowdingLabel(tagSlug[CrowdingPrefix.Length..]);

        if (tagSlug.StartsWith(ParkingPrefix, StringComparison.OrdinalIgnoreCase))
            return MapPlaceTypeHelper.GetParkingLabel(tagSlug[ParkingPrefix.Length..]);

        return tagSlug switch
        {
            BusTag => AppLabels.MapFilterBusYes,
            CarTag => AppLabels.MapFilterCarOnly,
            MapTagVocabulary.BusTransfers0 => AppLabels.MapFilterBusMax0,
            MapTagVocabulary.BusTransfers1 => AppLabels.MapFilterBusMax1,
            MapTagVocabulary.BusTransfers2 => AppLabels.MapFilterBusMax2,
            HikeTag => AppLabels.MapFilterHike,
            BusHikeTag => AppLabels.MapFilterBusHike,
            StarredTag => AppLabels.MapFilterStarred,
            _ => tagSlug
        };
    }

    public static MudBlazor.Color? GetDisplayColor(string tagSlug)
    {
        if (tagSlug.StartsWith(PriorityPrefix, StringComparison.OrdinalIgnoreCase))
            return MapPlaceTypeHelper.GetPriorityColor(tagSlug[PriorityPrefix.Length..]);

        if (string.Equals(tagSlug, ParkingPrefix + MapTagVocabulary.ParkingFree, StringComparison.OrdinalIgnoreCase))
            return MudBlazor.Color.Success;

        if (string.Equals(tagSlug, BusTag, StringComparison.OrdinalIgnoreCase)
            || tagSlug.StartsWith("autobus:", StringComparison.OrdinalIgnoreCase))
            return MudBlazor.Color.Info;

        if (string.Equals(tagSlug, CarTag, StringComparison.OrdinalIgnoreCase))
            return MudBlazor.Color.Default;

        if (string.Equals(tagSlug, BusHikeTag, StringComparison.OrdinalIgnoreCase))
            return MudBlazor.Color.Info;

        if (string.Equals(tagSlug, StarredTag, StringComparison.OrdinalIgnoreCase))
            return MudBlazor.Color.Warning;

        return null;
    }

    public static List<string> ApplyOptionalTagSlugs(IEnumerable<string> selectedSlugs)
    {
        var allowed = GetOptionalTagOptions().Select(o => o.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return NormalizeTags(selectedSlugs.Where(s => allowed.Contains(s)));
    }

    public static IReadOnlyList<string> GetOptionalTagSlugs(IReadOnlyList<string> tags)
    {
        var allowed = GetOptionalTagOptions().Select(o => o.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return tags.Where(t => allowed.Contains(t)).ToList();
    }

    public static IReadOnlyList<(string Slug, string Label)> GetOptionalTagOptions() =>
    [
        (PriorityPrefix + MapTagVocabulary.PriorityMust, AppLabels.MapPriorityMust),
        (PriorityPrefix + MapTagVocabulary.PriorityWorth, AppLabels.MapPriorityWorth),
        (PriorityPrefix + MapTagVocabulary.PriorityOptional, AppLabels.MapPriorityOptional),
        (CrowdingPrefix + MapTagVocabulary.CrowdingLow, AppLabels.MapCrowdingLow),
        (CrowdingPrefix + MapTagVocabulary.CrowdingModerate, AppLabels.MapCrowdingModerate),
        (CrowdingPrefix + MapTagVocabulary.CrowdingHigh, AppLabels.MapCrowdingHigh),
        (CrowdingPrefix + MapTagVocabulary.CrowdingVeryHigh, AppLabels.MapCrowdingVeryHigh),
        (ParkingPrefix + MapTagVocabulary.ParkingFree, AppLabels.MapParkingFree),
        (ParkingPrefix + MapTagVocabulary.ParkingPartiallyFree, AppLabels.MapParkingPartiallyFree),
        (ParkingPrefix + MapTagVocabulary.ParkingPaid, AppLabels.MapParkingPaid),
        (ParkingPrefix + MapTagVocabulary.ParkingDifficult, AppLabels.MapParkingDifficult),
        (BusTag, AppLabels.MapFilterBusYes),
        (MapTagVocabulary.BusTransfers0, AppLabels.MapFilterBusMax0),
        (MapTagVocabulary.BusTransfers1, AppLabels.MapFilterBusMax1),
        (MapTagVocabulary.BusTransfers2, AppLabels.MapFilterBusMax2),
        (CarTag, AppLabels.MapFilterCarOnly),
        (HikeTag, AppLabels.MapFilterHike),
        (BusHikeTag, AppLabels.MapFilterBusHike),
        (StarredTag, AppLabels.MapFilterStarred)
    ];

    public static List<string> SetPriorityTag(IReadOnlyList<string> tags, string? prioritySlug)
    {
        var result = tags.Where(t => !t.StartsWith(PriorityPrefix, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(prioritySlug))
            result.Add(PriorityPrefix + prioritySlug.Trim());
        return NormalizeTags(result);
    }

    public static List<string> SetCrowdingTag(IReadOnlyList<string> tags, string? crowdingSlug)
    {
        var result = tags.Where(t => !t.StartsWith(CrowdingPrefix, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(crowdingSlug))
            result.Add(CrowdingPrefix + crowdingSlug.Trim());
        return NormalizeTags(result);
    }

    public static List<string> SetParkingTag(IReadOnlyList<string> tags, string? parkingSlug)
    {
        var result = tags.Where(t => !t.StartsWith(ParkingPrefix, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!string.IsNullOrWhiteSpace(parkingSlug))
            result.Add(ParkingPrefix + parkingSlug.Trim());
        return NormalizeTags(result);
    }

    public static List<string> ResolveTags(IReadOnlyList<string> storedTags, string? detailsJson = null, bool isStarred = false)
    {
        if (storedTags.Count > 0)
            return storedTags.ToList();

        return string.IsNullOrWhiteSpace(detailsJson)
            ? isStarred ? [StarredTag] : []
            : BuildTagsFromLegacyDetailsJson(detailsJson, isStarred);
    }

    private static List<string> NormalizeTags(IEnumerable<string> tags) =>
        tags.Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static string? GetJsonString(JsonElement parent, string property) =>
        parent.TryGetProperty(property, out var el) && el.ValueKind == JsonValueKind.String
            ? el.GetString()
            : null;
}
