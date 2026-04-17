using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Dashboard;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class QuickSearchTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_OpenPaletteAndFindNote()
    {
        await SetTestStepAsync("Step01: Opening palette and finding note");
        try
        {
            var phrase = $"PW paleta {DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";

            await NotesScenarios.NavigateAsync(fixture.Page);
            await NotesScenarios.AddNoteAsync(fixture.Page, AddEntryDialogActions.Notes with { EntryText = phrase });

            await QuickSearchTestHelper.OpenPaletteAsync(fixture.Page);
            await QuickSearchTestHelper.SearchAsync(fixture.Page, phrase);
            await QuickSearchTestHelper.AssertNotesGroupContainsAsync(fixture.Page, phrase);

            await QuickSearchTestHelper.OpenFirstMatchingNoteResultAsync(fixture.Page, phrase);
            await QuickSearchTestHelper.AssertNoteEditDialogAsync(fixture.Page);

            await fixture.Page.Keyboard.PressAsync("Escape");
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

