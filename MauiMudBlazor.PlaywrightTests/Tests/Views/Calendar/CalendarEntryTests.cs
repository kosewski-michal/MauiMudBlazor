using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Calendar;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class CalendarEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddCalendarEvent()
    {
        await SetTestStepAsync("Step01: Adding calendar event");
        try
        {
            var action = AddEntryDialogActions.Calendar;

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_DeleteCalendarEvent()
    {
        await SetTestStepAsync("Step02: Deleting calendar event");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW wydarzenie kalendarz");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddVerifyAndDeleteEntry()
    {
        await SetTestStepAsync("Step03: Full add, verify and delete entry");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "PW wydarzenie kalendarz");

            await EntryScenarios.RunAddVerifyDeleteAsync(
                fixture.Page,
                fixture.ScreenshotsDirectory,
                action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step04_CaptureNewEventDialogScreenshot()
    {
        await SetTestStepAsync("Step04: Capturing new event dialog screenshot");
        try
        {
            await EntryScenarios.NavigateAsync(fixture.Page, AddEntryDialogActions.Calendar.Route);
            await CalendarTestHelper.OpenAddEventDialogAsync(fixture.Page);
            await CalendarTestHelper.CaptureNewEventDialogScreenshotAsync(fixture.Page, fixture.ScreenshotsDirectory);
            await CalendarTestHelper.CancelEventDialogAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

