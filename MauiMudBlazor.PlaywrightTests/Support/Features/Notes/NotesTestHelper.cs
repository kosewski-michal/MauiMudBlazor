using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Notes;

internal static class NotesTestHelper
{
    private const float DefaultTimeoutMs = 30_000;

    public static async Task AssertNoteVisibleAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        await card.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task DeleteNoteAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        var deleteButton = card.Locator("[data-testid='note-delete']");

        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await DialogScreenshotHelper.ConfirmDeleteAsync(page);
    }

    public static async Task RestoreNoteAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        var restoreButton = card.Locator("[data-testid='note-restore']");

        await restoreButton.ScrollIntoViewIfNeededAsync();
        await restoreButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task PermanentlyDeleteNoteAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        var deleteButton = card.Locator("[data-testid='note-delete']");

        await deleteButton.ScrollIntoViewIfNeededAsync();
        await deleteButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await DialogScreenshotHelper.ConfirmDeleteAsync(page);
    }

    public static async Task NavigateToDeletedNotesAsync(IPage page)
    {
        var deletedPage = page.Locator("[data-testid='deleted-notes-page']");
        if (await deletedPage.CountAsync() > 0 && await deletedPage.First.IsVisibleAsync())
            return;

        await EnsureOnNotesPageAsync(page);
        await EnsureNotesToolbarVisibleAsync(page);
        await NavigationHelper.EnsureUiReadyForNavigationAsync(page);

        for (var attempt = 0; attempt < 4; attempt++)
        {
            if (await TryOpenDeletedNotesViaMenuAsync(page, deletedPage))
                return;

            await PlaywrightTestSettings.StepDelayAsync(page);
        }

        if (await TryClickVisibleDeletedNotesLinkAsync(page, deletedPage))
            return;

        Assert.Fail("Could not navigate to deleted notes page.");
    }

    private static async Task<bool> TryOpenDeletedNotesViaMenuAsync(IPage page, ILocator deletedPage)
    {
        var menuButton = page.Locator("[data-testid='notes-settings-menu']").First;

        await menuButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await menuButton.ScrollIntoViewIfNeededAsync();
        await menuButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.MenuNavigationDelayAsync(page);

        var popover = page.Locator(".mud-popover-open").Last;
        try
        {
            await popover.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 5_000,
            });
        }
        catch (TimeoutException)
        {
            // Popover class may differ; continue to menu item lookup.
        }

        var menuItem = page.Locator("[data-testid='notes-deleted-menu-item']").Last;
        if (await menuItem.CountAsync() == 0)
            return false;

        try
        {
            await menuItem.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 5_000,
            });
        }
        catch (TimeoutException)
        {
            return false;
        }

        await menuItem.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });

        try
        {
            await deletedPage.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }

    private static async Task<bool> TryClickVisibleDeletedNotesLinkAsync(IPage page, ILocator deletedPage)
    {
        var clicked = await page.EvaluateAsync<bool>(
            """
            () => {
                const links = document.querySelectorAll("a[href='/notes/deleted']");
                for (const link of links) {
                    const rect = link.getBoundingClientRect();
                    if (rect.width > 0 && rect.height > 0) {
                        link.click();
                        return true;
                    }
                }
                return false;
            }
            """);

        if (!clicked)
            return false;

        await deletedPage.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        return true;
    }

    private static async Task EnsureOnNotesPageAsync(IPage page)
    {
        var addNoteButton = page.Locator("[data-testid='notes-add-note']");
        if (await addNoteButton.CountAsync() > 0 && await addNoteButton.First.IsVisibleAsync())
            return;

        var route = MainPageRoutes.All.First(static r => r.Route == "/notes");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    private static async Task EnsureNotesToolbarVisibleAsync(IPage page)
    {
        await EnsureNotesTopSectionExpandedAsync(page);
    }

    private static async Task EnsureNotesTopSectionExpandedAsync(IPage page)
    {
        var addNoteButton = page.Locator("[data-testid='notes-add-note']").First;
        var expandButton = page.Locator("[data-testid='notes-top-section-toggle']").First;
        if (await expandButton.GetAttributeAsync("aria-expanded") != "true")
        {
            await expandButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
            await addNoteButton.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
        }

        await page.WaitForFunctionAsync("""
        () => {
            const toggle = document.querySelector("[data-testid='notes-top-section-toggle']");
            const filter = document.querySelector("[data-testid='notes-tag-filter-expand']");
            const list = document.querySelector("[data-scroll-container='true']");
            return toggle?.getAttribute("aria-expanded") === "true" && filter && list &&
                list.getBoundingClientRect().top >= filter.getBoundingClientRect().bottom;
        }
        """, null, new PageWaitForFunctionOptions
        {
            Timeout = DefaultTimeoutMs,
        });
    }

    private static async Task<ILocator> WaitForDeletedNotesMenuItemAsync(IPage page)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);

        while (DateTime.UtcNow < deadline)
        {
            var testIdItem = page.Locator("[data-testid='notes-deleted-menu-item']").Last;
            if (await testIdItem.CountAsync() > 0 && await testIdItem.IsVisibleAsync())
                return testIdItem;

            var roleItem = page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions
            {
                Name = AppLabels.DeletedNotesTitle,
                Exact = true,
            }).Last;

            if (await roleItem.CountAsync() > 0 && await roleItem.IsVisibleAsync())
                return roleItem;

            var linkItem = page.Locator("a[href='/notes/deleted']").Last;
            if (await linkItem.CountAsync() > 0 && await linkItem.IsVisibleAsync())
                return linkItem;

            await page.WaitForTimeoutAsync(PlaywrightTestSettings.DialogPollIntervalMs);
        }

        return page.Locator("[data-testid='notes-deleted-menu-item']").Last;
    }

    public static async Task AssertNoteRemovedAsync(IPage page, string noteText)
    {
        var card = page.Locator($"[data-testid='note-card'][data-note-text='{noteText}']");

        if (await card.CountAsync() == 0)
            return;

        await card.First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task OpenNoteEditDialogAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        var editButton = card.Locator("[data-testid='note-edit']");

        await editButton.ScrollIntoViewIfNeededAsync();
        await editButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task SetNoteDialogBodyAsync(IPage page, string newText)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var bodyInput = dialog.GetByLabel(AppLabels.NoteContent, new LocatorGetByLabelOptions { Exact = true });

        if (await bodyInput.CountAsync() == 0)
            bodyInput = dialog.Locator(".mud-input-control-input textarea").First;

        await bodyInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await bodyInput.ClickAsync();
        await bodyInput.FillAsync(newText);
        await bodyInput.PressAsync("Tab");
        await NavigationHelper.WaitForScreenshotStabilizationAsync(page);
    }

    public static async Task SaveNoteDialogAsync(IPage page)
    {
        var saveButton = page.Locator("[data-testid='note-dialog-save']").Last;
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

        Assert.False(await saveButton.IsDisabledAsync(), "Note save button stayed disabled.");
        await PlaywrightUiHelper.DismissSnackbarsAsync(page);
        await PlaywrightUiHelper.DismissPopoverOverlaysAsync(page);
        await saveButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialogContainer = page.Locator(".mud-dialog-container");
        if (await dialogContainer.CountAsync() > 0)
        {
            try
            {
                await dialogContainer.Last.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = DefaultTimeoutMs,
                });
            }
            catch (TimeoutException exception)
            {
                var dialog = page.Locator(".mud-dialog").Last;
                var validationMessages = await dialog
                    .Locator(".mud-input-error, .mud-input-helper-text")
                    .AllInnerTextsAsync();
                var snackbars = await page.Locator(".mud-snackbar").AllInnerTextsAsync();
                throw new TimeoutException(
                    $"Note dialog remained open after save. Dialog text: '{await dialog.InnerTextAsync()}'. " +
                    $"Validation: '{string.Join(" | ", validationMessages)}'. " +
                    $"Snackbars: '{string.Join(" | ", snackbars)}'.",
                    exception);
            }
        }
    }

    public static async Task EditNoteAsync(IPage page, string currentText, string newText)
    {
        await OpenNoteEditDialogAsync(page, currentText);
        await SetNoteDialogBodyAsync(page, newText);
        await SaveNoteDialogAsync(page);
    }

    public static async Task AddCustomTagInNoteDialogAsync(IPage page, string tagName)
    {
        var dialog = page.Locator(".mud-dialog").Last;
        var tagInput = dialog.GetByPlaceholder(AppLabels.TagComposerCustomTagPlaceholder, new LocatorGetByPlaceholderOptions { Exact = true });

        if (await tagInput.CountAsync() == 0)
            tagInput = dialog.Locator(".tag-composer-input input").First;

        await tagInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await tagInput.FillAsync(tagName);
        await dialog.Locator("[data-testid='tag-composer-add-custom-tag']")
            .ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });

        await dialog.Locator(".mud-chip")
            .GetByText(tagName, new LocatorGetByTextOptions { Exact = true })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertNoteHasTagAsync(IPage page, string noteText, string tagName)
    {
        var card = GetNoteCard(page, noteText);
        await card.Locator(".mud-chip")
            .GetByText(tagName, new LocatorGetByTextOptions { Exact = true })
            .First
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task AddNoteWithExistingTagAsync(IPage page, string noteText, string tagName)
    {
        await EnsureOnNotesPageAsync(page);
        await EnsureNotesTopSectionExpandedAsync(page);
        await ClearNotesTagFilterAsync(page);

        var addButton = page.Locator("[data-testid='notes-add-note']").First;
        await addButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await SetNoteDialogBodyAsync(page, noteText);
        await EnsureNoteDialogTagComposerExpandedAsync(dialog);

        var tagChip = dialog.Locator($"[data-testid='note-dialog-tag-chip'][data-tag-name='{tagName}']").First;
        await tagChip.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await tagChip.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);
        await SaveNoteDialogAsync(page);
    }

    private static async Task EnsureNoteDialogTagComposerExpandedAsync(ILocator dialog)
    {
        var tagInput = dialog.Locator(".tag-composer-input input").First;
        if (await tagInput.CountAsync() > 0 && await tagInput.IsVisibleAsync())
            return;

        var composerHeader = dialog.Locator(".mud-expansion-panel-header").First;
        await composerHeader.ScrollIntoViewIfNeededAsync();
        await composerHeader.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });

        await tagInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await PlaywrightTestSettings.StepDelayAsync(dialog.Page!);
    }

    private static async Task ClearNotesTagFilterAsync(IPage page)
    {
        var clearButton = page.Locator("[data-testid='notes-tag-filter-panel']")
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = AppLabels.NotesClearFilter,
                Exact = true,
            })
            .First;

        if (await clearButton.CountAsync() == 0)
            return;

        await clearButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await clearButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task FilterNotesBySearchAsync(IPage page, string searchText)
    {
        await EnsureNotesToolbarVisibleAsync(page);

        var searchInput = page.GetByLabel(AppLabels.NotesSearch, new PageGetByLabelOptions { Exact = true });

        if (await searchInput.CountAsync() == 0)
            searchInput = page.Locator(".mud-input-control-input input").First;

        await searchInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await searchInput.ClickAsync();
        await searchInput.FillAsync(searchText);
        await searchInput.PressAsync("Enter");
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task FilterNotesByTagAsync(IPage page, string tagName)
    {
        await EnsureOnNotesPageAsync(page);
        await EnsureNotesTopSectionExpandedAsync(page);

        var panel = page.Locator("[data-testid='notes-tag-filter-panel']").First;
        await panel.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await EnsureTagFilterPanelExpandedAsync(page, panel);

        var tagChip = panel.Locator($"[data-testid='notes-filter-tag-chip'][data-tag-name='{tagName}']").First;
        if (await tagChip.CountAsync() == 0)
            tagChip = panel.GetByText(tagName, new LocatorGetByTextOptions { Exact = true }).First;

        await tagChip.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Attached,
            Timeout = DefaultTimeoutMs,
        });
        await tagChip.ScrollIntoViewIfNeededAsync();
        await tagChip.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.UiSettleAsync(page);
    }

    private static async Task EnsureTagFilterPanelExpandedAsync(IPage page, ILocator panel)
    {
        var chipHost = panel.Locator("[data-testid='notes-filter-tag-chip']").First;
        if (await chipHost.CountAsync() > 0 && await chipHost.IsVisibleAsync())
            return;

        var expand = panel.Locator("[data-testid='notes-tag-filter-expand']").First;
        await expand.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await expand.ScrollIntoViewIfNeededAsync();
        await expand.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);

        await chipHost.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task PinNoteAsync(IPage page, string noteText)
    {
        var card = GetNoteCard(page, noteText);
        var pinButton = card.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = AppLabels.NotePinAria,
            Exact = true,
        });

        await pinButton.ScrollIntoViewIfNeededAsync();
        await pinButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs });
        await PlaywrightTestSettings.StepDelayAsync(page);
    }

    public static async Task AssertNotePinnedAsync(IPage page, string noteText, bool pinned)
    {
        var card = GetNoteCard(page, noteText);
        var expectedState = pinned ? "true" : "false";
        var pinButton = card.Locator($"[data-testid='note-pin'][data-pinned='{expectedState}']");
        await pinButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
    }

    public static async Task AddNoteWithTagAsync(IPage page, string noteText, string tagName)
    {
        await EnsureOnNotesPageAsync(page);
        await EnsureNotesTopSectionExpandedAsync(page);
        await ClearNotesTagFilterAsync(page);

        var addButton = page.Locator("[data-testid='notes-add-note']").First;
        await addButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });
        await addButton.ClickAsync(new LocatorClickOptions { Timeout = DefaultTimeoutMs, Force = true });
        await PlaywrightTestSettings.StepDelayAsync(page);

        var dialog = page.Locator(".mud-dialog").Last;
        await dialog.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await SetNoteDialogBodyAsync(page, noteText);
        await EnsureNoteDialogTagComposerExpandedAsync(dialog);
        await AddCustomTagInNoteDialogAsync(page, tagName);
        await SaveNoteDialogAsync(page);
    }

    private static ILocator GetNoteCard(IPage page, string noteText) =>
        page.Locator($"[data-testid='note-card'][data-note-text='{noteText}']").First;
}
