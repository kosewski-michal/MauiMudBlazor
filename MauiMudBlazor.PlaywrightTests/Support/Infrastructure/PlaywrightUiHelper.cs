using Microsoft.Playwright;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class PlaywrightUiHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task DismissPopoverOverlaysAsync(IPage page)
    {
        var visibleDialog = page.Locator(".mud-dialog-container .mud-dialog").Last;

        if (await visibleDialog.CountAsync() > 0 && await visibleDialog.IsVisibleAsync())
        {
            await WaitForPopoverOverlaysHiddenAsync(page);
            return;
        }

        await page.Keyboard.PressAsync("Escape");
        await PlaywrightTestSettings.DialogDismissDelayAsync(page);
        await WaitForPopoverOverlaysHiddenAsync(page);
    }

    public static async Task DismissSnackbarsAsync(IPage page)
    {
        var closeButtons = page.Locator(".mud-snackbar-close-button");
        var count = await closeButtons.CountAsync();

        for (var index = count - 1; index >= 0; index--)
        {
            var closeButton = closeButtons.Nth(index);
            if (!await closeButton.IsVisibleAsync())
                continue;

            await closeButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
            await closeButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = DefaultTimeoutMs,
            });
        }
    }

    public static async Task ClickDialogActionButtonAsync(IPage page, ILocator dialog, string buttonLabel)
    {
        await DismissSnackbarsAsync(page);
        await DismissPopoverOverlaysAsync(page);

        var actionButton = dialog.Locator(".mud-dialog-actions")
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = buttonLabel,
                Exact = true,
            });
        if (await actionButton.CountAsync() == 0)
        {
            actionButton = dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = buttonLabel,
                Exact = true,
            });
        }

        await actionButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (!await actionButton.IsDisabledAsync())
                break;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.ButtonEnablePollIntervalMs);
        }

        await actionButton.ScrollIntoViewIfNeededAsync();
        await actionButton.ClickAsync(new LocatorClickOptions
        {
            Timeout = DefaultTimeoutMs,
            Force = true,
        });
    }

    private static async Task WaitForPopoverOverlaysHiddenAsync(IPage page)
    {
        var popoverOverlay = page.Locator(".mud-popover-provider .mud-overlay");

        if (await popoverOverlay.CountAsync() == 0)
            return;

        try
        {
            await popoverOverlay.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = 2_000,
            });
        }
        catch (TimeoutException)
        {
            // Popover still open; avoid Escape when a dialog is visible (Escape closes MudDialog).
        }
    }
}
