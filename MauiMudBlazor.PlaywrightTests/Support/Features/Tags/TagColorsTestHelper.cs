using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Tags;

internal static class TagColorsTestHelper
{
    private const float DefaultTimeoutMs = 30_000;
    private static string TagAddedSnackbarText => AppLabels.TagAddedSuccess;
    private static string SaveAllSnackbarText => AppLabels.ChangesSaved;

    public static string CreateUniqueTagName(string prefix = "pw-tag")
    {
        var name = $"{prefix}-{Guid.NewGuid():N}";
        return name.Length <= 32 ? name : name[..32];
    }

    public static async Task OpenAddTagDialogAsync(IPage page)
    {
        var button = page.Locator("[data-testid='tag-colors-add-tag']").First;

        await button.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await button.ScrollIntoViewIfNeededAsync();
        await button.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        await AssertAddTagDialogVisibleAsync(page);
    }

    public static async Task AssertAddTagDialogVisibleAsync(IPage page)
    {
        var dialog = await GetVisibleAddTagDialogAsync(page);
        await GetTagNameInput(dialog).WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await dialog.Locator("[data-testid='add-tag-submit']").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task FillTagNameAsync(IPage page, string tagName)
    {
        var dialog = await GetVisibleAddTagDialogAsync(page);
        var input = GetTagNameInput(dialog);

        await input.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await input.ClickAsync();
        await input.FillAsync(tagName);

        Assert.Equal(tagName, await input.InputValueAsync());
    }

    public static async Task ClickDodajButtonAsync(IPage page)
    {
        var dialog = await GetVisibleAddTagDialogAsync(page);
        await DismissCategoryAutocompleteAsync(page, dialog);
        await dialog.Locator("[data-testid='add-tag-submit']").ClickAsync(new LocatorClickOptions
        {
            Timeout = DefaultTimeoutMs,
        });
        await WaitForAddTagDialogClosedAsync(page);
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    private static async Task DismissCategoryAutocompleteAsync(IPage page, ILocator dialog)
    {
        var heading = dialog.GetByText(AppLabels.AddNewTag, new LocatorGetByTextOptions { Exact = true });
        if (await heading.CountAsync() > 0)
        {
            await heading.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
            await PlaywrightTestSettings.UiSettleAsync(page);
            return;
        }

        var title = dialog.Locator(".mud-dialog-title, .mud-typo-h6").First;
        if (await title.CountAsync() > 0)
        {
            await title.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
            await PlaywrightTestSettings.UiSettleAsync(page);
        }
    }

    public static async Task AddTagViaDialogAsync(IPage page, string tagName)
    {
        await OpenAddTagDialogAsync(page);
        await FillTagNameAsync(page, tagName);
        await ClickDodajButtonAsync(page);
        await WaitForTagAddedFeedbackAsync(page, tagName);
        await DismissAddTagDialogIfStillOpenAsync(page);
    }

    private static async Task DismissAddTagDialogIfStillOpenAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog")
            .Filter(new LocatorFilterOptions
            {
                Has = page.Locator("[data-testid='add-tag-submit']"),
            });

        if (await dialog.CountAsync() == 0 || !await dialog.Last.IsVisibleAsync())
            return;

        await NavigationHelper.EnsureUiReadyForNavigationAsync(page);
    }

    public static async Task CancelAddTagDialogAsync(IPage page)
    {
        var dialog = await GetVisibleAddTagDialogAsync(page);
        await PlaywrightUiHelper.ClickDialogActionButtonAsync(page, dialog, AppLabels.DialogCancel);
        await WaitForAddTagDialogClosedAsync(page);
    }

    public static async Task ClickSaveAllAsync(IPage page)
    {
        var saveAllButton = page.Locator("[data-testid='tag-colors-save-all']").First;

        await saveAllButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await saveAllButton.ScrollIntoViewIfNeededAsync();
        await saveAllButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        if (!PlaywrightTestSettings.IsSnackbarSuppressionEnabled)
        {
            var snackbar = page.Locator(".mud-snackbar-content-message")
                .GetByText(SaveAllSnackbarText, new LocatorGetByTextOptions { Exact = true });

            try
            {
                await snackbar.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5_000,
                });
            }
            catch (TimeoutException)
            {
                // Snackbar may disappear quickly.
            }
        }

        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    public static async Task AssertTagVisibleAsync(IPage page, string tagName)
    {
        var chip = GetTagChip(page, tagName);
        await chip.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    private static async Task WaitForTagAddedFeedbackAsync(IPage page, string tagName)
    {
        if (!PlaywrightTestSettings.IsSnackbarSuppressionEnabled)
        {
            var snackbar = page.Locator(".mud-snackbar-content-message")
                .GetByText(TagAddedSnackbarText, new LocatorGetByTextOptions { Exact = true });

            try
            {
                await snackbar.First.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 5_000,
                });
            }
            catch (TimeoutException)
            {
                // Snackbar may disappear quickly; chip visibility is the primary assertion.
            }
        }

        await AssertTagVisibleAsync(page, tagName);
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    private static ILocator GetTagChip(IPage page, string tagName) =>
        page.Locator($"[data-testid='tag-colors-chip'][data-tag-name='{tagName}']").First;

    private static ILocator GetTagNameInput(ILocator dialog) =>
        dialog.GetByLabel(AppLabels.TagNameLabel, new LocatorGetByLabelOptions { Exact = true });

    private static async Task<ILocator> GetVisibleAddTagDialogAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog")
            .Filter(new LocatorFilterOptions
            {
                Has = page.Locator("[data-testid='add-tag-submit']"),
            })
            .Last;

        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        return dialog;
    }

    private static async Task WaitForAddTagDialogClosedAsync(IPage page)
    {
        var dialog = page.Locator(".mud-dialog")
            .Filter(new LocatorFilterOptions
            {
                Has = page.Locator("[data-testid='add-tag-submit']"),
            });

        if (await dialog.CountAsync() == 0)
            return;

        await dialog.Last.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }
}
