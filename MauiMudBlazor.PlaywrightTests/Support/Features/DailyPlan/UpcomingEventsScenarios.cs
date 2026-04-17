using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;

internal static class UpcomingEventsScenarios
{
    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/upcoming-events");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task AddEntryAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AddEntryAsync(page, action);

    public static Task AssertEntryVisibleAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AssertEntryVisibleAsync(page, action);

    public static async Task<string> CaptureScreenshotAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        var screenshotPath = await DialogScreenshotHelper.CaptureScreenshotAsync(
            page,
            screenshotsDirectory,
            action);

        Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
        return screenshotPath;
    }

    public static Task DeleteEntryAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.DeleteEntryAsync(page, action);

    public static Task AssertEntryRemovedAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AssertEntryRemovedAsync(page, action);

    public static async Task RunAddVerifyDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigateAsync(page);
        await AddEntryAsync(page, action);
        await AssertEntryVisibleAsync(page, action);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await DeleteEntryAsync(page, action);
        await AssertEntryRemovedAsync(page, action);
    }
}
