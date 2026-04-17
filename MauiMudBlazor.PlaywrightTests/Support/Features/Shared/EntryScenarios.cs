using Microsoft.Playwright;
using System;
using Xunit;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

internal static class EntryScenarios
{
    public static Task NavigateAsync(IPage page, string routePath) =>
        TestStepLogger.MeasureAsync($"Navigate to {routePath}", async () =>
        {
            var route = MainPageRoutes.All.First(r => r.Route == routePath);
            await NavigationHelper.NavigateViaMenuAsync(page, route);
            await NavigationHelper.AssertNoBlazorErrorAsync(page);
        });

    public static Task AddEntryAsync(IPage page, AddEntryDialogAction action) =>
        TestStepLogger.MeasureAsync($"Add entry: {action.EntryText}", async () =>
        {
            await DialogScreenshotHelper.AddEntryAsync(page, action);
        });

    public static Task AssertEntryVisibleAsync(IPage page, AddEntryDialogAction action) =>
        TestStepLogger.MeasureAsync($"Verify entry visible: {action.EntryText}", async () =>
        {
            await DialogScreenshotHelper.AssertEntryVisibleAsync(page, action);
        });

    public static Task<string> CaptureScreenshotAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action) =>
        TestStepLogger.MeasureAsync($"Capture screenshot: {action.EntryText}", async () =>
        {
            var screenshotPath = await DialogScreenshotHelper.CaptureScreenshotAsync(
                page,
                screenshotsDirectory,
                action);

            Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
            return screenshotPath;
        });

    public static Task DeleteEntryAsync(IPage page, AddEntryDialogAction action) =>
        TestStepLogger.MeasureAsync($"Delete entry: {action.EntryText}", async () =>
        {
            await DialogScreenshotHelper.DeleteEntryAsync(page, action);
        });

    public static Task AssertEntryRemovedAsync(IPage page, AddEntryDialogAction action) =>
        TestStepLogger.MeasureAsync($"Verify entry removed: {action.EntryText}", async () =>
        {
            await DialogScreenshotHelper.AssertEntryRemovedAsync(page, action);
        });

    public static async Task RunAddVerifyDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigateAsync(page, action.Route);
        await AddEntryAsync(page, action);
        await AssertEntryVisibleAsync(page, action);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await DeleteEntryAsync(page, action);
        await AssertEntryRemovedAsync(page, action);
    }
}
