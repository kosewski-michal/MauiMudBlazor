using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Web;

public sealed class UnsupportedMapImportFileAccess : IMapImportFileAccess
{
    public Task<string?> PickMiejscaJsonPathAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(AppLabels.MapImportWebUnsupported);

    public Task<string?> PickExportDirectoryAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException(AppLabels.MapExportWebUnsupported);
}
