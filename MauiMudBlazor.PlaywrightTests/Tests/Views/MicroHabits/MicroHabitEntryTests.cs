using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.MicroHabits;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.MicroHabits;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class MicroHabitEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddMicroHabit()
    {
        await SetTestStepAsync("Step01: Adding micro habit");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.MicroHabit, "PW mikronawyk");

            await MicroHabitScenarios.NavigateAsync(fixture.Page);
            await MicroHabitScenarios.AddHabitAsync(fixture.Page, action);
            await MicroHabitScenarios.AssertHabitPendingAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_MarkMicroHabitDone()
    {
        await SetTestStepAsync("Step02: Marking micro habit done");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.MicroHabit, "PW mikronawyk done");

            await MicroHabitScenarios.NavigateAsync(fixture.Page);
            await MicroHabitScenarios.AddHabitAsync(fixture.Page, action);
            await MicroHabitScenarios.MarkHabitDoneAsync(fixture.Page, action.EntryText);
            await MicroHabitScenarios.AssertHabitCompletedAsync(fixture.Page, action.EntryText);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_AddMarkDoneAndDelete()
    {
        await SetTestStepAsync("Step03: Full add, mark done and delete");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.MicroHabit, "PW mikronawyk testowy");

            await MicroHabitScenarios.RunAddMarkDoneAndDeleteAsync(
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

