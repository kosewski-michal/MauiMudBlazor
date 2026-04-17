using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Notes;
using MauiMudBlazor.PlaywrightTests.Support.Features.Tags;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Notes;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class NoteWithTagTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddNoteWithCustomTag()
    {
        await SetTestStepAsync("Step01: Adding note with custom tag");
        try
        {
            var noteText = PlaywrightTestData.UniqueText("PW notatka tag krok 1");
            var tagName = NoteWithTagScenarios.CreateUniqueTagName();

            await NoteWithTagScenarios.NavigateToNotesAsync(fixture.Page);
            await NoteWithTagScenarios.AddNoteWithTagAsync(fixture.Page, noteText, tagName);
            await NoteWithTagScenarios.AssertNoteHasTagAsync(fixture.Page, noteText, tagName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_FilterNotesByCatalogTag()
    {
        await SetTestStepAsync("Step02: Filtering notes by catalog tag");
        try
        {
            var tagName = NoteWithTagScenarios.CreateUniqueTagName();
            var noteText = PlaywrightTestData.UniqueText("PW notatka katalog");

            await NoteWithTagScenarios.EnsureCatalogTagAsync(fixture.Page, tagName);
            await NoteWithTagScenarios.NavigateToNotesAsync(fixture.Page);
            await NoteWithTagScenarios.AddNoteWithCatalogTagAsync(fixture.Page, noteText, tagName);
            await NoteWithTagScenarios.FilterNotesByCatalogTagAsync(fixture.Page, tagName);
            await NoteWithTagScenarios.AssertNoteVisibleAsync(fixture.Page, noteText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddNoteWithTagFilterAndDelete()
    {
        await SetTestStepAsync("Step03: Full add note with tag, filter and delete");
        try
        {
            var tagName = NoteWithTagScenarios.CreateUniqueTagName();
            var noteText = PlaywrightTestData.UniqueText("PW notatka z tagiem");

            await NoteWithTagScenarios.RunFullNoteWithTagFlowAsync(fixture.Page, noteText, tagName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

