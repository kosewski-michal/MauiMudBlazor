namespace MauiMudBlazor.Data.Entities;

public sealed class MapPlace
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public string PlaceType { get; set; } = string.Empty;

    public double? Rating { get; set; }

    public string TagsJson { get; set; } = "[]";

    public string DetailsJson { get; set; } = "{}";

    public string? ExternalSlug { get; set; }

    public bool IsBase { get; set; }

    public bool IsRemoved { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ModifiedAtUtc { get; set; }
}
