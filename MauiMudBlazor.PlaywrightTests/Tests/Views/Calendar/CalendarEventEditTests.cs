using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Calendar;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class CalendarEventEditTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_OpenEventEditDialog()
    {
        await SetTestStepAsync("Step01: Opening event edit dialog");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW edycja wydarzenia");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);
            await CalendarTestHelper.CancelEventDialogAsync(fixture.Page);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_SaveEditedEventTitle()
    {
        await SetTestStepAsync("Step02: Saving edited event title");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW edycja krok 2");
            var editedTitle = PlaywrightTestData.UniqueText("PW wydarzenie po edycji");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);
            await CalendarTestHelper.SetEventTitleAsync(fixture.Page, editedTitle);
            await CalendarTestHelper.SaveEventDialogAsync(fixture.Page);

            var editedAction = action with { EntryText = editedTitle };
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, editedAction);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, editedAction);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, editedAction);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddEditAndDeleteEvent()
    {
        await SetTestStepAsync("Step03: Full add, edit and delete event");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW edycja full");
            var editedTitle = PlaywrightTestData.UniqueText("PW wydarzenie full edycja");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);
            await CalendarTestHelper.SetEventTitleAsync(fixture.Page, editedTitle);
            await CalendarTestHelper.SaveEventDialogAsync(fixture.Page);

            var editedAction = action with { EntryText = editedTitle };
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, editedAction);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, editedAction);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, editedAction);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

