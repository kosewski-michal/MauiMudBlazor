using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Screenshots;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class MainPagesMobileScreenshotTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    private const string CalendarDayDetailsScreenshotFileName = "kalendarz-dzien.png";

    [Fact]
    [Trait("Scenario", "Screenshot")]
    [Trait("Viewport", "Mobile")]
    public async Task MainPages_ProduceMobileScreenshots()
    {
        await SetTestStepAsync("Generating mobile page screenshots (430x844)");
        try
        {
            var mobileDirectory = Path.Combine(fixture.ScreenshotsDirectory, "mobile");
            Directory.CreateDirectory(mobileDirectory);

            var exportDirectory = Environment.GetEnvironmentVariable("PLAYWRIGHT_SCREENSHOT_EXPORT_DIR");
            if (!string.IsNullOrWhiteSpace(exportDirectory))
                Directory.CreateDirectory(exportDirectory);

            await NavigationHelper.SetMobileViewportAsync(fixture.Page);
            // Portfolio shots: no test banner overlay.
            await ClearBannerAsync();

            var savedFiles = new List<string>();

            // Light pass
            await CaptureAllRoutesAsync(mobileDirectory, exportDirectory, savedFiles, dark: false);

            // Dark pass
            await CaptureAllRoutesAsync(mobileDirectory, exportDirectory, savedFiles, dark: true);

            // Light: N routes + calendar day details; dark: same again
            Assert.Equal((MainPageRoutes.All.Count + 1) * 2, savedFiles.Count);
        }
        finally
        {
            await NavigationHelper.SetDesktopViewportAsync(fixture.Page);
            await ClearBannerAsync();
        }
    }

    private async Task CaptureAllRoutesAsync(
        string mobileDirectory,
        string? exportDirectory,
        List<string> savedFiles,
        bool dark)
    {
        var prefix = dark ? "mobile-dark-" : "mobile-";
        var themeLabel = dark ? "dark" : "light";

        foreach (var route in MainPageRoutes.All)
        {
            await MeasureAsync($"Mobile screenshot ({themeLabel}): {route.NavLabel}", async () =>
            {
                await NavigationHelper.NavigateByRouteAsync(fixture.Page, route);
                await NavigationHelper.EnsureDrawerClosedAsync(fixture.Page);
                await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

                if (dark)
                    await NavigationHelper.EnsureDarkModeAsync(fixture.Page);
                else
                    await NavigationHelper.EnsureLightModeAsync(fixture.Page);

                await NavigationHelper.WaitForScreenshotStabilizationAsync(fixture.Page);

                if (route.Route == "/daily-plan")
                    await DailyPlanTestHelper.EnsureTallTilesAsync(fixture.Page);

                await SaveMobileScreenshotAsync(
                    mobileDirectory,
                    exportDirectory,
                    $"{prefix}{route.ScreenshotFileName}",
                    savedFiles);

                if (route.Route == "/")
                {
                    await MeasureAsync($"Mobile screenshot ({themeLabel}): Calendar day details", async () =>
                    {
                        await CalendarTestHelper.SelectTodayAndRevealDayDetailsAsync(fixture.Page);
                        await NavigationHelper.WaitForScreenshotStabilizationAsync(fixture.Page);
                        await SaveMobileScreenshotAsync(
                            mobileDirectory,
                            exportDirectory,
                            $"{prefix}{CalendarDayDetailsScreenshotFileName}",
                            savedFiles);
                    });
                }
            });
        }
    }

    private async Task SaveMobileScreenshotAsync(
        string mobileDirectory,
        string? exportDirectory,
        string fileName,
        List<string> savedFiles)
    {
        var screenshotPath = Path.Combine(mobileDirectory, fileName);
        await fixture.Page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = false,
        });

        Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
        savedFiles.Add(screenshotPath);

        if (!string.IsNullOrWhiteSpace(exportDirectory))
        {
            var exportPath = Path.Combine(exportDirectory, fileName);
            File.Copy(screenshotPath, exportPath, overwrite: true);
        }
    }
}
