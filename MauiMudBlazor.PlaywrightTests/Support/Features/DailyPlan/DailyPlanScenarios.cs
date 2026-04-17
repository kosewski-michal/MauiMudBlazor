using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;

internal static class DailyPlanScenarios
{
    public const string DefaultTimeSlot = DailyPlanTestHelper.DefaultTimeSlot;

    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/daily-plan");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task OpenAddDialogViaTimeSlotAsync(IPage page, string timeSlot) =>
        DailyPlanTestHelper.OpenAddDialogViaTimeSlotAsync(page, timeSlot);

    public static Task AssertDialogStartTimeAsync(IPage page, string timeSlot) =>
        DailyPlanTestHelper.AssertDialogStartTimeAsync(page, timeSlot);

    public static Task FillAndSaveEntryAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.FillAndSaveEntryAsync(page, action);

    public static Task AssertEventBlockInGridAsync(IPage page, string entryText, string timeSlot) =>
        DailyPlanTestHelper.AssertEventBlockInGridAsync(page, entryText, timeSlot);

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

    public static Task DeleteEventBlockAsync(IPage page, string entryText) =>
        DailyPlanTestHelper.DeleteEventBlockAsync(page, entryText);

    public static Task AssertEventBlockRemovedAsync(IPage page, string entryText) =>
        DailyPlanTestHelper.AssertEventBlockRemovedAsync(page, entryText);

    public static async Task RunAddViaTimeSlotVerifyAndDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action,
        string timeSlot)
    {
        await NavigateAsync(page);
        await OpenAddDialogViaTimeSlotAsync(page, timeSlot);
        await AssertDialogStartTimeAsync(page, timeSlot);
        await FillAndSaveEntryAsync(page, action);
        await AssertEventBlockInGridAsync(page, action.EntryText, timeSlot);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await DeleteEventBlockAsync(page, action.EntryText);
        await AssertEventBlockRemovedAsync(page, action.EntryText);
    }
}
