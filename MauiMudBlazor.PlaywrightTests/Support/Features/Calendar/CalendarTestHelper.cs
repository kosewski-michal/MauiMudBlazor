using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;

internal static class CalendarTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static Task SwitchToWeekViewAsync(IPage page) =>
        MeasureAsync("Switch to week view", () => SwitchToWeekViewCoreAsync(page));

    private static async Task SwitchToWeekViewCoreAsync(IPage page)
    {
        await ClickViewButtonAsync(page, "[data-testid='calendar-view-week']");
        await page.Locator(".calendar-week-view").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static Task SwitchToMonthViewAsync(IPage page) =>
        MeasureAsync("Switch to month view", () => SwitchToMonthViewCoreAsync(page));

    private static async Task SwitchToMonthViewCoreAsync(IPage page)
    {
        await ClickViewButtonAsync(page, "[data-testid='calendar-view-month']");
        await page.Locator(".calendar-month-grid").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static Task SwitchToMonthVerticalViewAsync(IPage page) =>
        MeasureAsync("Switch to vertical month view", () => SwitchToMonthVerticalViewCoreAsync(page));

    private static async Task SwitchToMonthVerticalViewCoreAsync(IPage page)
    {
        await ClickViewButtonAsync(page, "[data-testid='calendar-view-month-vertical']");
        await page.Locator(".calendar-month-vertical-view").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static Task AssertEventInMonthVerticalViewAsync(IPage page, string entryText) =>
        MeasureAsync($"Verify event in vertical month view: {entryText}", async () =>
        {
            await AssertEventInMonthVerticalViewCoreAsync(page, entryText);
        });

    private static async Task AssertEventInMonthVerticalViewCoreAsync(IPage page, string entryText)
    {
        await page.Locator(".calendar-month-vertical-view")
            .Locator(".item-card")
            .GetByText(entryText, new LocatorGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static Task AssertEventDotInMonthViewAsync(IPage page, string entryText) =>
        MeasureAsync($"Verify event dot in month view: {entryText}", async () =>
        {
            await AssertEventDotInMonthViewCoreAsync(page, entryText);
        });

    private static async Task AssertEventDotInMonthViewCoreAsync(IPage page, string entryText)
    {
        var dot = page.Locator($"[data-testid='calendar-day-dot'][data-event-title*='{entryText}']").First;
        await dot.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static Task AssertEventInWeekViewAsync(IPage page, string entryText) =>
        MeasureAsync($"Verify event in week view: {entryText}", async () =>
        {
            await AssertEventInWeekViewCoreAsync(page, entryText);
        });

    private static async Task AssertEventInWeekViewCoreAsync(IPage page, string entryText)
    {
        await page.Locator(".calendar-week-view")
            .Locator(".item-card")
            .GetByText(entryText, new LocatorGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static Task OpenAddEventDialogAsync(IPage page) =>
        MeasureAsync("Open add-event dialog", () => OpenAddEventDialogCoreAsync(page));

    private static async Task OpenAddEventDialogCoreAsync(IPage page)
    {
        await ClickTodayThenAddEventAsync(page);
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await page.Locator("[data-testid='calendar-event-title']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static Task ClickTodayThenAddEventAsync(IPage page) =>
        MeasureAsync("Select today and open add-event action", () => ClickTodayThenAddEventCoreAsync(page));

    public static Task SelectTodayAndRevealDayDetailsAsync(IPage page) =>
        MeasureAsync("Select today and scroll to day details", () => SelectTodayAndRevealDayDetailsCoreAsync(page));

    private static async Task SelectTodayAndRevealDayDetailsCoreAsync(IPage page)
    {
        var today = DateTime.Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var todayCell = page.Locator($"[data-testid='calendar-day-cell'][data-date='{today}']");
        await todayCell.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await todayCell.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });

        var dayDetails = page.Locator("[data-testid='calendar-day-details']");
        await dayDetails.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await dayDetails.ScrollIntoViewIfNeededAsync();
        await PlaywrightTestSettings.ScreenshotSettleAsync(page);
    }

    private static async Task ClickTodayThenAddEventCoreAsync(IPage page)
    {
        await SelectTodayAndRevealDayDetailsCoreAsync(page);
        await page.Locator("[data-testid='calendar-day-details']")
            .Locator("[data-testid='calendar-day-add-event']")
            .ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
    }

    public static Task CancelEventDialogAsync(IPage page) =>
        MeasureAsync("Cancel event dialog", () => CancelEventDialogCoreAsync(page));

    private static async Task CancelEventDialogCoreAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var cancelButton = dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = AppLabels.DialogCancel,
            Exact = true,
        });
        await cancelButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await cancelButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static Task CaptureNewEventDialogScreenshotAsync(IPage page, string screenshotsDirectory) =>
        MeasureAsync("Capture event-dialog screenshot", () => CaptureNewEventDialogScreenshotCoreAsync(page, screenshotsDirectory));

    private static async Task CaptureNewEventDialogScreenshotCoreAsync(IPage page, string screenshotsDirectory)
    {
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);

        var screenshotPath = Path.Combine(screenshotsDirectory, "kalendarz-nowe-wydarzenie.png");
        await page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = true,
        });

        Assert.True(File.Exists(screenshotPath), $"Screenshot was not saved: {screenshotPath}");
    }

    public static Task OpenEventEditDialogAsync(IPage page, string entryText) =>
        MeasureAsync($"Open event edit dialog: {entryText}", () => OpenEventEditDialogCoreAsync(page, entryText));

    private static async Task OpenEventEditDialogCoreAsync(IPage page, string entryText)
    {
        var card = page.Locator(".item-card")
            .Filter(new LocatorFilterOptions { HasText = entryText })
            .First;

        await card.ScrollIntoViewIfNeededAsync();
        await card.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await page.GetByText(AppLabels.EventDialogEditTitle, new PageGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static Task SetEventTitleAsync(IPage page, string title) =>
        MeasureAsync($"Set event title: {title}", () => SetEventTitleCoreAsync(page, title));

    private static async Task SetEventTitleCoreAsync(IPage page, string title)
    {
        var titleInput = page.Locator("[data-testid='calendar-event-title']").Last;
        await titleInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await titleInput.ClickAsync();
        await titleInput.FillAsync(title);
        await titleInput.PressAsync("Tab");
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    public static Task SaveEventDialogAsync(IPage page) =>
        MeasureAsync("Save event dialog", () => SaveEventDialogCoreAsync(page));

    private static async Task SaveEventDialogCoreAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var saveButton = dialog.Locator("[data-testid='calendar-event-save']");
        await saveButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (!await saveButton.IsDisabledAsync())
                break;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.ButtonEnablePollIntervalMs);
        }

        Assert.False(await saveButton.IsDisabledAsync(), "Save button stayed disabled after filling required fields.");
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

    public static Task ToggleFilterChipAsync(IPage page, string chipLabel) =>
        MeasureAsync($"Toggle filter chip: {chipLabel}", () => ToggleFilterChipCoreAsync(page, chipLabel));

    private static async Task ToggleFilterChipCoreAsync(IPage page, string chipLabel)
    {
        var chip = page.Locator(".calendar-filter-chip")
            .Filter(new LocatorFilterOptions { HasText = chipLabel })
            .First;

        await chip.ScrollIntoViewIfNeededAsync();
        await chip.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static Task AssertFilterChipActiveAsync(IPage page, string chipLabel, bool active) =>
        MeasureAsync($"Verify filter chip '{chipLabel}' active={active}", () => AssertFilterChipActiveCoreAsync(page, chipLabel, active));

    private static async Task AssertFilterChipActiveCoreAsync(IPage page, string chipLabel, bool active)
    {
        var chip = page.Locator(".calendar-filter-chip")
            .Filter(new LocatorFilterOptions { HasText = chipLabel })
            .First;

        var className = await chip.GetAttributeAsync("class") ?? string.Empty;
        var isFilled = className.Contains("mud-chip-filled", StringComparison.Ordinal);

        Assert.Equal(active, isFilled);
    }

    private static async Task ClickViewButtonAsync(IPage page, string selector)
    {
        var button = page.Locator(selector).First;
        if (!await button.IsVisibleAsync())
        {
            var toggleButton = page.Locator("[data-testid='calendar-toggle-header-controls']");
            await toggleButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
            await button.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
        }

        await button.ScrollIntoViewIfNeededAsync();
        await button.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);
    }

    private static Task MeasureAsync(string operation, Func<Task> action) =>
        TestStepLogger.MeasureAsync($"Calendar: {operation}", action);
}
