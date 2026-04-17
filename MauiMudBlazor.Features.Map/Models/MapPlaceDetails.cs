namespace MauiMudBlazor.Features.Map.Models;

public sealed class MapPlaceDetails
{
    public string? Description { get; set; }

    public List<string> PhotoUrls { get; set; } = [];

    public string? MapsUrl { get; set; }

    public string? CrowdingDescription { get; set; }

    public string? ParkingDescription { get; set; }

    public double? DriveKm { get; set; }

    public int? DriveMinutes { get; set; }

    public MapPlaceBusInfo? Bus { get; set; }

    public MapPlaceHikeInfo? Hike { get; set; }

    public string? UserNote { get; set; }

    public bool IsStarred { get; set; }
}

public sealed class MapPlaceBusInfo
{
    public bool Available { get; set; }

    public int Transfers { get; set; }

    public int? TimeMinutes { get; set; }

    public string? Description { get; set; }

    public decimal? TicketEur { get; set; }

    public string? TicketNotes { get; set; }
}

public sealed class MapPlaceHikeInfo
{
    public bool Possible { get; set; }

    public bool BusAndHike { get; set; }

    public string? TimeDescription { get; set; }

    public string? Difficulty { get; set; }

    public string? Description { get; set; }
}
