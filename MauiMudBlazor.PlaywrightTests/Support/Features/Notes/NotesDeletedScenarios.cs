using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Notes;

internal static class NotesDeletedScenarios
{
    public static async Task NavigateToNotesAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/notes");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static async Task AddNoteAsync(IPage page, string noteText)
    {
        await DialogScreenshotHelper.AddEntryAsync(
            page,
            AddEntryDialogActions.Notes with { EntryText = noteText });
        await NotesTestHelper.AssertNoteVisibleAsync(page, noteText);
    }

    public static async Task SoftDeleteNoteAsync(IPage page, string noteText)
    {
        await NotesTestHelper.DeleteNoteAsync(page, noteText);
        await NotesTestHelper.AssertNoteRemovedAsync(page, noteText);
    }

    public static async Task OpenDeletedNotesAndAssertNoteAsync(IPage page, string noteText)
    {
        await NotesTestHelper.NavigateToDeletedNotesAsync(page);
        await NotesTestHelper.AssertNoteVisibleAsync(page, noteText);
    }

    public static async Task RestoreNoteFromTrashAsync(IPage page, string noteText)
    {
        await NotesTestHelper.RestoreNoteAsync(page, noteText);
        await NotesTestHelper.AssertNoteRemovedAsync(page, noteText);
    }

    public static async Task AssertNoteOnNotesPageAsync(IPage page, string noteText)
    {
        await NavigateToNotesAsync(page);
        await NotesTestHelper.AssertNoteVisibleAsync(page, noteText);
    }

    public static async Task PermanentlyDeleteFromTrashAsync(IPage page, string noteText)
    {
        await NotesTestHelper.PermanentlyDeleteNoteAsync(page, noteText);
        await NotesTestHelper.AssertNoteRemovedAsync(page, noteText);
    }

    public static async Task RunFullDeleteRestoreAndPermanentDeleteAsync(IPage page, string noteText)
    {
        await NavigateToNotesAsync(page);
        await AddNoteAsync(page, noteText);
        await SoftDeleteNoteAsync(page, noteText);
        await OpenDeletedNotesAndAssertNoteAsync(page, noteText);
        await RestoreNoteFromTrashAsync(page, noteText);
        await AssertNoteOnNotesPageAsync(page, noteText);
        await SoftDeleteNoteAsync(page, noteText);
        await OpenDeletedNotesAndAssertNoteAsync(page, noteText);
        await PermanentlyDeleteFromTrashAsync(page, noteText);
    }
}
