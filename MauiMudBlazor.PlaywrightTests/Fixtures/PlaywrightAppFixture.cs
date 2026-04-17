using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Fixtures;

public sealed class PlaywrightAppFixture : IAsyncLifetime, IDisposable
{
    private Process? _appProcess;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _webContext;
    private PlaywrightVideoRecorder? _videoRecorder;
    private int _cdpPort;
    private bool _tracingStarted;

    public IPage Page { get; private set; } = null!;

    public string ScreenshotsDirectory { get; } = Path.Combine(
        FindRepoRoot(),
        "MauiMudBlazor.PlaywrightTests",
        "artifacts",
        "screenshots");

    public string VideosDirectory { get; } = Path.Combine(
        FindRepoRoot(),
        "MauiMudBlazor.PlaywrightTests",
        "artifacts",
        "videos");

    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(ScreenshotsDirectory);

        if (PlaywrightTestSettings.IsWebTarget)
        {
            await StartWebBrowserAsync();
        }
        else
        {
            var appDataDir = Path.Combine(Path.GetTempPath(), "mauimudblazor-playwright", $"appdata-{Guid.NewGuid():N}");
            Directory.CreateDirectory(appDataDir);
            await StartMauiAppAsync(appDataDir);
            await ConnectToMauiWebViewAsync();
        }

        try
        {
            await NavigationHelper.WaitForAppReadyAsync(Page);
        }
        catch (TimeoutException exception) when (PlaywrightTestSettings.IsWebTarget)
        {
            var title = await Page.TitleAsync();
            var bodyText = await Page.Locator("body").InnerTextAsync();
            var bodyExcerpt = bodyText.Length > 1000 ? bodyText[..1000] : bodyText;
            throw new InvalidOperationException(
                $"Web app at '{PlaywrightTestSettings.WebBaseUri}' did not become ready. " +
                $"Page title: '{title}'. Page text: '{bodyExcerpt}'",
                exception);
        }

