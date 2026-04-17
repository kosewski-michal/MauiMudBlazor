using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Notes;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class NotesDeletedFlowTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddNote()
    {
        await SetTestStepAsync("Step01: Adding note");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka kosz testowa");
            await NotesDeletedScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesDeletedScenarios.AddNoteAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_SoftDeleteMovesNoteToTrash()
    {
        await SetTestStepAsync("Step02: Soft delete moves note to trash");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka kosz krok 2");

            await NotesDeletedScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesDeletedScenarios.AddNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.SoftDeleteNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.OpenDeletedNotesAndAssertNoteAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step03_RestoreNoteFromTrash()
    {
        await SetTestStepAsync("Step03: Restoring note from trash");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka kosz krok 3");

            await NotesDeletedScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesDeletedScenarios.AddNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.SoftDeleteNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.OpenDeletedNotesAndAssertNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.RestoreNoteFromTrashAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.AssertNoteOnNotesPageAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step04_PermanentlyDeleteFromTrash()
    {
        await SetTestStepAsync("Step04: Permanently deleting from trash");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka kosz krok 4");

            await NotesDeletedScenarios.NavigateToNotesAsync(fixture.Page);
            await NotesDeletedScenarios.AddNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.SoftDeleteNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.OpenDeletedNotesAndAssertNoteAsync(fixture.Page, noteText);
            await NotesDeletedScenarios.PermanentlyDeleteFromTrashAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step05_Full_DeleteRestoreAndPermanentlyDelete()
    {
        await SetTestStepAsync("Step05: Full delete, restore and permanently delete");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka kosz testowa");
            await NotesDeletedScenarios.RunFullDeleteRestoreAndPermanentDeleteAsync(
                fixture.Page,
                noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

