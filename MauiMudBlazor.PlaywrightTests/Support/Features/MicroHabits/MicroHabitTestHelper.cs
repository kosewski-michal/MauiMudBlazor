using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.MicroHabits;

internal static class MicroHabitTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task AssertHabitInSectionAsync(IPage page, string sectionTestId, string habitName)
    {
        var row = GetHabitRow(page, sectionTestId, habitName);
        await row.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task MarkHabitAsDoneAsync(IPage page, string habitName)
    {
        var row = GetHabitRow(page, "micro-habit-pending-section", habitName);
        var checkbox = row.GetByRole(AriaRole.Checkbox);

        await checkbox.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await checkbox.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertHabitCompletedAsync(IPage page, string habitName)
    {
        var row = GetHabitRow(page, "micro-habit-completed-section", habitName);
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

    public static async Task DeleteHabitAsync(IPage page, string sectionTestId, string habitName)
    {
        var row = GetHabitRow(page, sectionTestId, habitName);
        var deleteButton = row.Locator("[data-testid='micro-habit-delete']");

        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await DialogScreenshotHelper.ConfirmDeleteAsync(page);
    }

    public static async Task AssertHabitRemovedAsync(IPage page, string habitName)
    {
        var row = page.Locator($"[data-testid='micro-habit-row'][data-task-name='{habitName}']");
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            if (await row.CountAsync() == 0)
                return;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.DialogPollIntervalMs);
        }

        Assert.True(false, $"Micro habit '{habitName}' was still visible.");
    }

    private static ILocator GetHabitRow(IPage page, string sectionTestId, string habitName) =>
        page.Locator($"[data-testid='{sectionTestId}']")
            .Locator($"[data-testid='micro-habit-row'][data-task-name='{habitName}']")
            .First;
}
