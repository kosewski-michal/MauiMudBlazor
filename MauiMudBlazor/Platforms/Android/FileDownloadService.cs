using Android.Content;
using Android.Widget;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using System.Diagnostics;
using AndroidEnvironment = Android.OS.Environment;
using JavaFile = Java.IO.File;
using SystemFile = System.IO.File;
using Uri = Android.Net.Uri;

namespace MauiMudBlazor.Platforms.Android;

public class FileDownloadService : IFileDownloadService
{
    public async Task DownloadTextFileAsync(string fileName, string content)
    {
        await DownloadFileAsync(fileName, content, "text/json");
    }

    public async Task DownloadBinaryFileAsync(string fileName, byte[] content)
    {
        await DownloadFileAsync(fileName, content, "application/octet-stream");
    }

    private async Task DownloadFileAsync(string fileName, object content, string mimeType)
    {
        try
        {
            // 1. Path to the public Downloads folder
            // Use Path.Combine from System.IO
            var downloadsDir = AndroidEnvironment.GetExternalStoragePublicDirectory(AndroidEnvironment.DirectoryDownloads);
            if (downloadsDir == null)
            {
                Debug.WriteLine("Cannot access the Downloads folder");
                return;
            }
            var downloadsPath = downloadsDir.AbsolutePath;
            var filePath = Path.Combine(downloadsPath, fileName);

            // 2. Write the file
            if (content is string textContent)
                await SystemFile.WriteAllTextAsync(filePath, textContent);
            else if (content is byte[] binaryContent) await SystemFile.WriteAllBytesAsync(filePath, binaryContent);

            // 3. Notify the system about the new file
            var mediaFile = new JavaFile(filePath);
            var scanIntent = new Intent(Intent.ActionMediaScannerScanFile);

            // Fully qualify Android.Net.Uri to avoid conflict with System.Uri
            scanIntent.SetData(Uri.FromFile(mediaFile));
            var currentActivity = Platform.CurrentActivity;
            if (currentActivity != null)
            {
                currentActivity.SendBroadcast(scanIntent);
            }

            // 4. Show a Toast
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Use Toast from Android.Widget
                var appContext = Platform.AppContext;
                if (appContext != null)
                {
                    Toast.MakeText(appContext, string.Format(AppLabels.FileDownloadedToast, fileName), ToastLength.Long)?.Show();
                }
            });
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Download error: {ex.Message}");
        }
    }
}
