using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Notes;

internal static class NotesScenarios
{
    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/notes");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task AddNoteAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AddEntryAsync(page, action);

    public static Task AssertNoteVisibleAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteVisibleAsync(page, noteText);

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

    public static Task DeleteNoteAsync(IPage page, string noteText) =>
        NotesTestHelper.DeleteNoteAsync(page, noteText);

    public static Task AssertNoteRemovedAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteRemovedAsync(page, noteText);

    public static async Task RunAddAndDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigateAsync(page);
        await AddNoteAsync(page, action);
        await AssertNoteVisibleAsync(page, action.EntryText);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await DeleteNoteAsync(page, action.EntryText);
        await AssertNoteRemovedAsync(page, action.EntryText);
    }
}
