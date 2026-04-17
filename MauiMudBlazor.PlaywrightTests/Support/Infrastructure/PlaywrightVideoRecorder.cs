using Microsoft.Playwright;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal sealed class PlaywrightVideoRecorder : IAsyncDisposable
{
    private const int VideoWidth = 1280;
    private const int VideoHeight = 720;
    private const int CaptureIntervalMs = 100;

    private const string CaptureFrameScript =
        """
        async (base64) => {
            const canvas = document.getElementById("recording-canvas");
            const image = new Image();
            image.src = `data:image/jpeg;base64,${base64}`;
            await image.decode();
            canvas.getContext("2d").drawImage(image, 0, 0, canvas.width, canvas.height);
        }
        """;

    private readonly IBrowser _browser;
    private readonly IBrowserContext _context;
    private readonly IPage _capturePage;
    private readonly IPage _sourcePage;
    private readonly IVideo _video;
    private readonly string _outputPath;
    private readonly CancellationTokenSource _cancellation = new();
    private readonly Task _captureTask;

    private PlaywrightVideoRecorder(
        IBrowser browser,
        IBrowserContext context,
        IPage capturePage,
        IPage sourcePage,
        IVideo video,
        string outputPath)
    {
        _browser = browser;
        _context = context;
        _capturePage = capturePage;
        _sourcePage = sourcePage;
        _video = video;
        _outputPath = outputPath;
        _captureTask = CaptureFramesAsync(_cancellation.Token);
    }

    public static async Task<PlaywrightVideoRecorder> StartAsync(
        IPlaywright playwright,
        IPage sourcePage,
        string videosDirectory)
    {
        Directory.CreateDirectory(videosDirectory);

        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
        });

        IBrowserContext? context = null;
        try
        {
            context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                RecordVideoDir = videosDirectory,
                RecordVideoSize = new RecordVideoSize
                {
                    Width = VideoWidth,
                    Height = VideoHeight,
                },
                ViewportSize = new ViewportSize
                {
                    Width = VideoWidth,
                    Height = VideoHeight,
                },
            });

            var capturePage = await context.NewPageAsync();
            await capturePage.SetContentAsync(
                $"<html><body style=\"margin:0\"><canvas id=\"recording-canvas\" width=\"{VideoWidth}\" height=\"{VideoHeight}\"></canvas></body></html>");

            var video = capturePage.Video
                ?? throw new InvalidOperationException("Playwright did not create a video for the recorder page.");
            var outputPath = Path.Combine(
                videosDirectory,
                $"playwright-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.webm");

            return new PlaywrightVideoRecorder(browser, context, capturePage, sourcePage, video, outputPath);
        }
        catch
        {
            try
            {
                if (context is not null)
                    await context.CloseAsync();
            }
            finally
            {
                await browser.CloseAsync();
            }

            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        _cancellation.Cancel();
        try
        {
            try
            {
                await _captureTask;
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
            }

            await _capturePage.CloseAsync();
            await _video.SaveAsAsync(_outputPath);
            await _video.DeleteAsync();
        }
        finally
        {
            try
            {
                await _context.CloseAsync();
            }
            finally
            {
                try
                {
                    await _browser.CloseAsync();
                }
                finally
                {
                    _cancellation.Dispose();
                }
            }
        }
    }

    private async Task CaptureFramesAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var frame = await _sourcePage.ScreenshotAsync(new PageScreenshotOptions
            {
                Type = ScreenshotType.Jpeg,
                Quality = 70,
            });

            cancellationToken.ThrowIfCancellationRequested();
            await _capturePage.EvaluateAsync(CaptureFrameScript, Convert.ToBase64String(frame));
            await Task.Delay(CaptureIntervalMs, cancellationToken);
        }
    }
}
