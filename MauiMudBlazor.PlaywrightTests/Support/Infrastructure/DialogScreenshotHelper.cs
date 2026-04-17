using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class DialogScreenshotHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task AddEntryAsync(IPage page, AddEntryDialogAction action)
    {
        await OpenAddDialogAsync(page, action);
        await FillRequiredFieldsAsync(page, action);
        await ClickSaveAsync(page, action);
        await WaitForDialogClosedAsync(page);
    }

    public static Task AssertEntryVisibleAsync(IPage page, AddEntryDialogAction action) =>
        WaitForEntryOnPageAsync(page, action);

    public static async Task<string> CaptureScreenshotAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);

        var screenshotPath = Path.Combine(screenshotsDirectory, action.ScreenshotFileName);
        await page.ScreenshotAsync(new()
        {
            Path = screenshotPath,
            FullPage = true,
        });

        return screenshotPath;
    }

    public static Task DeleteEntryAsync(IPage page, AddEntryDialogAction action) =>
        DeleteAddedEntryAsync(page, action);

    public static Task AssertEntryRemovedAsync(IPage page, AddEntryDialogAction action) =>
        WaitForEntryRemovedAsync(page, action);

    public static Task ConfirmDeleteAsync(IPage page) =>
        ConfirmDeleteDialogAsync(page);

    public static async Task FillAndSaveEntryAsync(IPage page, AddEntryDialogAction action)
    {
        await FillRequiredFieldsAsync(page, action);
        await ClickSaveAsync(page, action);
        await WaitForDialogClosedAsync(page);
    }

    public static async Task<string> CaptureAddedEntryAsync(
        IPage page,
        string screenshotsDirectory,
        AddEntryDialogAction action)
    {
        await AddEntryAsync(page, action);
        await AssertEntryVisibleAsync(page, action);

        var screenshotPath = await CaptureScreenshotAsync(page, screenshotsDirectory, action);

        if (action.SupportsCleanup)
        {
            await DeleteEntryAsync(page, action);
            await PlaywrightTestSettings.StepDelayAsync(page);
        }

        return screenshotPath;
    }

    private static async Task OpenAddDialogAsync(IPage page, AddEntryDialogAction action)
    {
        if (action.Route == "/calendar")
        {
            await CalendarTestHelper.ClickTodayThenAddEventAsync(page);
        }
        else
        {
            var button = await ResolveAddButtonAsync(page, action);
            await button.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
            await button.ScrollIntoViewIfNeededAsync();
            await button.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        }

        var dialog = await WaitForActiveDialogAsync(page, action);
        await dialog.Locator(".mud-dialog-content").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    private static async Task<ILocator> WaitForActiveDialogAsync(IPage page, AddEntryDialogAction action)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            if (!string.IsNullOrWhiteSpace(action.SaveButtonTestId))
            {
                var eventDialog = page.Locator(".mud-dialog")
                    .Filter(new LocatorFilterOptions
                    {
                        Has = page.Locator($"[data-testid='{action.SaveButtonTestId}']"),
                    })
                    .Last;

                if (await eventDialog.CountAsync() > 0 && await eventDialog.IsVisibleAsync())
                    return eventDialog;
            }

            var dialogs = page.Locator(".mud-dialog");
            var count = await dialogs.CountAsync();

            for (var index = count - 1; index >= 0; index--)
            {
                var dialog = dialogs.Nth(index);
                if (!await dialog.IsVisibleAsync())
                    continue;

                if (await dialog.GetByLabel(action.RequiredFieldLabel, new LocatorGetByLabelOptions { Exact = true }).CountAsync() > 0)
                    return dialog;

                if (!string.IsNullOrWhiteSpace(action.SaveButtonTestId) &&
                    await dialog.Locator($"[data-testid='{action.SaveButtonTestId}']").CountAsync() > 0)
                    return dialog;

                if (await dialog.Locator(".mud-input-control-input input, .mud-input-control-input textarea").CountAsync() > 0)
                    return dialog;
            }

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.DialogPollIntervalMs);
        }

        return page.Locator(".mud-dialog").Last;
    }

    private static async Task FillRequiredFieldsAsync(IPage page, AddEntryDialogAction action)
    {
        var dialog = await WaitForActiveDialogAsync(page, action);
        ILocator input;
        if (action.SaveButtonTestId == "calendar-event-save")
        {
            input = dialog.Locator("[data-testid='calendar-event-title']").First;
        }
        else
        {
            input = dialog.GetByLabel(action.RequiredFieldLabel, new LocatorGetByLabelOptions { Exact = true });

            if (await input.CountAsync() == 0)
            {
                var inputSelector = action.RequiredFieldLabel == AppLabels.NoteContent ? "textarea" : "input";
                input = dialog.Locator($".mud-input-control-input {inputSelector}, .mud-input-slot {inputSelector}, {inputSelector}").First;
            }
        }

        await input.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await input.ClickAsync();
        if (action.SaveButtonTestId == "calendar-event-save")
        {
            await input.FillAsync(string.Empty);
            await input.PressSequentiallyAsync(action.EntryText);
        }
        else
        {
            await input.FillAsync(action.EntryText);
        }
        await input.PressAsync("Tab");
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    private static async Task ClickSaveAsync(IPage page, AddEntryDialogAction action)
    {
        var dialog = await WaitForActiveDialogAsync(page, action);

        if (!string.IsNullOrWhiteSpace(action.SaveButtonTestId))
        {
            var saveButton = dialog.Locator($"[data-testid='{action.SaveButtonTestId}']").Last;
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

            Assert.False(await saveButton.IsDisabledAsync(), "Save button should be active in the dialog header.");
            await saveButton.ScrollIntoViewIfNeededAsync();
            await PlaywrightUiHelper.DismissSnackbarsAsync(page);
            await PlaywrightUiHelper.DismissPopoverOverlaysAsync(page);
            await saveButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
            return;
        }

        var saveButtonByRole = dialog.Locator(".mud-dialog-actions")
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = action.SaveButtonLabel,
                Exact = true,
            });

        await saveButtonByRole.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (!await saveButtonByRole.IsDisabledAsync())
                break;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.ButtonEnablePollIntervalMs);
        }

        Assert.False(await saveButtonByRole.IsDisabledAsync(), "Save button stayed disabled after filling required fields.");

        await PlaywrightUiHelper.ClickDialogActionButtonAsync(page, dialog, action.SaveButtonLabel);
    }

    private static async Task WaitForDialogClosedAsync(IPage page)
    {
        var dialogContainer = page.Locator(".mud-dialog-container");

        if (await dialogContainer.CountAsync() == 0)
            return;

        await dialogContainer.Last.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }

    private static async Task WaitForEntryOnPageAsync(IPage page, AddEntryDialogAction action)
    {
        if (action.Route == "/calendar")
        {
            await WaitForCalendarEntryAsync(page, action);
            return;
        }

        if (action.Route == "/upcoming-events")
        {
            await WaitForUpcomingEventsEntryAsync(page, action);
            return;
        }

        await page.Locator(".mud-main-content")
            .GetByText(action.EntryText, new LocatorGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    private static async Task WaitForCalendarEntryAsync(IPage page, AddEntryDialogAction action)
    {
        await OpenTodayDetailsViaDotAsync(page, action.EntryText);
        await PlaywrightTestSettings.UiSettleAsync(page);
        await WaitForEventCardTextAsync(page, action.EntryText, page.Locator(".mud-main-content"));
    }

    private static async Task WaitForUpcomingEventsEntryAsync(IPage page, AddEntryDialogAction action)
    {
        await WaitForEventCardTextAsync(page, action.EntryText, page.Locator(".upcoming-events-container"));
    }

    private static async Task OpenTodayDetailsViaDotAsync(IPage page, string entryText)
    {
        var dotByTitle = page.Locator($"[data-testid='calendar-day-dot'][data-event-title*='{entryText}']").First;

        if (await dotByTitle.CountAsync() > 0)
        {
            await dotByTitle.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
            await dotByTitle.ScrollIntoViewIfNeededAsync();
            await dotByTitle.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
            return;
        }

        var todayCell = page.Locator(".calendar-month-grid .mud-paper[style*='#BD93F9']").First;

        if (await todayCell.CountAsync() == 0)
        {
            var dayNumber = DateTime.Today.Day.ToString();
            todayCell = page.Locator(".calendar-month-grid .mud-paper:not([style*='opacity: 0.5'])")
                .Filter(new LocatorFilterOptions
                {
                    Has = page.Locator(".mud-typography-caption").GetByText(dayNumber, new LocatorGetByTextOptions { Exact = true }),
                })
                .First;
        }

        await todayCell.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        var dot = todayCell.Locator($"[data-testid='calendar-day-dot'][data-event-title*='{entryText}']");

        if (await dot.CountAsync() == 0)
            dot = todayCell.Locator("[data-testid='calendar-day-dot']").First;

        await dot.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await dot.ScrollIntoViewIfNeededAsync();
        await dot.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
    }

    private static async Task WaitForEventCardTextAsync(IPage page, string entryText, ILocator scope)
    {
        await scope.Locator(".item-card")
            .GetByText(entryText, new LocatorGetByTextOptions { Exact = false })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    private static async Task DeleteAddedEntryAsync(IPage page, AddEntryDialogAction action)
    {
        if (action.Route == "/calendar")
            await OpenTodayDetailsViaDotAsync(page, action.EntryText);

        var deleteButton = ResolveDeleteButton(page, action);
        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.UiSettleAsync(page);
        await ConfirmDeleteDialogAsync(page);
        await WaitForEntryRemovedAsync(page, action);
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    private static async Task ConfirmDeleteDialogAsync(IPage page)
    {
        await PlaywrightUiHelper.DismissSnackbarsAsync(page);
        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        var confirmButton = dialog.Locator(".mud-dialog-actions")
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = AppLabels.ActionDelete,
                Exact = true,
            });

        await confirmButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await WaitForDialogClosedAsync(page);
    }

    private static async Task WaitForEntryRemovedAsync(IPage page, AddEntryDialogAction action)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            if (await GetMatchingEntryCountAsync(page, action) == 0)
                return;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.DialogPollIntervalMs);
        }

        Assert.True(false, $"Entry '{action.EntryText}' was still visible on {action.Route}.");
    }

    private static async Task<int> GetMatchingEntryCountAsync(IPage page, AddEntryDialogAction action) =>
        action.Route switch
        {
            "/todo" => await page.Locator($"[data-testid='todo-row'][data-task-name='{action.EntryText}']").CountAsync(),
            "/micro-habits" => await page.Locator($"[data-testid='micro-habit-row'][data-task-name='{action.EntryText}']").CountAsync(),
            "/upcoming-events" => await page.Locator(".upcoming-events-container .item-card")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText })
                .CountAsync(),
            "/daily-plan" => await page.Locator($"[data-testid='daily-plan-event-block'][data-event-title='{action.EntryText}']")
                .CountAsync(),
            "/calendar" => await page.Locator(".item-card")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText })
                .CountAsync(),
            _ => await page.Locator(".mud-main-content")
                .GetByText(action.EntryText, new LocatorGetByTextOptions { Exact = false })
                .CountAsync(),
        };

    private static ILocator GetEntryScope(IPage page, string route) =>
        route switch
        {
            "/upcoming-events" => page.Locator(".upcoming-events-container"),
            "/todo" => page.Locator(".todo-row"),
            "/micro-habits" => page.Locator(".todo-row"),
            _ => page.Locator(".mud-main-content"),
        };

    private static ILocator ResolveDeleteButton(IPage page, AddEntryDialogAction action)
    {
        if (!string.IsNullOrWhiteSpace(action.DeleteTestId) &&
            action.Route is "/calendar" or "/upcoming-events" or "/daily-plan")
        {
            return page.Locator(".item-card")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText })
                .First
                .Locator("xpath=ancestor::*[.//button[@data-testid='calendar-event-delete']][1]")
                .Locator($"[data-testid='{action.DeleteTestId}']")
                .First;
        }

        if (!string.IsNullOrWhiteSpace(action.DeleteAriaLabel) &&
            action.Route is "/calendar" or "/upcoming-events" or "/daily-plan")
        {
            return page.Locator(".item-card")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText })
                .First
                .Locator($"xpath=ancestor::*[.//button[@aria-label='{AppLabels.AriaDeleteEvent}']][1]")
                .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
                {
                    Name = action.DeleteAriaLabel,
                    Exact = true,
                })
                .First;
        }

        if (!string.IsNullOrWhiteSpace(action.DeleteAriaLabel))
        {
            return page.Locator(".mud-paper")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText })
                .First
                .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
                {
                    Name = action.DeleteAriaLabel,
                    Exact = true,
                });
        }

        return page.Locator(".todo-row")
            .Filter(new LocatorFilterOptions { HasText = action.EntryText })
            .First
            .Locator(".todo-actions button.mud-icon-button")
            .Last;
    }

    private static async Task<ILocator> ResolveAddButtonAsync(IPage page, AddEntryDialogAction action)
    {
        if (!string.IsNullOrWhiteSpace(action.ButtonSelector))
            return page.Locator(action.ButtonSelector).First;

        if (string.IsNullOrWhiteSpace(action.ButtonLabel))
            throw new InvalidOperationException($"Add dialog action for '{action.Route}' has no button selector or label.");

        var mainContent = page.Locator(".mud-main-content");
        var button = mainContent.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = action.ButtonLabel,
            Exact = true,
        });

        if (await button.CountAsync() > 0)
            return button.First;

        return page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = action.ButtonLabel,
            Exact = true,
        }).First;
    }
}
