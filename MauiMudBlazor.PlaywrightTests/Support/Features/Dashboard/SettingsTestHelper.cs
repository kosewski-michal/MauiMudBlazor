using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;

internal static class SettingsTestHelper
{
    private const float DefaultTimeoutMs = 30_000;
    private static string LocationSavedText => AppLabels.SettingsLocationSaved;

    public static async Task NavigateAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/settings");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static async Task ToggleSoundSwitchAsync(IPage page)
    {
        var soundSection = page.Locator(".mud-paper")
            .Filter(new LocatorFilterOptions { HasText = AppLabels.SettingsSounds })
            .First;

        var toggle = soundSection.Locator(".mud-switch").First;
        if (PlaywrightTestSettings.IsWebTarget)
        {
            Assert.Equal(0, await toggle.CountAsync());
            return;
        }

        await toggle.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await toggle.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task SaveLocationAsync(IPage page, string cityName)
    {
        var cityInput = page.GetByLabel(AppLabels.SettingsLocationCityName, new PageGetByLabelOptions { Exact = true });

        await cityInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await cityInput.ClickAsync();
        await cityInput.FillAsync(cityName);
        await cityInput.PressAsync("Tab");

        var saveButton = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = AppLabels.SettingsLocationSave,
            Exact = true,
        }).First;

        await saveButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertLocationSavedMessageAsync(IPage page)
    {
        await page.GetByText(LocationSavedText, new PageGetByTextOptions { Exact = true })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }
}