        if (PlaywrightTestSettings.IsVideoRecordingEnabled)
        {
            _videoRecorder = await PlaywrightVideoRecorder.StartAsync(_playwright!, Page, VideosDirectory);
        }
    }

    private async Task StartWebBrowserAsync()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = PlaywrightTestSettings.IsWebHeadless,
            SlowMo = PlaywrightTestSettings.WebBrowserSlowMoMs,
        });

        _webContext = await _browser.NewContextAsync();
        if (!string.IsNullOrWhiteSpace(PlaywrightTestSettings.DiagnosticsTracePath))
        {
            await _webContext.Tracing.StartAsync(new TracingStartOptions
            {
                Screenshots = true,
                Snapshots = true,
                Sources = true,
            });
            _tracingStarted = true;
        }

        Page = await _webContext.NewPageAsync();
        await Page.GotoAsync(PlaywrightTestSettings.WebBaseUri.ToString(), new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = 120_000,
        });
    }

    private async Task StartMauiAppAsync(string appDataDir)
    {
        var executablePath = AppExecutableLocator.Resolve();
        _cdpPort = GetFreeTcpPort();
        var userDataDir = Path.Combine(Path.GetTempPath(), "mauimudblazor-playwright", $"webview2-{Guid.NewGuid():N}");
        Directory.CreateDirectory(userDataDir);

        var startInfo = new ProcessStartInfo(executablePath)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        startInfo.EnvironmentVariables["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = $"--remote-debugging-port={_cdpPort}";
        startInfo.EnvironmentVariables["WEBVIEW2_USER_DATA_FOLDER"] = userDataDir;
        startInfo.EnvironmentVariables["PLAYWRIGHT_TEST"] = "1";
        startInfo.EnvironmentVariables["PLAYWRIGHT_APP_DATA_DIR"] = appDataDir;

        if (PlaywrightTestSettings.IsFullscreenPreview)
        {
            startInfo.EnvironmentVariables["PLAYWRIGHT_FULLSCREEN"] = "1";
            startInfo.EnvironmentVariables["PLAYWRIGHT_SLOW_MO"] =
                Environment.GetEnvironmentVariable("PLAYWRIGHT_SLOW_MO") ?? "750";
        }

        _appProcess = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Failed to start MAUI application process.");

        await WaitForCdpEndpointAsync(_cdpPort, _appProcess);
    }

    private async Task ConnectToMauiWebViewAsync()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        _browser = await _playwright.Chromium.ConnectOverCDPAsync($"http://127.0.0.1:{_cdpPort}");

        var context = _browser.Contexts.FirstOrDefault()
            ?? throw new InvalidOperationException("No browser context available from WebView2 CDP.");

        Page = context.Pages.FirstOrDefault()
            ?? throw new InvalidOperationException("No page available from WebView2 CDP.");
    }

    public async Task DisposeAsync()
    {
        await CaptureDiagnosticsAsync();

        if (_tracingStarted)
        {
            await _webContext!.Tracing.StopAsync(new TracingStopOptions
            {
                Path = PlaywrightTestSettings.DiagnosticsTracePath,
            });
        }

        if (_videoRecorder is not null)
            await _videoRecorder.DisposeAsync();

        if (_browser is not null)
            await _browser.CloseAsync();

        _playwright?.Dispose();

        if (_appProcess is { HasExited: false })
        {
            _appProcess.Kill(entireProcessTree: true);
            await _appProcess.WaitForExitAsync();
        }
    }

    private async Task CaptureDiagnosticsAsync()
    {
        if (Page is null || Page.IsClosed)
            return;

        if (!string.IsNullOrWhiteSpace(PlaywrightTestSettings.DiagnosticsScreenshotPath))
        {
            var screenshotPath = PlaywrightTestSettings.DiagnosticsScreenshotPath;
            Directory.CreateDirectory(Path.GetDirectoryName(screenshotPath)!);
            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = screenshotPath,
                FullPage = true,
            });
        }

        if (!string.IsNullOrWhiteSpace(PlaywrightTestSettings.DiagnosticsHtmlPath))
        {
            var htmlPath = PlaywrightTestSettings.DiagnosticsHtmlPath;
            Directory.CreateDirectory(Path.GetDirectoryName(htmlPath)!);
            await File.WriteAllTextAsync(htmlPath, await Page.ContentAsync());
        }

        if (!string.IsNullOrWhiteSpace(PlaywrightTestSettings.DiagnosticsContextPath))
        {
            var contextPath = PlaywrightTestSettings.DiagnosticsContextPath;
            Directory.CreateDirectory(Path.GetDirectoryName(contextPath)!);
            var context = new
            {
                testName = PlaywrightTestSettings.DiagnosticsTestName,
                target = Environment.GetEnvironmentVariable("PLAYWRIGHT_TARGET"),
                headless = PlaywrightTestSettings.IsWebHeadless,
                url = Page.Url,
                title = await Page.TitleAsync(),
                capturedAtUtc = DateTimeOffset.UtcNow,
                bodyText = await Page.Locator("body").InnerTextAsync(),
                viewport = Page.ViewportSize,
            };
            await File.WriteAllTextAsync(
                contextPath,
                System.Text.Json.JsonSerializer.Serialize(context, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true,
                }));
        }
    }

    public void Dispose()
    {
        if (_appProcess is { HasExited: false })
            _appProcess.Kill(entireProcessTree: true);
    }

    private static async Task WaitForCdpEndpointAsync(int port, Process process)
    {
        var deadline = DateTime.UtcNow.AddMinutes(2);
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };

        while (DateTime.UtcNow < deadline)
        {
            if (process.HasExited)
                throw new InvalidOperationException($"MAUI application exited before CDP was ready (code {process.ExitCode}).");

            try
            {
                using var response = await http.GetAsync($"http://127.0.0.1:{port}/json/version");
                if (response.StatusCode == HttpStatusCode.OK)
                    return;
            }
            catch
            {
                // WebView2 not listening yet.
            }

            await Task.Delay(500);
        }

        throw new TimeoutException($"Timed out waiting for WebView2 CDP on port {port}.");
    }

    private static int GetFreeTcpPort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    private static string FindRepoRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "MauiMudBlazor.sln")))
                return directory.FullName;

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate repository root (MauiMudBlazor.sln).");
    }
}
