using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor.Platforms.MacCatalyst;

public class FileDownloadService : IFileDownloadService
{
    public async Task DownloadTextFileAsync(string fileName, string content)
    {
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
        await File.WriteAllTextAsync(filePath, content);
    }

    public async Task DownloadBinaryFileAsync(string fileName, byte[] content)
    {
        var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);
        await File.WriteAllBytesAsync(filePath, content);
    }
}
