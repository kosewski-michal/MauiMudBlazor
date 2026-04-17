using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Navigation;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class DashboardNavigationTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_NavigateToDailyPlanFromDashboard()
    {
        await SetTestStepAsync("Step01: Navigating to Daily Plan from Dashboard");
        try
        {
            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);
            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.DashboardLinkDailyPlan);
            await DashboardTestHelper.AssertDailyPlanPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_NavigateToTodoFromDashboard()
    {
        await SetTestStepAsync("Step02: Navigating to Todo from Dashboard");
        try
        {
            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);
            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.Todo);
            await DashboardTestHelper.AssertTodoPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step03_NavigateToMicroHabitsFromDashboard()
    {
        await SetTestStepAsync("Step03: Navigating to MicroHabits from Dashboard");
        try
        {
            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);
            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.MicroHabitTitle);
            await DashboardTestHelper.AssertMicroHabitPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step04_Full_DashboardQuickLinks()
    {
        await SetTestStepAsync("Step04: Full dashboard quick links");
        try
        {
            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);

            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.DashboardLinkDailyPlan);
            await DashboardTestHelper.AssertDailyPlanPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);
            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.Todo);
            await DashboardTestHelper.AssertTodoPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

            await DashboardTestHelper.NavigateToDashboardAsync(fixture.Page);
            await DashboardTestHelper.ClickDashboardLinkAsync(fixture.Page, AppLabels.MicroHabitTitle);
            await DashboardTestHelper.AssertMicroHabitPageAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

