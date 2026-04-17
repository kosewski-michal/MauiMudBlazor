using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class NavigationHelper
{
    private const int ViewportWidth = 1920;
    private const int ViewportHeight = 1080;
    public const int MobileViewportWidth = 430;
    public const int MobileViewportHeight = 844;
    private const float DefaultTimeoutMs = 30_000;

    public static Task SetDesktopViewportAsync(IPage page) =>
        page.SetViewportSizeAsync(ViewportWidth, ViewportHeight);

    public static Task SetMobileViewportAsync(IPage page) =>
        page.SetViewportSizeAsync(MobileViewportWidth, MobileViewportHeight);

    public static async Task EnsureDrawerClosedAsync(IPage page)
    {
        var drawer = page.Locator(".mud-drawer");
        if (await drawer.CountAsync() == 0 || !await drawer.IsVisibleAsync())
            return;

        // Temporary (mobile) drawers close via backdrop or Escape.
        var backdrop = page.Locator(".mud-overlay-drawer, .mud-drawer-overlay, .mud-overlay").First;
        if (await backdrop.CountAsync() > 0 && await backdrop.IsVisibleAsync())
        {
            await backdrop.ClickAsync(new LocatorClickOptions { Force = true, Position = new() { X = 8, Y = 8 } });
        }
        else
        {
            await page.Keyboard.PressAsync("Escape");
        }

        try
        {
            await drawer.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 5_000,
            });
        }
        catch (TimeoutException)
        {
            // Persistent desktop drawer may stay visible; ignore for screenshots.
        }
    }

    public static async Task WaitForAppReadyAsync(IPage page)
    {
        await SetDesktopViewportAsync(page);

        var welcome = page.Locator(".welcome-container");
        if (await welcome.CountAsync() > 0)
            await welcome.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden, Timeout = 60_000 });

        await page.Locator(".mud-layout").WaitForAsync(new LocatorWaitForOptions { Timeout = 60_000 });
        await EnsureLightModeAsync(page);
    }

    public static async Task NavigateViaMenuAsync(IPage page, MainPageRoute route)
    {
        await TestStepLogger.MeasureAsync($"Navigate via menu: {route.NavLabel}", async () =>
        {
            await EnsureUiReadyForNavigationAsync(page);

            var drawer = page.Locator(".mud-drawer");
            if (!await drawer.IsVisibleAsync())
            {
                await TestStepLogger.MeasureAsync("Open navigation drawer", async () =>
                {
                    var menuButton = page.Locator(".mud-appbar .mud-icon-button").First;
                    await menuButton.ClickAsync(new LocatorClickOptions { Force = true });
                    await drawer.WaitForAsync(new LocatorWaitForOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = DefaultTimeoutMs,
                    });
                });
            }

            var navLink = drawer.GetByText(route.NavLabel, new LocatorGetByTextOptions { Exact = true });
            await TestStepLogger.MeasureAsync(
                $"Select navigation item: {route.NavLabel}",
                () => navLink.ClickAsync(new LocatorClickOptions { Force = true }));

            await TestStepLogger.MeasureAsync(
                $"Wait for view content: {route.NavLabel}",
                () => WaitForPageContentAsync(page, route));
            await PlaywrightTestSettings.UiSettleAsync(page);
        });
    }

    /// <summary>
    /// Navigate by absolute URL on the web host. Prefer this for narrow/mobile viewports
    /// where the temporary drawer is flaky. Falls back to menu navigation on MAUI.
    /// </summary>
    public static Task NavigateByRouteAsync(IPage page, MainPageRoute route)
    {
        if (!PlaywrightTestSettings.IsWebTarget)
            return NavigateViaMenuAsync(page, route);

        return TestStepLogger.MeasureAsync($"Navigate by route: {route.Route}", async () =>
        {
            await EnsureUiReadyForNavigationAsync(page);

            var path = route.Route.TrimStart('/');
            var target = string.IsNullOrEmpty(path)
                ? PlaywrightTestSettings.WebBaseUri
                : new Uri(PlaywrightTestSettings.WebBaseUri, path);

            await page.GotoAsync(target.ToString(), new PageGotoOptions
            {
                WaitUntil = WaitUntilState.DOMContentLoaded,
                Timeout = 120_000,
            });

            await page.Locator(".mud-layout").WaitForAsync(new LocatorWaitForOptions { Timeout = 60_000 });
            await WaitForPageContentAsync(page, route);
            await PlaywrightTestSettings.UiSettleAsync(page);
        });
    }

    public static async Task EnsureUiReadyForNavigationAsync(IPage page)
    {
        await PlaywrightUiHelper.DismissPopoverOverlaysAsync(page);

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var visibleDialog = page.Locator(".mud-dialog-container .mud-dialog").Last;
            if (await visibleDialog.CountAsync() == 0 || !await visibleDialog.IsVisibleAsync())
                return;

            var cancelButton = visibleDialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = AppLabels.DialogCancel,
                Exact = true,
            });

            if (await cancelButton.CountAsync() > 0)
            {
                await PlaywrightUiHelper.ClickDialogActionButtonAsync(page, visibleDialog, AppLabels.DialogCancel);
            }
            else
            {
                await page.Keyboard.PressAsync("Escape");
            }

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.DialogCloseRetryDelayMs);
        }
    }

    public static Task WaitForScreenshotStabilizationAsync(IPage page) =>
        PlaywrightTestSettings.ScreenshotSettleAsync(page);

    public static async Task AssertNoBlazorErrorAsync(IPage page)
    {
        var errorUi = page.Locator("#blazor-error-ui");
        if (await errorUi.CountAsync() == 0)
            return;

        var isVisible = await errorUi.IsVisibleAsync();
        Assert.False(isVisible, "Blazor error UI is visible on the page.");
    }

    private static async Task WaitForPageContentAsync(IPage page, MainPageRoute route)
    {
        if (route.Route == "/daily-plan")
        {
            await page.Locator(".daily-plan-container").WaitForAsync(new LocatorWaitForOptions { Timeout = DefaultTimeoutMs });
            return;
        }

        // Scope to main content — drawer nav labels match the same strings but stay hidden on mobile.
        var main = page.Locator(".mud-main-content");
        var alternateHeading = ResolveAlternateHeading(route.PageHeadingText);
        var heading = main.GetByText(route.PageHeadingText, new LocatorGetByTextOptions { Exact = false });
        if (!string.IsNullOrEmpty(alternateHeading))
            heading = heading.Or(main.GetByText(alternateHeading, new LocatorGetByTextOptions { Exact = false }));

        await heading.First.WaitForAsync(new LocatorWaitForOptions { Timeout = DefaultTimeoutMs });

        if (route.WaitForWeatherLoad)
            await WaitForWeatherSectionAsync(page);
    }

    private static string? ResolveAlternateHeading(string heading)
    {
        // Frozen pairs at call time so shared App_Data language does not break waits.
        string[][] pairs =
        [
            ["Pulpit", "Dashboard"],
            ["Kalendarz", "Calendar"],
            ["Nadchodzące wydarzenia", "Upcoming events"],
            ["Plan dnia", "Daily plan"],
            ["Lista zadań", "To-do list"],
            ["Mikronawyki", "Micro habits"],
            ["Notatki", "Notes"],
            ["Lista tagów", "Tag list"],
            ["Podsumowanie", "Summary"],
            ["Informacje o dniu", "Day information"],
            ["Ustawienia", "Settings"],
            ["Mapa", "Map"],
        ];

        foreach (var pair in pairs)
        {
            if (string.Equals(heading, pair[0], StringComparison.OrdinalIgnoreCase))
                return pair[1];
            if (string.Equals(heading, pair[1], StringComparison.OrdinalIgnoreCase))
                return pair[0];
        }

        return null;
    }

    private static async Task WaitForWeatherSectionAsync(IPage page)
    {
        var progress = page.Locator(".weather-section .mud-progress-linear");
        try
        {
            if (await progress.CountAsync() > 0)
            {
                await progress.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 45_000
                });
            }
        }
        catch (TimeoutException)
        {
            // Weather API may be slow or unavailable; page heading is enough for smoke screenshots.
        }
    }

    public static Task EnsureLightModeAsync(IPage page) =>
        SetThemeAsync(page, dark: false);

    public static Task EnsureDarkModeAsync(IPage page) =>
        SetThemeAsync(page, dark: true);

    private static async Task SetThemeAsync(IPage page, bool dark)
    {
        var themeToggle = page.GetByTestId("theme-toggle");
        await themeToggle.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        if (await IsPageDarkModeAsync(page) == dark)
            return;

        await themeToggle.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });

        // MudBlazor 9 swaps palette CSS variables; it does not add .mud-theme-dark on html.
        await page.WaitForFunctionAsync(
            @"expectedDark => {
                const scheme = getComputedStyle(document.documentElement)
                    .getPropertyValue('--mud-native-html-color-scheme').trim();
                if (scheme === 'dark' || scheme === 'light')
                    return (scheme === 'dark') === expectedDark;
                const toggle = document.querySelector('[data-testid=""theme-toggle""]');
                return toggle?.getAttribute('data-theme') === (expectedDark ? 'dark' : 'light');
            }",
            dark,
            new PageWaitForFunctionOptions { Timeout = 10_000 });

        await PlaywrightTestSettings.ScreenshotSettleAsync(page);
    }

    private static Task<bool> IsPageDarkModeAsync(IPage page) =>
        page.EvaluateAsync<bool>(
            """
            () => {
                const scheme = getComputedStyle(document.documentElement)
                    .getPropertyValue('--mud-native-html-color-scheme').trim();
                if (scheme === 'dark') return true;
                if (scheme === 'light') return false;
                const toggle = document.querySelector('[data-testid="theme-toggle"]');
                return toggle?.getAttribute('data-theme') === 'dark';
            }
            """);
}
