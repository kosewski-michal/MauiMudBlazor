using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Map;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class MapEntryTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    public async Task MapPage_LoadsWithoutBlazorError()
    {
        await SetTestStepAsync("MapPage: Loads without Blazor error");
        try
        {
            var route = MainPageRoutes.All.Single(r => r.Route == "/map");
            await NavigationHelper.NavigateViaMenuAsync(fixture.Page, route);
            await NavigationHelper.AssertNoBlazorErrorAsync(fixture.Page);
            await fixture.Page.Locator("text=Mapa").First.WaitForAsync();
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}

