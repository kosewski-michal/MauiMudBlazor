using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Helpers;

public static class MapPlaceTypeHelper
{
    private static readonly Dictionary<string, string> SlugToTagName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["hotel"] = AppLabels.MapTypeHotel,
        ["plaza"] = AppLabels.MapTypeBeach,
        ["natura"] = AppLabels.MapTypeNature,
        ["miasto"] = AppLabels.MapTypeCity,
        ["atrakcja"] = AppLabels.MapTypeAttraction,
        ["muzeum"] = AppLabels.MapTypeMuseum,
        ["zamek"] = AppLabels.MapTypeCastle,
        ["jedzenie"] = AppLabels.MapTypeFood
    };

    private static readonly Dictionary<string, string> TagNameToSlugMap =
        SlugToTagName.ToDictionary(kvp => kvp.Value, kvp => kvp.Key, StringComparer.OrdinalIgnoreCase);

    public static readonly IReadOnlyList<string> FilterTagNames =
    [
        AppLabels.MapTypeBeach,
        AppLabels.MapTypeNature,
        AppLabels.MapTypeCity,
        AppLabels.MapTypeAttraction,
        AppLabels.MapTypeMuseum,
        AppLabels.MapTypeCastle,
        AppLabels.MapTypeFood,
        AppLabels.MapTypeHotel
    ];

    public static string SlugToTagNameOrDefault(string? slug) =>
        SlugToTagName.TryGetValue(slug?.Trim() ?? string.Empty, out var tagName)
            ? tagName
            : AppLabels.MapTypeAttraction;

    public static string? TagNameToSlug(string? tagName)
    {
        if (string.IsNullOrWhiteSpace(tagName))
            return null;

        return TagNameToSlugMap.TryGetValue(tagName.Trim(), out var slug) ? slug : null;
    }

    public static string NormalizeStoredPlaceType(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var trimmed = value.Trim();
        if (TagNameToSlugMap.ContainsKey(trimmed))
            return trimmed;

        return SlugToTagNameOrDefault(trimmed);
    }

    public static int GetCrowdingLevel(string? crowding) => crowding switch
    {
        MapTagVocabulary.CrowdingLow => 1,
        MapTagVocabulary.CrowdingModerate => 2,
        MapTagVocabulary.CrowdingHigh => 3,
        MapTagVocabulary.CrowdingVeryHigh => 4,
        _ => 0
    };

    public static int GetPriorityRank(string? priority) => priority switch
    {
        MapTagVocabulary.PriorityMust => 3,
        MapTagVocabulary.PriorityWorth => 2,
        MapTagVocabulary.PriorityOptional => 1,
        _ => 0
    };

    public static string GetPriorityLabel(string? priority) => priority switch
    {
        MapTagVocabulary.PriorityMust => AppLabels.MapPriorityMust,
        MapTagVocabulary.PriorityWorth => AppLabels.MapPriorityWorth,
        MapTagVocabulary.PriorityOptional => AppLabels.MapPriorityOptional,
        _ => string.Empty
    };

    public static Color GetPriorityColor(string? priority) => priority switch
    {
        MapTagVocabulary.PriorityMust => Color.Error,
        MapTagVocabulary.PriorityWorth => Color.Warning,
        MapTagVocabulary.PriorityOptional => Color.Info,
        _ => Color.Default
    };

    public static string GetCrowdingLabel(string? crowding) => crowding switch
    {
        MapTagVocabulary.CrowdingLow => AppLabels.MapCrowdingLow,
        MapTagVocabulary.CrowdingModerate => AppLabels.MapCrowdingModerate,
        MapTagVocabulary.CrowdingHigh => AppLabels.MapCrowdingHigh,
        MapTagVocabulary.CrowdingVeryHigh => AppLabels.MapCrowdingVeryHigh,
        _ => string.Empty
    };

    public static string GetParkingLabel(string? parking) => parking switch
    {
        MapTagVocabulary.ParkingFree => AppLabels.MapParkingFree,
        MapTagVocabulary.ParkingPartiallyFree => AppLabels.MapParkingPartiallyFree,
        MapTagVocabulary.ParkingPaid => AppLabels.MapParkingPaid,
        MapTagVocabulary.ParkingDifficult => AppLabels.MapParkingDifficult,
        _ => string.Empty
    };
}

