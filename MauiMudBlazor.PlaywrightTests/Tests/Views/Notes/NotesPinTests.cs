using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Notes;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class NotesPinTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_PinNote()
    {
        await SetTestStepAsync("Step01: Pinning note");
        try
        {
            var action = AddEntryDialogActions.Notes with
            {
                EntryText = PlaywrightTestData.UniqueText("PW notatka pin"),
            };

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, action);
            await NotesTestHelper.PinNoteAsync(fixture.Page, action.EntryText);
            await NotesTestHelper.AssertNotePinnedAsync(fixture.Page, action.EntryText, pinned: true);
            await NotesScenarios.DeleteNoteAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_UnpinNote()
    {
        await SetTestStepAsync("Step02: Unpinning note");
        try
        {
            var action = AddEntryDialogActions.Notes with
            {
                EntryText = PlaywrightTestData.UniqueText("PW notatka unpin"),
            };

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, action);
            await NotesTestHelper.PinNoteAsync(fixture.Page, action.EntryText);
            await NotesTestHelper.AssertNotePinnedAsync(fixture.Page, action.EntryText, pinned: true);
            await NotesTestHelper.PinNoteAsync(fixture.Page, action.EntryText);
            await NotesTestHelper.AssertNotePinnedAsync(fixture.Page, action.EntryText, pinned: false);
            await NotesScenarios.DeleteNoteAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddPinAndDelete()
    {
        await SetTestStepAsync("Step03: Full add, pin and delete");
        try
        {
            var action = AddEntryDialogActions.Notes with
            {
                EntryText = PlaywrightTestData.UniqueText("PW notatka pin full"),
            };

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, action);
            await NotesTestHelper.PinNoteAsync(fixture.Page, action.EntryText);
            await NotesTestHelper.AssertNotePinnedAsync(fixture.Page, action.EntryText, pinned: true);
            await NotesScenarios.DeleteNoteAsync(fixture.Page, action.EntryText);
            await NotesScenarios.AssertNoteRemovedAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

