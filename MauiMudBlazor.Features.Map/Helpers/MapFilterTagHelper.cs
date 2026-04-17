using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Map.Helpers;

public enum MapFilterTagGroup
{
    Main,
    Optional
}

public sealed record MapFilterTagDefinition(
    string Id,
    string Label,
    MapFilterTagGroup Group,
    Color? MudColor = null,
    bool UseTagColorService = false);

public static class MapFilterTagHelper
{
    public const string TypePrefix = "type:";
    public const string PriorityPrefix = "priority:";
    public const string FlagPrefix = "flag:";
    public const string BusPrefix = "bus:";
    public const string CrowdingPrefix = "crowding:";

    public const string FlagFreeParking = "flag:free-parking";
    public const string FlagStarred = "flag:starred";
    public const string FlagBusHike = "flag:bus-hike";

    private static readonly IReadOnlyList<MapFilterTagDefinition> AllDefinitions = BuildDefinitions();
    private static readonly HashSet<string> AllTagIds = AllDefinitions
        .Select(d => d.Id)
        .ToHashSet(StringComparer.Ordinal);

    public static IReadOnlyList<MapFilterTagDefinition> GetMainTags() =>
        AllDefinitions.Where(d => d.Group == MapFilterTagGroup.Main).ToList();

    public static IReadOnlyList<MapFilterTagDefinition> GetOptionalTags() =>
        AllDefinitions.Where(d => d.Group == MapFilterTagGroup.Optional).ToList();

    public static IReadOnlyList<MapFilterTagDefinition> GetAllTags() => AllDefinitions;

    public static List<string> GetDefaultSelectedTags() =>
        AllDefinitions.Select(d => d.Id).ToList();

    public static bool IsDefaultSelection(IReadOnlyCollection<string> selectedTagIds) =>
        selectedTagIds.Count == AllTagIds.Count
        && AllTagIds.All(selectedTagIds.Contains);

    public static void ApplyToFilter(IReadOnlyCollection<string> tagIds, MapPlaceFilter filter)
    {
        filter.SelectedFilterTags.Clear();
        foreach (var id in tagIds)
            filter.SelectedFilterTags.Add(id);
    }

    public static bool MatchesFilter(MapPlaceViewModel place, MapPlaceFilter filter)
    {
        var selected = filter.SelectedFilterTags;
        if (selected.Count == 0 || IsDefaultSelection(selected))
            return true;

        foreach (var definition in AllDefinitions)
        {
            if (selected.Contains(definition.Id))
                continue;

            if (PlaceMatchesTag(place, definition.Id))
                return false;
        }

        return true;
    }

    public static List<string> ToggleTag(IReadOnlyCollection<string> current, string tagId)
    {
        if (!AllTagIds.Contains(tagId))
            return current.ToList();

        var set = new HashSet<string>(current, StringComparer.Ordinal);
        if (set.Contains(tagId))
            set.Remove(tagId);
        else
            set.Add(tagId);

        return set.ToList();
    }

    internal static bool PlaceMatchesTag(MapPlaceViewModel place, string tagId)
    {
        if (tagId.StartsWith(TypePrefix, StringComparison.Ordinal))
            return string.Equals(
                place.PlaceType,
                tagId[TypePrefix.Length..],
                StringComparison.OrdinalIgnoreCase);

        if (tagId.StartsWith(PriorityPrefix, StringComparison.Ordinal))
        {
            var prioritySlug = tagId[PriorityPrefix.Length..];
            return string.Equals(
                MapPlaceTagHelper.GetPrioritySlug(place.Tags),
                prioritySlug,
                StringComparison.OrdinalIgnoreCase);
        }

        if (string.Equals(tagId, FlagFreeParking, StringComparison.Ordinal))
            return MapPlaceTagHelper.HasFreeParking(place.Tags);

        if (string.Equals(tagId, FlagStarred, StringComparison.Ordinal))
            return place.Details.IsStarred || MapPlaceTagHelper.HasStarred(place.Tags);

        if (string.Equals(tagId, FlagBusHike, StringComparison.Ordinal))
            return MapPlaceTagHelper.HasBusHike(place.Tags);

        if (tagId.StartsWith(BusPrefix, StringComparison.Ordinal))
        {
            if (!MapPlaceTagHelper.HasBus(place.Tags))
                return false;

            var transfers = MapPlaceTagHelper.GetBusTransfersFromTags(place.Tags);
            return tagId[BusPrefix.Length..] switch
            {
                "tak" => true,
                "0" => transfers is 0,
                "1" => transfers is <= 1,
                "2" => transfers is <= 2,
                _ => false
            };
        }

        if (tagId.StartsWith(CrowdingPrefix, StringComparison.Ordinal)
            && int.TryParse(tagId[CrowdingPrefix.Length..], out var maxLevel))
        {
            var level = MapPlaceTagHelper.GetCrowdingLevelFromTags(place.Tags);
            return level > 0 && level <= maxLevel;
        }

        return false;
    }

