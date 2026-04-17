using System.Text.Json;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Helpers;
using MauiMudBlazor.Features.Map.Models;

namespace MauiMudBlazor.Features.Map.Services;

internal sealed class MapImportPersistence(
    IMapPlaceRepository placeRepository,
    IMapTripRepository tripRepository)
{
    public async Task<(int added, int skipped)> ImportBaseFromMetaAsync(
        string metaPath,
        string dataDir,
        MapImportContext ctx,
        CancellationToken ct)
    {
        await using var stream = File.OpenRead(metaPath);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        ApplyLocationFromElement(ctx, doc.RootElement);
        if (!doc.RootElement.TryGetProperty("baza", out var baza))
            return (0, 0);

        return await ImportPlaceElementAsync(baza, dataDir, ctx, isBase: true, ct);
    }

    public async Task<(int added, int skipped)> ImportPlacesArrayFileAsync(
        string path,
        string arrayProperty,
        string dataDir,
        MapImportContext ctx,
        CancellationToken ct)
    {
        await using var stream = File.OpenRead(path);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        ApplyLocationFromElement(ctx, doc.RootElement);
        if (!doc.RootElement.TryGetProperty(arrayProperty, out var items) || items.ValueKind != JsonValueKind.Array)
            return (0, 0);

        return await ImportPlacesFromArrayAsync(items, dataDir, ctx, isBase: false, ct);
    }

    public async Task<(int added, int skipped)> ImportPlacesArrayFromElementAsync(
        JsonElement root,
        string arrayProperty,
        string dataDir,
        MapImportContext ctx,
        CancellationToken ct)
    {
        if (!root.TryGetProperty(arrayProperty, out var items) || items.ValueKind != JsonValueKind.Array)
            return (0, 0);
        return await ImportPlacesFromArrayAsync(items, dataDir, ctx, isBase: false, ct);
    }

    public async Task ApplyNotesAsync(string notesPath, MapImportContext ctx, CancellationToken ct)
    {
        await using var stream = File.OpenRead(notesPath);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        await ApplyNotesFromElementAsync(doc.RootElement, ctx, ct);
    }

    public async Task ApplyNotesFromElementAsync(JsonElement notesRoot, MapImportContext ctx, CancellationToken ct)
    {
        if (notesRoot.TryGetProperty("miejsca", out var nested))
            notesRoot = nested;

        foreach (var prop in notesRoot.EnumerateObject())
        {
            if (!ctx.NewlyImportedSlugs.Contains(prop.Name))
                continue;

            if (!ctx.SlugToId.TryGetValue(prop.Name, out var placeId))
                continue;

            var entity = await placeRepository.GetByIdAsync(placeId, ct);
            if (entity is null)
                continue;

            var details = MapPlaceMapper.DeserializeDetails(entity.DetailsJson);
            if (prop.Value.TryGetProperty("note", out var noteEl))
                details.UserNote = noteEl.GetString();
            if (prop.Value.TryGetProperty("star", out var starEl))
                details.IsStarred = starEl.GetBoolean();
            entity.DetailsJson = JsonSerializer.Serialize(details, MapJsonOptions.Default);
            var tags = MapPlaceTagHelper.SyncStarredTag(MapPlaceTagHelper.ParseTagsJson(entity.TagsJson), details.IsStarred);
            entity.TagsJson = MapPlaceTagHelper.SerializeTags(tags);
            entity.ModifiedAtUtc = DateTime.UtcNow;
            await placeRepository.UpdateAsync(entity, ct);
        }
    }

    public async Task<(int added, int skipped)> ImportTripsAsync(
        string tripsPath,
        string dataDir,
        MapImportContext ctx,
        bool isCustom,
        JsonElement? trasyRoot,
        CancellationToken ct)
    {
        await using var stream = File.OpenRead(tripsPath);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        if (!doc.RootElement.TryGetProperty("wycieczki", out var trips) || trips.ValueKind != JsonValueKind.Array)
            return (0, 0);

        return await ImportTripsFromArrayAsync(trips, dataDir, ctx, isCustom, trasyRoot, ct);
    }

    public async Task<(int added, int skipped)> ImportTripsFromArrayAsync(
        JsonElement trips,
        string dataDir,
        MapImportContext ctx,
        bool isCustom,
        JsonElement? trasyRoot,
        CancellationToken ct)
    {
        var added = 0;
        var skipped = 0;

        foreach (var tripEl in trips.EnumerateArray())
        {
            var slug = MapImportJson.GetString(tripEl, "id") ?? Guid.NewGuid().ToString("N");
            var existing = await tripRepository.GetByExternalSlugAsync(slug, ct);
            if (existing is not null)
            {
                if (ctx.Options.OverwriteExisting)
                {
                    var overwriteDetails = await MapImportTripParser.BuildDetailsAsync(tripEl, dataDir, ctx.SlugToId, trasyRoot, ct);
                    await UpdateExistingTripFromImportAsync(existing, tripEl, overwriteDetails, slug, isCustom, ctx, ct);
                    ctx.TripsUpdated++;
                    continue;
                }

                skipped++;
                continue;
            }

            var details = await MapImportTripParser.BuildDetailsAsync(tripEl, dataDir, ctx.SlugToId, trasyRoot, ct);
            var location = ResolveLocation(ctx, tripEl);
            var entity = new MapTrip
            {
                Id = Guid.NewGuid(),
                CreatedAtUtc = DateTime.UtcNow,
                Name = MapImportJson.GetString(tripEl, "nazwa") ?? slug,
                Country = location.Country,
                Region = location.Region,
                IsCustom = isCustom,
                ExternalSlug = slug,
                DetailsJson = JsonSerializer.Serialize(details, MapJsonOptions.Default),
                ModifiedAtUtc = DateTime.UtcNow,
                IsRemoved = false
            };

            await tripRepository.AddAsync(entity, ct);
            added++;
        }

        return (added, skipped);
    }

    public async Task<(int added, int skipped)> ImportPlaceElementAsync(
        JsonElement item,
        string dataDir,
        MapImportContext ctx,
        bool isBase,
        CancellationToken ct)
    {
        var slug = MapImportJson.GetString(item, "id") ?? Guid.NewGuid().ToString("N");
        var name = MapImportJson.GetString(item, "nazwa");
        var location = ResolveLocation(ctx, item);
        var existing = await placeRepository.GetByExternalSlugAsync(slug, ct);
        if (existing is null
            && ctx.Options.OverwriteExisting
            && !string.IsNullOrWhiteSpace(name))
        {
            existing = await placeRepository.GetByNameAsync(name, ct);
        }

        if (existing is not null)
        {
            ctx.SlugToId[slug] = existing.Id;
            if (ctx.Options.OverwriteExisting)
            {
                var becomesBase = isBase || string.Equals(slug, MapTripStopHelper.BaseSlug, StringComparison.OrdinalIgnoreCase);
                if (becomesBase)
                    await placeRepository.ClearBaseFlagAsync(ct);
                MapImportPlaceParser.ApplyOverwrite(existing, item, dataDir, location.Country, location.Region, isBase, slug);
                await placeRepository.UpdateAsync(existing, ct);
                ctx.NewlyImportedSlugs.Add(slug);
                ctx.PlacesUpdated++;
                return (0, 0);
            }

            return (0, 1);
        }

        var entity = MapImportPlaceParser.BuildNewPlaceEntity(
            item, dataDir, location.Country, location.Region, isBase, slug, name);
        await placeRepository.AddAsync(entity, ct);
        ctx.SlugToId[slug] = entity.Id;
        ctx.NewlyImportedSlugs.Add(slug);
        return (1, 0);
    }

    public static (int added, int skipped) AddCounts(int added, int skipped, (int itemAdded, int itemSkipped) result) =>
        (added + result.itemAdded, skipped + result.itemSkipped);

    public static void ApplyLocationFromElement(MapImportContext ctx, JsonElement el)
    {
        var country = MapImportJson.FirstNonEmpty(MapImportJson.GetString(el, "kraj"), MapImportJson.GetString(el, "country"));
        var region = MapImportJson.FirstNonEmpty(MapImportJson.GetString(el, "region"), MapImportJson.GetString(el, "wojewodztwo"));
        if (country is not null)
            ctx.BundleCountry = country;
        if (region is not null)
            ctx.BundleRegion = region;
    }

    public static MapImportResult Success(
        int placesAdded,
        int placesUpdated,
        int placesSkipped,
        int tripsAdded,
        int tripsUpdated,
        int tripsSkipped) =>
        new()
        {
            Success = true,
            PlacesImported = placesAdded,
            PlacesUpdated = placesUpdated,
            PlacesSkipped = placesSkipped,
            TripsImported = tripsAdded,
            TripsUpdated = tripsUpdated,
            TripsSkipped = tripsSkipped
        };

    public static MapImportResult Fail(string message) =>
        new() { Success = false, ErrorMessage = message };

    private async Task<(int added, int skipped)> ImportPlacesFromArrayAsync(
        JsonElement items,
        string dataDir,
        MapImportContext ctx,
        bool isBase,
        CancellationToken ct)
    {
        var added = 0;
        var skipped = 0;
        foreach (var item in items.EnumerateArray())
        {
            var (itemAdded, itemSkipped) = await ImportPlaceElementAsync(item, dataDir, ctx, isBase, ct);
            added += itemAdded;
            skipped += itemSkipped;
        }

        return (added, skipped);
    }

    private async Task UpdateExistingTripFromImportAsync(
        MapTrip existing,
        JsonElement tripEl,
        MapTripDetails details,
        string slug,
        bool isCustom,
        MapImportContext ctx,
        CancellationToken ct)
    {
        existing.Name = MapImportJson.GetString(tripEl, "nazwa") ?? existing.Name;
        var location = ResolveLocation(ctx, tripEl);
        existing.Country = location.Country;
        existing.Region = location.Region;
        existing.IsCustom = isCustom;
        existing.ExternalSlug = string.IsNullOrWhiteSpace(slug) ? existing.ExternalSlug : slug;
        existing.DetailsJson = JsonSerializer.Serialize(details, MapJsonOptions.Default);
        existing.ModifiedAtUtc = DateTime.UtcNow;
        await tripRepository.UpdateAsync(existing, ct);
    }

    private static (string Country, string Region) ResolveLocation(MapImportContext ctx, JsonElement item)
    {
        var country = MapImportJson.FirstNonEmpty(MapImportJson.GetString(item, "kraj"), MapImportJson.GetString(item, "country"))
                      ?? ctx.BundleCountry;
        var region = MapImportJson.FirstNonEmpty(MapImportJson.GetString(item, "region"), MapImportJson.GetString(item, "wojewodztwo"))
                     ?? ctx.BundleRegion;
        return (country, region);
    }
}
