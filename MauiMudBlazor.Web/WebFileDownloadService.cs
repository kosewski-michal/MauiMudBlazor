using System.Text;
using MauiMudBlazor.Services;
using Microsoft.JSInterop;

namespace MauiMudBlazor.Web;

public sealed class WebFileDownloadService(IJSRuntime jsRuntime) : IFileDownloadService
{
    public Task DownloadTextFileAsync(string fileName, string content) =>
        DownloadAsync(fileName, "text/plain;charset=utf-8", Encoding.UTF8.GetBytes(content));

    public Task DownloadBinaryFileAsync(string fileName, byte[] content) =>
        DownloadAsync(fileName, "application/octet-stream", content);

    private Task DownloadAsync(string fileName, string contentType, byte[] content) =>
        jsRuntime.InvokeVoidAsync(
            "mauiMudBlazorDownloads.downloadFile",
            fileName,
            contentType,
            Convert.ToBase64String(content)).AsTask();
}
