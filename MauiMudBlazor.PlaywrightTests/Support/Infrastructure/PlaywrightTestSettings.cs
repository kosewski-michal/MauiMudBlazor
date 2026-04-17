using Microsoft.Playwright;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class PlaywrightTestSettings
{
    public static bool IsSnackbarSuppressionEnabled =>
        string.Equals(
            Environment.GetEnvironmentVariable("PLAYWRIGHT_SUPPRESS_SNACKBARS"),
            "1",
            StringComparison.Ordinal);

    public const int UiSettleDelayMs = 100;

    public const int MenuNavigationDelayMs = 250;

    public const int ScreenshotSettleDelayMs = 250;

    public const int DialogDismissDelayMs = 100;

    public const int DialogCloseRetryDelayMs = 100;

    public const int DialogPollIntervalMs = 75;

    public const int ButtonEnablePollIntervalMs = 50;

    public static bool IsFullscreenPreview =>
        string.Equals(Environment.GetEnvironmentVariable("PLAYWRIGHT_FULLSCREEN"), "1", StringComparison.Ordinal);

    public static bool IsWebHeadless =>
        string.Equals(Environment.GetEnvironmentVariable("PLAYWRIGHT_HEADLESS"), "1", StringComparison.Ordinal);

    public static string? DiagnosticsTracePath =>
        Environment.GetEnvironmentVariable("PLAYWRIGHT_DIAGNOSTICS_TRACE_PATH");

    public static string? DiagnosticsScreenshotPath =>
        Environment.GetEnvironmentVariable("PLAYWRIGHT_DIAGNOSTICS_SCREENSHOT_PATH");

    public static string? DiagnosticsHtmlPath =>
        Environment.GetEnvironmentVariable("PLAYWRIGHT_DIAGNOSTICS_HTML_PATH");

    public static string? DiagnosticsContextPath =>
        Environment.GetEnvironmentVariable("PLAYWRIGHT_DIAGNOSTICS_CONTEXT_PATH");

    public static string? DiagnosticsTestName =>
        Environment.GetEnvironmentVariable("PLAYWRIGHT_DIAGNOSTICS_TEST_NAME");

    public static bool IsWebTarget
    {
        get
        {
            var target = Environment.GetEnvironmentVariable("PLAYWRIGHT_TARGET")?.Trim().ToLowerInvariant();
            return target switch
            {
                null or "" or "maui" => false,
                "web" => true,
                _ => throw new InvalidOperationException(
                    $"Unsupported PLAYWRIGHT_TARGET '{target}'. Use 'maui' or 'web'."),
            };
        }
    }

    public static Uri WebBaseUri
    {
        get
        {
            var value = Environment.GetEnvironmentVariable("PLAYWRIGHT_WEB_BASE_URL") ?? "http://localhost:5262/";
            if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
                || uri.Scheme is not ("http" or "https"))
            {
                throw new InvalidOperationException(
                    $"PLAYWRIGHT_WEB_BASE_URL must be an absolute HTTP or HTTPS URL. Received '{value}'.");
            }

            return uri;
        }
    }

    public static float WebBrowserSlowMoMs
    {
        get
        {
            var value = Environment.GetEnvironmentVariable("PLAYWRIGHT_SLOW_MO");
            if (value is null)
                return 150;

            if (!int.TryParse(value, out var slowMo) || slowMo < 0)
                throw new InvalidOperationException("PLAYWRIGHT_SLOW_MO must be a non-negative integer.");

            return slowMo;
        }
    }

    public static bool IsVideoRecordingEnabled =>
        string.Equals(Environment.GetEnvironmentVariable("PLAYWRIGHT_RECORD_VIDEO"), "1", StringComparison.Ordinal);

    public static int SlowMoMs =>
        int.TryParse(Environment.GetEnvironmentVariable("PLAYWRIGHT_SLOW_MO"), out var slowMo) && slowMo > 0
            ? slowMo
            : 0;

    public static Task UiSettleAsync(IPage page)
    {
        var delay = UiSettleDelayMs + SlowMoMs;
        return delay <= 0 ? Task.CompletedTask : page.WaitForTimeoutAsync(delay);
    }

    public static Task MenuNavigationDelayAsync(IPage page)
    {
        var delay = MenuNavigationDelayMs + SlowMoMs;
        return delay <= 0 ? Task.CompletedTask : page.WaitForTimeoutAsync(delay);
    }

    public static Task ScreenshotSettleAsync(IPage page)
    {
        var delay = ScreenshotSettleDelayMs + SlowMoMs;
        return delay <= 0 ? Task.CompletedTask : page.WaitForTimeoutAsync(delay);
    }

    public static Task DialogDismissDelayAsync(IPage page)
    {
        var delay = DialogDismissDelayMs + SlowMoMs;
        return delay <= 0 ? Task.CompletedTask : page.WaitForTimeoutAsync(delay);
    }

    /// <summary>Preview-only extra delay; no-op in normal test runs.</summary>
    public static Task StepDelayAsync(IPage page) => UiSettleAsync(page);
}
