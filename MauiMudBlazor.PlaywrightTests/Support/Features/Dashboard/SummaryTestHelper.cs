using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;

internal static class SummaryTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task NavigateToSummaryAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/summary");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static async Task SelectPeriodTypeAsync(IPage page, string periodLabel)
    {
        await PlaywrightUiHelper.DismissPopoverOverlaysAsync(page);

        var selectRoot = page.Locator(".mud-main-content .mud-select").First;
        await selectRoot.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        var listbox = page.Locator(".mud-popover-open .mud-list").Last;
        const int maxAttempts = 3;
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            await selectRoot.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
            await PlaywrightTestSettings.StepDelayAsync(page);

            try
            {
                await listbox.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 3_000,
                });
                break;
            }
            catch (TimeoutException) when (attempt < maxAttempts - 1)
            {
                await page.Keyboard.PressAsync("Escape");
                await PlaywrightTestSettings.DialogDismissDelayAsync(page);
            }
        }

        await listbox.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await listbox.GetByText(periodLabel, new LocatorGetByTextOptions { Exact = true }).Last
            .ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);
    }

    public static async Task AssertMonthPeriodUiAsync(IPage page)
    {
        var monthPicker = page.GetByText(AppLabels.SelectMonth, new PageGetByTextOptions { Exact = false });
        var noData = page.GetByText(AppLabels.SummaryNoData, new PageGetByTextOptions { Exact = false });

        if (await monthPicker.CountAsync() > 0)
        {
            await monthPicker.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
            return;
        }

        await noData.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }
}
