using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Todo;

internal static class TodoTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task AssertTaskInSectionAsync(IPage page, string sectionTestId, string taskName)
    {
        var row = GetTaskRow(page, sectionTestId, taskName);
        await row.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task MarkTaskAsDoneAsync(IPage page, string taskName)
    {
        var row = GetTaskRow(page, "todo-pending-section", taskName);
        var checkbox = row.GetByRole(AriaRole.Checkbox);

        await checkbox.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await checkbox.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertTaskCompletedAsync(IPage page, string taskName)
    {
        var row = GetTaskRow(page, "todo-completed-section", taskName);
        await row.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await row.Locator(".todo-task-completed")
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task DeleteTaskAsync(IPage page, string sectionTestId, string taskName)
    {
        var row = GetTaskRow(page, sectionTestId, taskName);
        var deleteButton = row.Locator("[data-testid='todo-delete']");

        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await DialogScreenshotHelper.ConfirmDeleteAsync(page);
    }

    public static async Task AssertTaskRemovedAsync(IPage page, string taskName)
    {
        var row = page.Locator($"[data-testid='todo-row'][data-task-name='{taskName}']");

        if (await row.CountAsync() == 0)
            return;

        await row.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task OpenTaskEditDialogAsync(IPage page, string sectionTestId, string taskName)
    {
        var row = GetTaskRow(page, sectionTestId, taskName);
        var editButton = row.Locator("[data-testid='todo-edit']");

        await editButton.ScrollIntoViewIfNeededAsync();
        await editButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task SetTaskNameInDialogAsync(IPage page, string newTaskName)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var nameInput = dialog.GetByLabel(AppLabels.TodoTaskName, new LocatorGetByLabelOptions { Exact = true });

        if (await nameInput.CountAsync() == 0)
            nameInput = dialog.Locator(".mud-input-control-input input").First;

        await nameInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await nameInput.ClickAsync();
        await nameInput.FillAsync(newTaskName);
        await nameInput.PressAsync("Tab");
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);
    }

    public static async Task SaveTaskDialogAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var saveButton = dialog.Locator("[data-testid='todo-dialog-save']");
        await saveButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await saveButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialogContainer = page.Locator(".mud-dialog-container");
        if (await dialogContainer.CountAsync() > 0)
        {
            await dialogContainer.Last.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = DefaultTimeoutMs,
            });
        }
    }

    public static async Task EditTaskAsync(IPage page, string sectionTestId, string currentName, string newName)
    {
        await OpenTaskEditDialogAsync(page, sectionTestId, currentName);
        await SetTaskNameInDialogAsync(page, newName);
        await SaveTaskDialogAsync(page);
    }

    private static ILocator GetTaskRow(IPage page, string sectionTestId, string taskName) =>
        page.Locator($"[data-testid='{sectionTestId}']")
            .Locator($"[data-testid='todo-row'][data-task-name='{taskName}']")
            .First;
}
