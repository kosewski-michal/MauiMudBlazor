using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Calendar;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class CalendarViewTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddEventInMonthView()
    {
        await SetTestStepAsync("Step01: Adding event in month view");
        try
        {
            var action = AddEntryDialogActions.Calendar;

            await CalendarViewScenarios.NavigateAsync(fixture.Page);
            await CalendarViewScenarios.AddCalendarEventAsync(fixture.Page, action);
            await CalendarViewScenarios.AssertEventDotInMonthViewAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_EventVisibleInWeekView()
    {
        await SetTestStepAsync("Step02: Event visible in week view");
        try
        {
            var action = AddEntryDialogActions.Calendar with { EntryText = "PW wydarzenie widok tygodnia" };

            await CalendarViewScenarios.NavigateAsync(fixture.Page);
            await CalendarViewScenarios.AddCalendarEventAsync(fixture.Page, action);
            await CalendarViewScenarios.SwitchToWeekViewAsync(fixture.Page);
            await CalendarViewScenarios.AssertEventInWeekViewAsync(fixture.Page, action.EntryText);
            await CalendarViewScenarios.SwitchToMonthViewAsync(fixture.Page);
            await CalendarViewScenarios.DeleteCalendarEventAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddSwitchViewsAndDelete()
    {
        await SetTestStepAsync("Step03: Full add, switch views and delete");
        try
        {
            await CalendarViewScenarios.RunAddSwitchViewsAndDeleteAsync(
                fixture.Page,
                AddEntryDialogActions.Calendar with { EntryText = "PW wydarzenie widoki kalendarza" });
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

