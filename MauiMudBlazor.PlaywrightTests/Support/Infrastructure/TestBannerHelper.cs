using Microsoft.Playwright;

namespace MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

internal static class TestBannerHelper
{
    private const float DefaultTimeoutMs = 5_000;

    public static async Task SetTestStepAsync(IPage page, string testName, string stepDescription)
    {
        await page.EvaluateAsync<bool>(
            """
            ({ testName, stepDescription }) => {
                localStorage.setItem('__test_name', testName);
                localStorage.setItem('__test_step', stepDescription);
                localStorage.setItem('__test_active', '1');
                window.dispatchEvent(new CustomEvent('testStepChanged', {
                    detail: { testName, stepDescription, isActive: true }
                }));
                return true;
            }
            """,
            new { testName, stepDescription });

        await page.Locator(".test-banner").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs,
        });

        await page.Locator(".test-banner-name")
            .Filter(new LocatorFilterOptions { HasText = testName })
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task UpdateTestStepAsync(IPage page, string stepDescription)
    {
        var updated = await page.EvaluateAsync<bool>(
            """
            (stepDescription) => {
                const testName = localStorage.getItem('__test_name');
                if (!testName || localStorage.getItem('__test_active') !== '1')
                    return false;

                localStorage.setItem('__test_step', stepDescription);
                window.dispatchEvent(new CustomEvent('testStepChanged', {
                    detail: { testName, stepDescription, isActive: true }
                }));
                return true;
            }
            """,
            stepDescription);

        if (!updated)
            throw new InvalidOperationException("Cannot update the test banner before a test step is active.");

        await page.Locator(".test-banner-step")
            .Filter(new LocatorFilterOptions { HasText = stepDescription })
            .WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs,
            });
    }

    public static async Task ClearTestBannerAsync(IPage page)
    {
        if (page.IsClosed)
            return;

        await page.EvaluateAsync(
            """
            () => {
                localStorage.removeItem('__test_name');
                localStorage.removeItem('__test_step');
                localStorage.removeItem('__test_active');
                window.dispatchEvent(new Event('testStepCleared'));
            }
            """);

        await page.Locator(".test-banner").WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = DefaultTimeoutMs,
        });
    }
}
