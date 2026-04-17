using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Dashboard;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Settings;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class SettingsBasicTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step01_ToggleSoundSwitch()
    {
        await SetTestStepAsync("Step01: Toggling sound switch");
        try
        {
            await SettingsTestHelper.NavigateAsync(fixture.Page);
            await SettingsTestHelper.ToggleSoundSwitchAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Step")]
    public async Task Step02_SaveLocation()
    {
        await SetTestStepAsync("Step02: Saving location");
        try
        {
            await SettingsTestHelper.NavigateAsync(fixture.Page);
            await SettingsTestHelper.SaveLocationAsync(fixture.Page, "Playwright Test City");
            await SettingsTestHelper.AssertLocationSavedMessageAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Scenario", "Full")]
    public async Task Step03_Full_ToggleSoundAndSaveLocation()
    {
        await SetTestStepAsync("Step03: Full toggle sound and save location");
        try
        {
            await SettingsTestHelper.NavigateAsync(fixture.Page);
            await SettingsTestHelper.ToggleSoundSwitchAsync(fixture.Page);
            await SettingsTestHelper.SaveLocationAsync(fixture.Page, PlaywrightTestData.UniqueText("PW miasto"));
            await SettingsTestHelper.AssertLocationSavedMessageAsync(fixture.Page);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

