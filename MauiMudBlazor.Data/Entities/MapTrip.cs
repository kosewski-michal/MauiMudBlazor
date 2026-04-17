namespace MauiMudBlazor.Data.Entities;

public sealed class MapTrip
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public bool IsCustom { get; set; }

    public string DetailsJson { get; set; } = "{}";

    public string? ExternalSlug { get; set; }

    public bool IsRemoved { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ModifiedAtUtc { get; set; }
}
