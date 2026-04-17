using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;

internal static class DailyPlanTestHelper
{
    public const string DefaultTimeSlot = "10:00";
    private const float DefaultTimeoutMs = 30_000;

    /// <summary>Switch from default compact rows to tall tiles (if not already).</summary>
    public static async Task EnsureTallTilesAsync(IPage page)
    {
        var container = page.Locator(".daily-plan-container");
        await container.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        var tallGrid = container.Locator(".time-grid-container:not(.compact-view), .shared-time-grid-container:not(.compact-view)");
        if (await tallGrid.CountAsync() > 0 && await tallGrid.First.IsVisibleAsync())
            return;

        var toggle = container.Locator("[data-testid='daily-plan-toggle-compact']");
        await toggle.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await toggle.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await tallGrid.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await PlaywrightTestSettings.ScreenshotSettleAsync(page);
    }

    public static async Task OpenAddDialogViaTimeSlotAsync(IPage page, string timeSlot)
    {
        await CloseOpenEventDialogAsync(page);

        var slot = page.Locator(".daily-plan-container")
            .Locator($"[data-testid='daily-plan-time-slot'][data-slot-time='{timeSlot}']")
            .First;

        await slot.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await slot.ScrollIntoViewIfNeededAsync();
        await slot.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await dialog.Locator(".mud-dialog-content").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task CloseOpenEventDialogAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog-container .mud-dialog")
            .Filter(new LocatorFilterOptions
            {
                Has = page.Locator("[data-testid='calendar-event-save']"),
            })
            .Last;

        if (await dialog.CountAsync() == 0 || !await dialog.IsVisibleAsync())
            return;

        var closeButton = dialog.Locator("button[aria-label='Anuluj']").First;
        if (await closeButton.CountAsync() > 0)
            await closeButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        else
            await page.Keyboard.PressAsync("Escape");

        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task AssertDialogStartTimeAsync(IPage page, string timeSlot)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var startTimeInput = dialog.GetByLabel(AppLabels.EventFrom, new LocatorGetByLabelOptions { Exact = true });

        if (await startTimeInput.CountAsync() == 0)
            startTimeInput = dialog.Locator(".mud-input-control-input input").First;

        await startTimeInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        var value = await startTimeInput.InputValueAsync();
        Assert.Contains(timeSlot, value);
    }

    public static async Task AssertEventBlockInGridAsync(IPage page, string entryText, string timeSlot)
    {
        var eventBlock = page.Locator(".daily-plan-container")
            .Locator($"[data-testid='daily-plan-event-block'][data-event-title='{entryText}']")
            .First;

        await eventBlock.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await eventBlock.GetByText(timeSlot, new LocatorGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task DeleteEventBlockAsync(IPage page, string entryText)
    {
        var deleteButton = page.Locator(".daily-plan-container")
            .Locator($"[data-testid='daily-plan-event-block'][data-event-title='{entryText}']")
            .Locator("[data-testid='daily-plan-event-delete']")
            .First;

        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await DialogScreenshotHelper.ConfirmDeleteAsync(page);
    }

    public static async Task AssertEventBlockRemovedAsync(IPage page, string entryText)
    {
        var eventBlock = page.Locator(".daily-plan-container")
            .Locator($"[data-testid='daily-plan-event-block'][data-event-title='{entryText}']");

        if (await eventBlock.CountAsync() == 0)
            return;

        await eventBlock.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }
}
