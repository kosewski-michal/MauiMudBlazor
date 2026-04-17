namespace MauiMudBlazor.Features.Map.Services;

public interface IMapImportFileAccess
{
    Task<string?> PickMiejscaJsonPathAsync(CancellationToken cancellationToken = default);

    Task<string?> PickExportDirectoryAsync(CancellationToken cancellationToken = default);
}
