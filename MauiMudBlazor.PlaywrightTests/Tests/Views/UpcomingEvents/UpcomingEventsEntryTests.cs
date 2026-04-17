using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.UpcomingEvents;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class UpcomingEventsEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddUpcomingEvent()
    {
        await SetTestStepAsync("Step01: Adding upcoming event");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.UpcomingEvents, "PW wydarzenie nadchodzace");

            await UpcomingEventsScenarios.NavigateAsync(fixture.Page);
            await UpcomingEventsScenarios.AddEntryAsync(fixture.Page, action);
            await UpcomingEventsScenarios.AssertEntryVisibleAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_DeleteUpcomingEvent()
    {
        await SetTestStepAsync("Step02: Deleting upcoming event");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.UpcomingEvents, "PW wydarzenie delete krok 2");

            await UpcomingEventsScenarios.NavigateAsync(fixture.Page);
            await UpcomingEventsScenarios.AddEntryAsync(fixture.Page, action);
            await UpcomingEventsScenarios.DeleteEntryAsync(fixture.Page, action);
            await UpcomingEventsScenarios.AssertEntryRemovedAsync(fixture.Page, action);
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
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.UpcomingEvents, "PW wydarzenie pelny test");
            await UpcomingEventsScenarios.RunAddVerifyDeleteAsync(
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

