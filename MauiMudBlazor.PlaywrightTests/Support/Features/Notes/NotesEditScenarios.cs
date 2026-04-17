using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Notes;

internal static class NotesEditScenarios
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

    public static Task EditNoteAsync(IPage page, string currentText, string newText) =>
        NotesTestHelper.EditNoteAsync(page, currentText, newText);

    public static Task AssertNoteVisibleAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteVisibleAsync(page, noteText);

    public static Task DeleteNoteAsync(IPage page, string noteText) =>
        NotesTestHelper.DeleteNoteAsync(page, noteText);

    public static Task AssertNoteRemovedAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteRemovedAsync(page, noteText);

    public static async Task RunFullEditFlowAsync(IPage page, string originalText, string editedText)
    {
        await NavigateToNotesAsync(page);
        await AddNoteAsync(page, originalText);
        await EditNoteAsync(page, originalText, editedText);
        await AssertNoteVisibleAsync(page, editedText);
        await DeleteNoteAsync(page, editedText);
        await AssertNoteRemovedAsync(page, editedText);
    }
}
