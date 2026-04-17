using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Summary;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class SummaryPeriodTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_NavigateToSummary()
    {
        await SetTestStepAsync("Step01: Navigating to Summary");
        try
        {
            await SummaryTestHelper.NavigateToSummaryAsync(fixture.Page);
            await fixture.Page.GetByText(AppLabels.SummaryTitle, new PageGetByTextOptions { Exact = false })
                .First
                .WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_SelectMonthPeriod()
    {
        await SetTestStepAsync("Step02: Selecting month period");
        try
        {
            await SummaryTestHelper.NavigateToSummaryAsync(fixture.Page);
            await SummaryTestHelper.SelectPeriodTypeAsync(fixture.Page, AppLabels.SummaryMonth);
            await SummaryTestHelper.AssertMonthPeriodUiAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_SwitchSummaryPeriods()
    {
        await SetTestStepAsync("Step03: Full switch summary periods");
        try
        {
            await SummaryTestHelper.NavigateToSummaryAsync(fixture.Page);
            await SummaryTestHelper.SelectPeriodTypeAsync(fixture.Page, AppLabels.SummaryMonth);
            await SummaryTestHelper.AssertMonthPeriodUiAsync(fixture.Page);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

            await SummaryTestHelper.SelectPeriodTypeAsync(fixture.Page, AppLabels.SummaryWeek);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);

            await SummaryTestHelper.SelectPeriodTypeAsync(fixture.Page, AppLabels.SummaryCustom);
            await fixture.Page.GetByLabel(AppLabels.SummaryFromDate, new PageGetByLabelOptions { Exact = true })
                .WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

