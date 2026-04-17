using System.Text.Json;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal sealed class MapCombinedBundleImporter(MapImportPersistence persistence)
{
    public static bool IsCombinedBundle(JsonElement root) =>
        string.Equals(MapImportJson.GetString(root, "format"), "map-bundle", StringComparison.OrdinalIgnoreCase)
        || (root.TryGetProperty("miejsca", out var miejsca) && miejsca.ValueKind == JsonValueKind.Array
            && (root.TryGetProperty("wycieczki", out var trips) && trips.ValueKind == JsonValueKind.Array
                || root.TryGetProperty("trasy", out var trasy) && trasy.ValueKind == JsonValueKind.Object));

    public async Task<MapImportResult> ImportAsync(
        JsonElement root,
        string dataDir,
        MapImportContext ctx,
        CancellationToken ct)
    {
        ctx.ResetLocation();
        MapImportPersistence.ApplyLocationFromElement(ctx, root);
        var placesAdded = 0;
        var placesSkipped = 0;

        JsonElement? trasyRoot = root.TryGetProperty("trasy", out var trasyEl) && trasyEl.ValueKind == JsonValueKind.Object
            ? trasyEl
            : null;

        if (root.TryGetProperty("baza", out var baza) && baza.ValueKind == JsonValueKind.Object)
        {
            var (added, skipped) = await persistence.ImportPlaceElementAsync(baza, dataDir, ctx, isBase: true, ct);
            placesAdded += added;
            placesSkipped += skipped;
        }

        var (miejscaAdded, miejscaSkipped) = await persistence.ImportPlacesArrayFromElementAsync(root, "miejsca", dataDir, ctx, ct);
        placesAdded += miejscaAdded;
        placesSkipped += miejscaSkipped;
        var (muzeaAdded, muzeaSkipped) = await persistence.ImportPlacesArrayFromElementAsync(root, "muzea", dataDir, ctx, ct);
        placesAdded += muzeaAdded;
        placesSkipped += muzeaSkipped;
        var (zamkiAdded, zamkiSkipped) = await persistence.ImportPlacesArrayFromElementAsync(root, "zamki", dataDir, ctx, ct);
        placesAdded += zamkiAdded;
        placesSkipped += zamkiSkipped;

        if (root.TryGetProperty("notatki", out var notatki))
            await persistence.ApplyNotesFromElementAsync(notatki, ctx, ct);

        var tripsAdded = 0;
        var tripsSkipped = 0;

        if (root.TryGetProperty("wycieczki", out var wycieczki) && wycieczki.ValueKind == JsonValueKind.Array)
        {
            var (added, skipped) = await persistence.ImportTripsFromArrayAsync(wycieczki, dataDir, ctx, isCustom: false, trasyRoot, ct);
            tripsAdded += added;
            tripsSkipped += skipped;
        }

        if (root.TryGetProperty("wycieczki_wlasne", out var wlasne) && wlasne.ValueKind == JsonValueKind.Array)
        {
            var (added, skipped) = await persistence.ImportTripsFromArrayAsync(wlasne, dataDir, ctx, isCustom: true, trasyRoot, ct);
            tripsAdded += added;
            tripsSkipped += skipped;
        }

        return MapImportPersistence.Success(placesAdded, ctx.PlacesUpdated, placesSkipped, tripsAdded, ctx.TripsUpdated, tripsSkipped);
    }
}
