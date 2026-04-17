using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Calendar;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class CalendarFilterTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_ToggleEventsFilter()
    {
        await SetTestStepAsync("Step01: Toggling events filter");
        try
        {
            await EntryScenarios.NavigateAsync(fixture.Page, "/calendar");
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarEvents, active: true);
            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarEvents);
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarEvents, active: false);
            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarEvents);
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarEvents, active: true);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_ToggleNotesAndTodosFilters()
    {
        await SetTestStepAsync("Step02: Toggling notes and todos filters");
        try
        {
            await EntryScenarios.NavigateAsync(fixture.Page, "/calendar");
            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarNotes);
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarNotes, active: false);
            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarTodos);
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarTodos, active: false);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_HideEventsAfterAddingOne()
    {
        await SetTestStepAsync("Step03: Hide events after adding one");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW filtr wydarzen");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);

            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarEvents);
            await CalendarTestHelper.AssertFilterChipActiveAsync(fixture.Page, AppLabels.CalendarEvents, active: false);

            var card = fixture.Page.Locator(".item-card")
                .Filter(new LocatorFilterOptions { HasText = action.EntryText });

            if (await card.CountAsync() > 0)
                await card.First.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden, Timeout = 10_000 });

            await CalendarTestHelper.ToggleFilterChipAsync(fixture.Page, AppLabels.CalendarEvents);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

