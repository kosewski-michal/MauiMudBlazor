namespace MauiMudBlazor.Features.Map.Models;

public sealed class MapMarkerDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Lat { get; set; }

    public double Lon { get; set; }

    public string PlaceType { get; set; } = string.Empty;

    public string Color { get; set; } = "#607d8b";

    public double? Rating { get; set; }

    public bool IsHighlighted { get; set; }
}

public sealed class MapRoutingResult
{
    public double DistanceMeters { get; set; }

    public double DurationSeconds { get; set; }

    public List<MapGeoPoint> Polyline { get; set; } = [];

    public bool UsedFallback { get; set; }
}

public sealed class MapImportOptions
{
    /// <summary>
    /// Updates existing places (by slug, then name) and trips (by slug) from the JSON file.
    /// User notes and stars on places are kept.
    /// </summary>
    public bool OverwriteExisting { get; set; }
}

public sealed class MapImportResult
{
    public int PlacesImported { get; set; }

    public int PlacesUpdated { get; set; }

    public int PlacesSkipped { get; set; }

    public int TripsImported { get; set; }

    public int TripsUpdated { get; set; }

    public int TripsSkipped { get; set; }

    public bool Success { get; set; }

    public string? ErrorMessage { get; set; }
}

public sealed class MapPlaceViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public string PlaceType { get; set; } = string.Empty;

    public double? Rating { get; set; }

    public List<string> Tags { get; set; } = [];

    public string? ExternalSlug { get; set; }

    public bool IsBase { get; set; }

    public MapPlaceDetails Details { get; set; } = new();
}

public sealed class MapTripViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public bool IsCustom { get; set; }

    public string? ExternalSlug { get; set; }

    public MapTripDetails Details { get; set; } = new();
}
