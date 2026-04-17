using System.Text.Json;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Map.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Map.Services;

public interface IMapImportService
{
    Task<MapImportResult> ImportFromMiejscaJsonPathAsync(
        string miejscaJsonPath,
        MapImportOptions? options = null,
        CancellationToken cancellationToken = default);
}

public sealed class MapImportService(
    IMapPlaceRepository placeRepository,
    IMapTripRepository tripRepository) : IMapImportService
{
    public async Task<MapImportResult> ImportFromMiejscaJsonPathAsync(
        string miejscaJsonPath,
        MapImportOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(miejscaJsonPath))
                return MapImportPersistence.Fail(AppLabels.MapImportFileNotFound);

            await using var stream = File.OpenRead(miejscaJsonPath);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = doc.RootElement;
            var ctx = new MapImportContext { Options = options ?? new MapImportOptions() };
            var persistence = new MapImportPersistence(placeRepository, tripRepository);

            if (MapCombinedBundleImporter.IsCombinedBundle(root))
            {
                var dataDir = Path.GetDirectoryName(miejscaJsonPath) ?? string.Empty;
                return await new MapCombinedBundleImporter(persistence)
                    .ImportAsync(root, dataDir, ctx, cancellationToken);
            }

            return await new MapMultiFilePackageImporter(persistence)
                .ImportAsync(miejscaJsonPath, ctx, cancellationToken);
        }
        catch (Exception ex)
        {
            return MapImportPersistence.Fail(ex.Message);
        }
    }
}
