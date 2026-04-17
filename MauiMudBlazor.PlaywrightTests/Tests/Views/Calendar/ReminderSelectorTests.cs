using MauiMudBlazor.PlaywrightTests.Fixtures;
using MauiMudBlazor.PlaywrightTests.Support;
using MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;
using MauiMudBlazor.Shared.Common;
using Microsoft.Playwright;
using Xunit;

namespace MauiMudBlazor.PlaywrightTests.Tests.Views.Calendar;

[Collection(nameof(PlaywrightTestCollection))]
public sealed class ReminderSelectorTests(PlaywrightAppFixture fixture) : PlaywrightTestBase(fixture)
{
    [Fact]
    [Trait("Feature", "Reminders")]
    [Trait("Scenario", "Step")]
    public async Task Step01_AddCalendarEventWithReminders()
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
    [Trait("Feature", "Reminders")]
    [Trait("Scenario", "Full")]
    public async Task Step02_Full_AddEventWithMultipleRemindersAndCapture()
    {
        var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "Test Przypomnienia");

        try
        {
            await SetTestStepAsync("Navigate to calendar");
            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            
            await UpdateTestStepAsync("Add event");
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);

            await UpdateTestStepAsync("Open edit dialog");
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);

            // Add multiple reminders using the ReminderAdd button
            // First reminder (0 days) exists by default, add 3 more (1, 3, 7 days)
            await UpdateTestStepAsync("Add 3 reminders");
            var addButton = fixture.Page.Locator($"button:has-text('{AppLabels.ReminderAdd}')").First;
            await MeasureAsync("Add three event reminders", async () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    await addButton.ClickAsync();
                    await PlaywrightTestSettings.UiSettleAsync(fixture.Page);
                }
            });

            // Set event date to future so preview shows properly
            await UpdateTestStepAsync("Set event date");
            await MeasureAsync("Set future event date when available", async () =>
            {
                var dateInputs = fixture.Page.Locator("input[type='date']");
                if (await dateInputs.CountAsync() > 0)
                {
                    var futureDateString = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");
                    await dateInputs.First.FillAsync(futureDateString);
                    await PlaywrightTestSettings.UiSettleAsync(fixture.Page);
                }
            });

            // Capture screenshot of the event dialog with multiple reminders
            await UpdateTestStepAsync("Capture screenshot");
            await CalendarTestHelper.CaptureNewEventDialogScreenshotAsync(fixture.Page, fixture.ScreenshotsDirectory);

            // Save the event
            await UpdateTestStepAsync("Save event");
            await CalendarTestHelper.SaveEventDialogAsync(fixture.Page);

            // Verify event is visible in calendar
            await UpdateTestStepAsync("Verify visibility");
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);

            // Cleanup - delete the event
            await UpdateTestStepAsync("Cleanup - delete event");
            await EntryScenarios.DeleteEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }

    [Fact]
    [Trait("Feature", "Reminders")]
    [Trait("Scenario", "Screenshot")]
    public async Task Step03_EditEventAndVerifyRemindersPreserved()
    {
        await SetTestStepAsync("Step03: Edit event and verify reminders");
        try
        {
            var action = PlaywrightTestData.WithUniqueEntry(AddEntryDialogActions.Calendar, "Test Edycja Przypomnień");

            await EntryScenarios.NavigateAsync(fixture.Page, action.Route);
            await EntryScenarios.AddEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryVisibleAsync(fixture.Page, action);

            // Open event edit dialog
            await UpdateTestStepAsync("Open edit dialog");
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);
            await PlaywrightTestSettings.StepDelayAsync(fixture.Page);

            // Add reminders
            await UpdateTestStepAsync("Add reminders");
            var addButton = fixture.Page.Locator($"button:has-text('{AppLabels.ReminderAdd}')").First;
            await MeasureAsync("Add two event reminders", async () =>
            {
                for (int i = 0; i < 2; i++)
                {
                    await addButton.ClickAsync();
                    await PlaywrightTestSettings.UiSettleAsync(fixture.Page);
                }
            });

            // Set event date to future so reminders can be verified
            await UpdateTestStepAsync("Set date");
            await MeasureAsync("Set future event date when available", async () =>
            {
                var dateInputs = fixture.Page.Locator("input[type='date']");
                if (await dateInputs.CountAsync() > 0)
                {
                    var futureDateString = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");
                    await dateInputs.First.FillAsync(futureDateString);
                    await PlaywrightTestSettings.UiSettleAsync(fixture.Page);
                }
            });

            // Capture screenshot with reminders added
            await UpdateTestStepAsync("Capture screenshot");
            await CalendarTestHelper.CaptureNewEventDialogScreenshotAsync(fixture.Page, fixture.ScreenshotsDirectory);

            // Save dialog
            await UpdateTestStepAsync("Save");
            await CalendarTestHelper.SaveEventDialogAsync(fixture.Page);
            await PlaywrightTestSettings.StepDelayAsync(fixture.Page);

            // Re-open the event to verify reminders were preserved
            await UpdateTestStepAsync("Reopen - verify");
            await CalendarTestHelper.OpenEventEditDialogAsync(fixture.Page, action.EntryText);
            await PlaywrightTestSettings.StepDelayAsync(fixture.Page);

            // Count reminders - look for MudNumericField inputs in reminder grid
            // Grid structure: display: grid; grid-template-columns: minmax(190px, 1.4fr) 110px 44px;
            var reminderGrid = fixture.Page.Locator("div[style*='grid-template-columns']");
            var reminderCount = 0;
            
            // Count numeric fields (each reminder row has one MudNumericField)
            var numericFields = fixture.Page.Locator("input[type='number']");
            await MeasureAsync("Verify reminders persisted after reopening", async () =>
            {
                reminderCount = await numericFields.CountAsync();
                Xunit.Assert.True(
                    reminderCount >= 3,
                    $"Expected at least 3 reminders (input[type='number'] fields), but found {reminderCount}");
            });

            // Capture screenshot showing preserved reminders after re-open
            await UpdateTestStepAsync("Capture screenshot - final");
            await CalendarTestHelper.CaptureNewEventDialogScreenshotAsync(fixture.Page, fixture.ScreenshotsDirectory);

            // Close and cleanup
            await UpdateTestStepAsync("Cleanup");
            await CalendarTestHelper.CancelEventDialogAsync(fixture.Page);
            await EntryScenarios.DeleteEntryAsync(fixture.Page, action);
            await EntryScenarios.AssertEntryRemovedAsync(fixture.Page, action);
        }
        finally
        {
            await ClearBannerAsync();
        }
    }
}
