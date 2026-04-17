using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;

internal static class QuickSearchTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task OpenPaletteAsync(IPage page)
    {
        var button = page.Locator("[data-testid='quick-search-open']").First;
        await button.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });
        await button.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await page.Locator("[data-testid='quick-search-input']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });
    }

    public static async Task OpenPaletteWithShortcutAsync(IPage page)
    {
        await page.Keyboard.PressAsync("Control+K");
        await page.Locator("[data-testid='quick-search-input']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });
    }

    public static async Task SearchAsync(IPage page, string phrase)
    {
        var input = page.Locator("[data-testid='quick-search-input']");
        await input.FillAsync(phrase);
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertNotesGroupContainsAsync(IPage page, string phrase)
    {
        var group = page.Locator("[data-testid='quick-search-group-notes']");
        await group.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        var result = group.Locator("[data-testid='quick-search-result']").Filter(new LocatorFilterOptions
        {
            HasText = phrase
        });
        await result.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });
    }

    public static async Task OpenFirstMatchingNoteResultAsync(IPage page, string phrase)
    {
        var result = page.Locator("[data-testid='quick-search-group-notes']")
            .Locator("[data-testid='quick-search-result']")
            .Filter(new LocatorFilterOptions { HasText = phrase })
            .First;

        await result.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertNoteEditDialogAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog-container .mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        var text = await dialog.InnerTextAsync();
        Assert.Contains(AppLabels.AriaEditNote, text);
    }
}
