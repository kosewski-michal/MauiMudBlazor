using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Screenshots;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class MainPagesScreenshotTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    public async Task MainPages_ProduceScreenshots()
    {
        await SetTestStepAsync("Generating page screenshots");
        try
        {
            var savedFiles = new List<string>();

            foreach (var route in MainPageRoutes.All)
            {
                await UpdateTestStepAsync($"Screenshot: {route.NavLabel}");
                await NavigationHelper.NavigateViaMenuAsync(fixture.Page, route);
                await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

                var screenshotPath = Path.Combine(fixture.ScreenshotsDirectory, route.ScreenshotFileName);
                await fixture.Page.ScreenshotAsync(new()
                {
                    Path = screenshotPath,
                    FullPage = true,
                });

                Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
                savedFiles.Add(screenshotPath);
            }

            Assert.Equal(MainPageRoutes.All.Count, savedFiles.Count);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

