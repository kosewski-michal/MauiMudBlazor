namespace MauiMudBlazor.Services;

public interface IFileDownloadService
{
    Task DownloadTextFileAsync(string fileName, string content);
    Task DownloadBinaryFileAsync(string fileName, byte[] content);
}
