using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Todo;

internal static class TodoScenarios
{
    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/todo");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static Task AddTaskAsync(IPage page, AddEntryDialogAction action) =>
        DialogScreenshotHelper.AddEntryAsync(page, action);

    public static Task AssertTaskPendingAsync(IPage page, string taskName) =>
        TodoTestHelper.AssertTaskInSectionAsync(page, "todo-pending-section", taskName);

    public static Task MarkTaskDoneAsync(IPage page, string taskName) =>
        TodoTestHelper.MarkTaskAsDoneAsync(page, taskName);

    public static Task AssertTaskCompletedAsync(IPage page, string taskName) =>
        TodoTestHelper.AssertTaskCompletedAsync(page, taskName);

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

    public static Task DeleteTaskAsync(IPage page, string sectionTestId, string taskName) =>
        TodoTestHelper.DeleteTaskAsync(page, sectionTestId, taskName);

    public static Task AssertTaskRemovedAsync(IPage page, string taskName) =>
        TodoTestHelper.AssertTaskRemovedAsync(page, taskName);

    public static async Task RunAddMarkDoneAndDeleteAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigateAsync(page);
        await AddTaskAsync(page, action);
        await AssertTaskPendingAsync(page, action.EntryText);
        await CaptureScreenshotAsync(page, screenshotsDirectory, action);
        await MarkTaskDoneAsync(page, action.EntryText);
        await AssertTaskCompletedAsync(page, action.EntryText);
        await DeleteTaskAsync(page, "todo-completed-section", action.EntryText);
        await AssertTaskRemovedAsync(page, action.EntryText);
    }
}

internal static class TodoEditScenarios
{
    public const string EditedTaskSuffix = " po edycji";

    public static Task NavigateAsync(IPage page) =>
        TodoScenarios.NavigateAsync(page);

    public static Task AddTaskAsync(IPage page, AddEntryDialogAction action) =>
        TodoScenarios.AddTaskAsync(page, action);

    public static Task AssertTaskPendingAsync(IPage page, string taskName) =>
        TodoScenarios.AssertTaskPendingAsync(page, taskName);

    public static Task EditTaskAsync(IPage page, string currentName, string newName) =>
        TodoTestHelper.EditTaskAsync(page, "todo-pending-section", currentName, newName);

    public static Task DeleteTaskAsync(IPage page, string taskName) =>
        TodoTestHelper.DeleteTaskAsync(page, "todo-pending-section", taskName);

    public static Task AssertTaskRemovedAsync(IPage page, string taskName) =>
        TodoTestHelper.AssertTaskRemovedAsync(page, taskName);

    public static async Task RunFullEditFlowAsync(IPage page, AddEntryDialogAction action, string editedName)
    {
        await NavigateAsync(page);
        await AddTaskAsync(page, action);
        await AssertTaskPendingAsync(page, action.EntryText);
        await EditTaskAsync(page, action.EntryText, editedName);
        await AssertTaskPendingAsync(page, editedName);
        await DeleteTaskAsync(page, editedName);
        await AssertTaskRemovedAsync(page, editedName);
    }
}
