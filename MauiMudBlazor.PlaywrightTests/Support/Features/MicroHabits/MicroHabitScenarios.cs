using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.MicroHabits;

internal static class MicroHabitScenarios
{
    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/micro-habits");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task AddHabitAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AddEntryAsync(page, action);

    public static Task AssertHabitPendingAsync(IPage page, string habitName) =>
        MicroHabitTestHelper.AssertHabitInSectionAsync(page, "micro-habit-pending-section", habitName);

    public static Task MarkHabitDoneAsync(IPage page, string habitName) =>
        MicroHabitTestHelper.MarkHabitAsDoneAsync(page, habitName);

    public static Task AssertHabitCompletedAsync(IPage page, string habitName) =>
        MicroHabitTestHelper.AssertHabitCompletedAsync(page, habitName);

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

    public static Task DeleteHabitAsync(IPage page, string habitName) =>
        MicroHabitTestHelper.DeleteHabitAsync(page, "micro-habit-completed-section", habitName);

    public static Task AssertHabitRemovedAsync(IPage page, string habitName) =>
        MicroHabitTestHelper.AssertHabitRemovedAsync(page, habitName);

    public static async Task RunAddMarkDoneAndDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigateAsync(page);
        await AddHabitAsync(page, action);
        await AssertHabitPendingAsync(page, action.EntryText);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await MarkHabitDoneAsync(page, action.EntryText);
        await AssertHabitCompletedAsync(page, action.EntryText);
        await DeleteHabitAsync(page, action.EntryText);
        await AssertHabitRemovedAsync(page, action.EntryText);
    }
}
