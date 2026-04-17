using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal static class MapTripMapper
{
    public static MapTripViewModel ToViewModel(MapTrip entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Country = entity.Country,
            Region = entity.Region,
            IsCustom = entity.IsCustom,
            ExternalSlug = entity.ExternalSlug,
            Details = DeserializeDetails(entity.DetailsJson)
        };

    public static MapTripDetails DeserializeDetails(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<MapTripDetails>(json, MapJsonOptions.Default) ?? new MapTripDetails();
        }
        catch
        {
            return new MapTripDetails();
        }
    }
}
