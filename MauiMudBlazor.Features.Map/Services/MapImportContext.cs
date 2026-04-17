using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Services;

internal sealed class MapImportContext
{
    public required MapImportOptions Options { get; init; }

    public int PlacesUpdated { get; set; }

    public int TripsUpdated { get; set; }

    public string BundleCountry { get; set; } = AppLabels.MapDefaultCountry;

    public string BundleRegion { get; set; } = AppLabels.MapDefaultRegion;

    public Dictionary<string, Guid> SlugToId { get; } = new(StringComparer.OrdinalIgnoreCase);

    public HashSet<string> NewlyImportedSlugs { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void ResetLocation()
    {
        BundleCountry = AppLabels.MapDefaultCountry;
        BundleRegion = AppLabels.MapDefaultRegion;
    }
}
