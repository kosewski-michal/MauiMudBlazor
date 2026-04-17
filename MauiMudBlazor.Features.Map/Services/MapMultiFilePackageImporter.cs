using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal sealed class MapMultiFilePackageImporter(MapImportPersistence persistence)
{
    public async Task<MapImportResult> ImportAsync(
        string miejscaJsonPath,
        MapImportContext ctx,
        CancellationToken ct)
    {
        ctx.ResetLocation();
        var dataDir = Path.GetDirectoryName(miejscaJsonPath)
                      ?? throw new InvalidOperationException("Invalid path.");

        var placesAdded = 0;
        var placesSkipped = 0;

        if (File.Exists(Path.Combine(dataDir, "meta.json")))
        {
            var (added, skipped) = await persistence.ImportBaseFromMetaAsync(
                Path.Combine(dataDir, "meta.json"), dataDir, ctx, ct);
            placesAdded += added;
            placesSkipped += skipped;
        }

        (placesAdded, placesSkipped) = MapImportPersistence.AddCounts(
            placesAdded, placesSkipped,
            await persistence.ImportPlacesArrayFileAsync(miejscaJsonPath, "miejsca", dataDir, ctx, ct));

        var muzeaPath = Path.Combine(dataDir, "muzea.json");
        if (File.Exists(muzeaPath))
        {
            (placesAdded, placesSkipped) = MapImportPersistence.AddCounts(
                placesAdded, placesSkipped,
                await persistence.ImportPlacesArrayFileAsync(muzeaPath, "muzea", dataDir, ctx, ct));
        }

        var zamkiPath = Path.Combine(dataDir, "zamki.json");
        if (File.Exists(zamkiPath))
        {
            (placesAdded, placesSkipped) = MapImportPersistence.AddCounts(
                placesAdded, placesSkipped,
                await persistence.ImportPlacesArrayFileAsync(zamkiPath, "zamki", dataDir, ctx, ct));
        }

        var notesPath = Path.Combine(dataDir, "notatki.json");
        if (File.Exists(notesPath))
            await persistence.ApplyNotesAsync(notesPath, ctx, ct);

        var tripsAdded = 0;
        var tripsSkipped = 0;

        var wycieczkiPath = Path.Combine(dataDir, "wycieczki.json");
        if (File.Exists(wycieczkiPath))
        {
            (tripsAdded, tripsSkipped) = MapImportPersistence.AddCounts(
                tripsAdded, tripsSkipped,
                await persistence.ImportTripsAsync(wycieczkiPath, dataDir, ctx, isCustom: false, trasyRoot: null, ct));
        }

        var wlasnePath = Path.Combine(dataDir, "wycieczki_wlasne.json");
        if (File.Exists(wlasnePath))
        {
            (tripsAdded, tripsSkipped) = MapImportPersistence.AddCounts(
                tripsAdded, tripsSkipped,
                await persistence.ImportTripsAsync(wlasnePath, dataDir, ctx, isCustom: true, trasyRoot: null, ct));
        }

        return MapImportPersistence.Success(placesAdded, ctx.PlacesUpdated, placesSkipped, tripsAdded, ctx.TripsUpdated, tripsSkipped);
    }
}
