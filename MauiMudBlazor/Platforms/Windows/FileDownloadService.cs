using MauiMudBlazor.Services;
using Microsoft.JSInterop;

namespace MauiMudBlazor.Platforms.Windows;

public class FileDownloadService : IFileDownloadService
{
    private readonly IJSRuntime _jsRuntime;

    public FileDownloadService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async Task DownloadTextFileAsync(string fileName, string content)
    {
        await _jsRuntime.InvokeVoidAsync("downloadFile", fileName, content);
    }

    public async Task DownloadBinaryFileAsync(string fileName, byte[] content)
    {
        var base64 = Convert.ToBase64String(content);
        await _jsRuntime.InvokeVoidAsync("downloadBinaryFile", fileName, base64);
    }
}
