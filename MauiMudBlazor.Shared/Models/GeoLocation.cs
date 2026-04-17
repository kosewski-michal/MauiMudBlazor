using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Shared.Models;

public sealed class GeoLocation
{
    public string CityName { get; set; } = GeoDefaults.LocationDisplayName;
    public double Latitude { get; set; } = GeoDefaults.DefaultLatitude;
    public double Longitude { get; set; } = GeoDefaults.DefaultLongitude;
}
