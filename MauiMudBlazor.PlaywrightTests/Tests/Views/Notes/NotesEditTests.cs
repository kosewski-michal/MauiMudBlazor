using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Notes;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class NotesEditTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddNoteForEdit()
    {
        await SetTestStepAsync("Step01: Adding note for edit");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka przed edycja");
            await NotesEditScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesEditScenarios.AddNoteAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_EditNoteContent()
    {
        await SetTestStepAsync("Step02: Editing note content");
        try
        {
            var originalText = PlaywrightTestData.UniqueText("PW notatka edycja krok 2");
            var editedText = PlaywrightTestData.UniqueText("PW notatka edycja zmieniona");

            await NotesEditScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesEditScenarios.AddNoteAsync(fixture.Page, originalText);
            await NotesEditScenarios.EditNoteAsync(fixture.Page, originalText, editedText);
            await NotesEditScenarios.AssertNoteVisibleAsync(fixture.Page, editedText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddEditAndDeleteNote()
    {
        await SetTestStepAsync("Step03: Full add, edit and delete note");
        try
        {
            var originalText = PlaywrightTestData.UniqueText("PW notatka przed edycja");
            var editedText = PlaywrightTestData.UniqueText("PW notatka po edycji");
            await NotesEditScenarios.RunFullEditFlowAsync(
                fixture.Page,
                originalText,
                editedText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

