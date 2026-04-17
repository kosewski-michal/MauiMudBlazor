using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Shared.Common;
using Microsoft.Maui.Storage;
namespace MauiMudBlazor.Services;

public sealed class MapImportFileAccess : IMapImportFileAccess
{
    public async Task<string?> PickMiejscaJsonPathAsync(CancellationToken cancellationToken = default)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = AppLabels.MapImportPickFile,
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, [".json"] },
                { DevicePlatform.Android, ["application/json"] },
                { DevicePlatform.iOS, ["public.json"] },
                { DevicePlatform.MacCatalyst, ["public.json"] }
            })
        });

        if (result is null)
            return null;

        if (!string.IsNullOrWhiteSpace(result.FullPath))
            return result.FullPath;

        var tempDir = Path.Combine(FileSystem.CacheDirectory, "map-import", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        var destPath = Path.Combine(tempDir, "miejsca.json");
        await using (var source = await result.OpenReadAsync())
        await using (var dest = File.Create(destPath))
            await source.CopyToAsync(dest, cancellationToken);

        return destPath;
    }

    public async Task<string?> PickExportDirectoryAsync(CancellationToken cancellationToken = default)
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = AppLabels.MapExportPickDirectory,
            FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, [".json"] },
                { DevicePlatform.Android, ["application/json"] },
                { DevicePlatform.iOS, ["public.json"] },
                { DevicePlatform.MacCatalyst, ["public.json"] }
            })
        });

        if (result is null)
            return null;

        if (!string.IsNullOrWhiteSpace(result.FullPath))
            return Path.GetDirectoryName(result.FullPath);

        var tempDir = Path.Combine(FileSystem.CacheDirectory, "map-export", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        return tempDir;
    }
}
