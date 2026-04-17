using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal static class MapPlaceMapper
{
    public static MapPlaceViewModel ToViewModel(MapPlace entity)
    {
        var details = DeserializeDetails(entity.DetailsJson);
        var storedTags = MapPlaceTagHelper.ParseTagsJson(entity.TagsJson);
        var tags = MapPlaceTagHelper.ResolveTags(storedTags, entity.DetailsJson, details.IsStarred);
        var rating = entity.Rating ?? MapPlaceTagHelper.TryParseLegacyRating(entity.DetailsJson);

        return new MapPlaceViewModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Latitude = entity.Latitude,
            Longitude = entity.Longitude,
            Country = entity.Country,
            Region = entity.Region,
            PlaceType = MapPlaceTypeHelper.NormalizeStoredPlaceType(entity.PlaceType),
            Rating = rating,
            Tags = tags,
            ExternalSlug = entity.ExternalSlug,
            IsBase = entity.IsBase,
            Details = details
        };
    }

    public static MapPlaceDetails DeserializeDetails(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<MapPlaceDetails>(json, MapJsonOptions.Default) ?? new MapPlaceDetails();
        }
        catch
        {
            return new MapPlaceDetails();
        }
    }
}
