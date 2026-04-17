using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.DailyPlan;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.DailyPlan;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class DailyPlanEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_OpenAddDialogViaTimeSlot()
    {
        await SetTestStepAsync("Step01: Opening add dialog via time slot");
        try
        {
            await DailyPlanScenarios.NavigateAsync(fixture.Page);
            await DailyPlanScenarios.OpenAddDialogViaTimeSlotAsync(fixture.Page, DailyPlanScenarios.DefaultTimeSlot);
            await DailyPlanScenarios.AssertDialogStartTimeAsync(fixture.Page, DailyPlanScenarios.DefaultTimeSlot);
        }
        finally
        {
            if (!fixture.Page.IsClosed)
                await DailyPlanTestHelper.CloseOpenEventDialogAsync(fixture.Page);

            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_AddEventToDailyPlanGrid()
    {
        await SetTestStepAsync("Step02: Adding event to daily plan grid");
        try
        {
            var action = AddEntryDialogActions.DailyPlan with { EntryText = "PW wydarzenie plan krok 2" };

            await DailyPlanScenarios.NavigateAsync(fixture.Page);
            await DailyPlanScenarios.OpenAddDialogViaTimeSlotAsync(fixture.Page, DailyPlanScenarios.DefaultTimeSlot);
            await DailyPlanScenarios.FillAndSaveEntryAsync(fixture.Page, action);
            await DailyPlanScenarios.AssertEventBlockInGridAsync(
                fixture.Page,
                action.EntryText,
                DailyPlanScenarios.DefaultTimeSlot);
            await DailyPlanScenarios.DeleteEventBlockAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddViaTimeSlotVerifyAndDelete()
    {
        await SetTestStepAsync("Step03: Full add via time slot, verify and delete");
        try
        {
            await DailyPlanScenarios.RunAddViaTimeSlotVerifyAndDeleteAsync(
                fixture.Page,
                fixture.ScreenshotsDirectory,
                AddEntryDialogActions.DailyPlan,
                DailyPlanScenarios.DefaultTimeSlot);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

