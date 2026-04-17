using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Notes;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class NotesEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddNote()
    {
        await SetTestStepAsync("Step01: Adding note");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Notes, "PW notatka");

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, action);
            await NotesScenarios.AssertNoteVisibleAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_DeleteNote()
    {
        await SetTestStepAsync("Step02: Deleting note");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Notes, "PW notatka delete krok 2");

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, action);
            await NotesScenarios.DeleteNoteAsync(fixture.Page, action.EntryText);
            await NotesScenarios.AssertNoteRemovedAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddAndDeleteNote()
    {
        await SetTestStepAsync("Step03: Full add and delete note");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Notes, "PW notatka pelny test");
            await NotesScenarios.RunAddAndDeleteAsync(
                fixture.Page,
                fixture.ScreenshotsDirectory,
                action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

