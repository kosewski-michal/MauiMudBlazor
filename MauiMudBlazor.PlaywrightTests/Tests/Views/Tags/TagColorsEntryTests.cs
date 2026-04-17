using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Features.Tags;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Tags;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class TagColorsEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_NavigateToTagColorsPage()
    {
        await SetTestStepAsync("Step01: Navigating to tag colors page");
        try
        {
            await TagColorsScenarios.NavigateAsync(fixture.Page);
            await fixture.Page.GetByText(AppLabels.TagColorsTitle, new PageGetByTextOptions { Exact = false })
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
    public async Task Step02_OpenAddTagDialog()
    {
        await SetTestStepAsync("Step02: Opening add tag dialog");
        try
        {
            await TagColorsScenarios.NavigateAsync(fixture.Page);
            await TagColorsScenarios.OpenAddTagDialogAsync(fixture.Page);
            await TagColorsScenarios.AssertAddTagDialogReadyAsync(fixture.Page);
            await TagColorsScenarios.CancelAddTagDialogAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step03_FillTagNameAndClickAdd()
    {
        await SetTestStepAsync("Step03: Filling tag name and clicking Add");
        try
        {
            var tagName = TagColorsTestHelper.CreateUniqueTagName();

            await TagColorsScenarios.NavigateAsync(fixture.Page);
            await TagColorsScenarios.OpenAddTagDialogAsync(fixture.Page);
            await TagColorsScenarios.FillTagNameAsync(fixture.Page, tagName);
            await TagColorsScenarios.ClickDodajAsync(fixture.Page);
            await TagColorsScenarios.AssertTagListedAsync(fixture.Page, tagName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step04_Full_AddTagAndCaptureScreenshot()
    {
        await SetTestStepAsync("Step04: Full add tag and capture screenshot");
        try
        {
            var action = AddEntryDialogActions.TagColors;
            var tagName = TagColorsTestHelper.CreateUniqueTagName("pw-tag-test");

            await TagColorsScenarios.RunFullAddTagFlowAsync(
                fixture.Page,
                fixture.ScreenshotsDirectory,
                tagName,
                action.ScreenshotFileName);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

