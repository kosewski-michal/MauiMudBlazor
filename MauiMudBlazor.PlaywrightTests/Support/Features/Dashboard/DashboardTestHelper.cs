using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;

internal static class DashboardTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task NavigateToDashboardAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
        await page.GetByText(AppLabels.DashboardTitle, new PageGetByTextOptions { Exact = false }).First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task ClickDashboardLinkAsync(IPage page, string linkText)
    {
        var link = page.Locator(".dashboard-page")
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = linkText,
                Exact = true,
            });

        await link.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await link.First.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static Task AssertDailyPlanPageAsync(IPage page) =>
        page.Locator(".daily-plan-container").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

    public static Task AssertTodoPageAsync(IPage page) =>
        page.Locator("[data-testid='todo-pending-section']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

    public static Task AssertMicroHabitPageAsync(IPage page) =>
        page.Locator("[data-testid='micro-habit-pending-section']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
}
