namespace MauiMudBlazor.Features.Map.Models;

public sealed class MapPlaceFilter
{
    public string? SearchText { get; set; }

    public string? Country { get; set; }

    public string? Region { get; set; }

    public HashSet<string> SelectedFilterTags { get; } = new(StringComparer.OrdinalIgnoreCase);
}
