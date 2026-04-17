namespace MauiMudBlazor.Features.Map.Models;

public sealed class MapTripDetails
{
    public string? Description { get; set; }

    public List<Guid> StopPlaceIds { get; set; } = [];

    public List<string> StopSlugs { get; set; } = [];

    public double TotalKm { get; set; }

    public int DriveMinutes { get; set; }

    public string? DayDurationDescription { get; set; }

    public string? RoadQuality { get; set; }

    public string? RoadQualityDescription { get; set; }

    public string? Fees { get; set; }

    public string? FeesDescription { get; set; }

    public string? Tips { get; set; }

    public List<MapTripStage> Stages { get; set; } = [];

    public List<MapGeoPoint> RoutePolyline { get; set; } = [];

    public bool RoutePolylineImported { get; set; }

    public string? ItakaComparisonJson { get; set; }

    public double? LastOsrmDistanceM { get; set; }

    public double? LastOsrmDurationSec { get; set; }
}

public sealed class MapTripStage
{
    public string? PlaceSlug { get; set; }

    public Guid? PlaceId { get; set; }

    public string? Time { get; set; }

    public string? Description { get; set; }
}

public sealed class MapGeoPoint
{
    public double Lat { get; set; }

    public double Lon { get; set; }
}