    private static IReadOnlyList<MapFilterTagDefinition> BuildDefinitions()
    {
        var list = new List<MapFilterTagDefinition>();

        foreach (var typeName in MapPlaceTypeHelper.FilterTagNames)
            list.Add(new MapFilterTagDefinition(TypePrefix + typeName, typeName, MapFilterTagGroup.Main, UseTagColorService: true));

        list.Add(new MapFilterTagDefinition(PriorityPrefix + MapTagVocabulary.PriorityMust, AppLabels.MapPriorityMust, MapFilterTagGroup.Optional, MapPlaceTypeHelper.GetPriorityColor(MapTagVocabulary.PriorityMust)));
        list.Add(new MapFilterTagDefinition(PriorityPrefix + MapTagVocabulary.PriorityWorth, AppLabels.MapPriorityWorth, MapFilterTagGroup.Optional, MapPlaceTypeHelper.GetPriorityColor(MapTagVocabulary.PriorityWorth)));
        list.Add(new MapFilterTagDefinition(PriorityPrefix + MapTagVocabulary.PriorityOptional, AppLabels.MapPriorityOptional, MapFilterTagGroup.Optional, MapPlaceTypeHelper.GetPriorityColor(MapTagVocabulary.PriorityOptional)));

        list.Add(new MapFilterTagDefinition(FlagFreeParking, AppLabels.MapFilterFreeParking, MapFilterTagGroup.Optional, Color.Success));
        list.Add(new MapFilterTagDefinition(FlagStarred, AppLabels.MapFilterStarred, MapFilterTagGroup.Optional, Color.Warning));
        list.Add(new MapFilterTagDefinition(FlagBusHike, AppLabels.MapFilterBusHike, MapFilterTagGroup.Optional, Color.Info));

        list.Add(new MapFilterTagDefinition(BusPrefix + "tak", AppLabels.MapFilterBusYes, MapFilterTagGroup.Optional, Color.Info));
        list.Add(new MapFilterTagDefinition(BusPrefix + "0", AppLabels.MapFilterBusMax0, MapFilterTagGroup.Optional, Color.Info));
        list.Add(new MapFilterTagDefinition(BusPrefix + "1", AppLabels.MapFilterBusMax1, MapFilterTagGroup.Optional, Color.Info));
        list.Add(new MapFilterTagDefinition(BusPrefix + "2", AppLabels.MapFilterBusMax2, MapFilterTagGroup.Optional, Color.Info));

        list.Add(new MapFilterTagDefinition(CrowdingPrefix + "1", AppLabels.MapFilterCrowdingMaxLow, MapFilterTagGroup.Optional, Color.Secondary));
        list.Add(new MapFilterTagDefinition(CrowdingPrefix + "2", AppLabels.MapFilterCrowdingMaxModerate, MapFilterTagGroup.Optional, Color.Secondary));
        list.Add(new MapFilterTagDefinition(CrowdingPrefix + "3", AppLabels.MapFilterCrowdingMaxHigh, MapFilterTagGroup.Optional, Color.Secondary));
        list.Add(new MapFilterTagDefinition(CrowdingPrefix + "4", AppLabels.MapFilterCrowdingMaxVeryHigh, MapFilterTagGroup.Optional, Color.Secondary));

        return list;
    }
}
