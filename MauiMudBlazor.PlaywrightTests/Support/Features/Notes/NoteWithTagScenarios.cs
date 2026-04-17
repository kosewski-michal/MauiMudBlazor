using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Tags;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Notes;

internal static class NoteWithTagScenarios
{
    public const string DefaultNoteText = "PW notatka z tagiem testowa";

    public static string CreateUniqueTagName() =>
        TagColorsTestHelper.CreateUniqueTagName("pwtag");

    public static async Task NavigateToNotesAsync(IPage page)
    {
        var route = MainPageRoutes.All.First(static r => r.Route == "/notes");
        await NavigationHelper.NavigateViaMenuAsync(page, route);
        await NavigationHelper.AssertNoBlazorErrorAsync(page);
    }

    public static async Task EnsureCatalogTagAsync(IPage page, string tagName)
    {
        await TagColorsScenarios.NavigateAsync(page);
        await TagColorsScenarios.SubmitTagAsync(page, tagName);
        await TagColorsScenarios.AssertTagListedAsync(page, tagName);
        await TagColorsTestHelper.ClickSaveAllAsync(page);
    }

    public static Task AddNoteWithTagAsync(IPage page, string noteText, string tagName) =>
        NotesTestHelper.AddNoteWithTagAsync(page, noteText, tagName);

    public static Task AddNoteWithCatalogTagAsync(IPage page, string noteText, string tagName) =>
        NotesTestHelper.AddNoteWithExistingTagAsync(page, noteText, tagName);

    public static Task AssertNoteVisibleAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteVisibleAsync(page, noteText);

    public static Task AssertNoteHasTagAsync(IPage page, string noteText, string tagName) =>
        NotesTestHelper.AssertNoteHasTagAsync(page, noteText, tagName);

    public static Task FilterNotesBySearchAsync(IPage page, string searchText) =>
        NotesTestHelper.FilterNotesBySearchAsync(page, searchText);

    public static Task FilterNotesByCatalogTagAsync(IPage page, string tagName) =>
        NotesTestHelper.FilterNotesByTagAsync(page, tagName);

    public static Task DeleteNoteAsync(IPage page, string noteText) =>
        NotesTestHelper.DeleteNoteAsync(page, noteText);

    public static Task AssertNoteRemovedAsync(IPage page, string noteText) =>
        NotesTestHelper.AssertNoteRemovedAsync(page, noteText);

    public static async Task RunFullNoteWithTagFlowAsync(IPage page, string noteText, string tagName)
    {
        await EnsureCatalogTagAsync(page, tagName);
        await NavigateToNotesAsync(page);
        await AddNoteWithCatalogTagAsync(page, noteText, tagName);
        await AssertNoteVisibleAsync(page, noteText);
        await AssertNoteHasTagAsync(page, noteText, tagName);
        await FilterNotesByCatalogTagAsync(page, tagName);
        await AssertNoteVisibleAsync(page, noteText);
        await DeleteNoteAsync(page, noteText);
        await AssertNoteRemovedAsync(page, noteText);
    }
}
