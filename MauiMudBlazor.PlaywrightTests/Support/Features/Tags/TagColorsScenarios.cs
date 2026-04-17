using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Tags;

internal static class TagColorsScenarios
{
    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/notes/tag-colors");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task OpenAddTagDialogAsync(IPage page) =>
        TagColorsTestHelper.OpenAddTagDialogAsync(page);

    public static Task AssertAddTagDialogReadyAsync(IPage page) =>
        TagColorsTestHelper.AssertAddTagDialogVisibleAsync(page);

    public static Task CancelAddTagDialogAsync(IPage page) =>
        TagColorsTestHelper.CancelAddTagDialogAsync(page);

    public static Task FillTagNameAsync(IPage page, string tagName) =>
        TagColorsTestHelper.FillTagNameAsync(page, tagName);

    public static Task ClickDodajAsync(IPage page) =>
        TagColorsTestHelper.ClickDodajButtonAsync(page);

    public static Task SubmitTagAsync(IPage page, string tagName) =>
        TagColorsTestHelper.AddTagViaDialogAsync(page, tagName);

    public static Task AssertTagListedAsync(IPage page, string tagName) =>
        TagColorsTestHelper.AssertTagVisibleAsync(page, tagName);

    public static async Task<string> CaptureScreenshotAsync(IPage page, string screenshotsDirectory, string fileName)
    {
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);

        var screenshotPath = Path.Combine(screenshotsDirectory, fileName);
        await page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = true,
        });

        Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
        return screenshotPath;
    }

    public static async Task RunFullAddTagFlowAsync(
        IPage page,
        string screenshotsDirectory,
        string tagName,
        string screenshotFileName)
    {
        await NavigateAsync(page);
        await SubmitTagAsync(page, tagName);
        await AssertTagListedAsync(page, tagName);
        await CaptureScreenshotAsync(page, screenshotsDirectory, screenshotFileName);
    }
}
