using Microsoft.Playwright;
using MauiMudBlazor.PlaywrightTests.Support.Features.Shared;
using MauiMudBlazor.PlaywrightTests.Support.Infrastructure;

namespace MauiMudBlazor.PlaywrightTests.Support.Features.Calendar;

internal static class CalendarViewScenarios
{
    public static Task NavigateAsync(IPage page) =>
        EntryScenarios.NavigateAsync(page, "/calendar");

    public static Task AddCalendarEventAsync(IPage page, AddEntryDialogAction action) =>
        EntryScenarios.AddEntryAsync(page, action);

    public static Task AssertEventInMonthViewAsync(IPage page, AddEntryDialogAction action) =>
        EntryScenarios.AssertEntryVisibleAsync(page, action);

    public static Task SwitchToWeekViewAsync(IPage page) =>
        CalendarTestHelper.SwitchToWeekViewAsync(page);

    public static Task SwitchToMonthViewAsync(IPage page) =>
        CalendarTestHelper.SwitchToMonthViewAsync(page);

    public static Task SwitchToMonthVerticalViewAsync(IPage page) =>
        CalendarTestHelper.SwitchToMonthVerticalViewAsync(page);

    public static Task AssertEventInWeekViewAsync(IPage page, string entryText) =>
        CalendarTestHelper.AssertEventInWeekViewAsync(page, entryText);

    public static Task DeleteCalendarEventAsync(IPage page, AddEntryDialogAction action) =>
        EntryScenarios.DeleteEntryAsync(page, action);

    public static Task AssertEventRemovedAsync(IPage page, AddEntryDialogAction action) =>
        EntryScenarios.AssertEntryRemovedAsync(page, action);

    public static Task AssertEventInMonthVerticalViewAsync(IPage page, string entryText) =>
        CalendarTestHelper.AssertEventInMonthVerticalViewAsync(page, entryText);

    public static Task AssertEventDotInMonthViewAsync(IPage page, string entryText) =>
        CalendarTestHelper.AssertEventDotInMonthViewAsync(page, entryText);

    public static async Task RunAddSwitchViewsAndDeleteAsync(IPage page, AddEntryDialogAction action)
    {
        await UpdateSubTestAsync(page, "1/10: Otwieranie kalendarza");
        await NavigateAsync(page);

        await UpdateSubTestAsync(page, "2/10: Dodawanie wydarzenia");
        await AddCalendarEventAsync(page, action);

        await UpdateSubTestAsync(page, "3/10: Weryfikacja wydarzenia w widoku miesiąca");
        await AssertEventDotInMonthViewAsync(page, action.EntryText);

        await UpdateSubTestAsync(page, "4/10: Przełączanie na widok tygodnia");
        await SwitchToWeekViewAsync(page);

        await UpdateSubTestAsync(page, "5/10: Weryfikacja wydarzenia w widoku tygodnia");
        await AssertEventInWeekViewAsync(page, action.EntryText);

        await UpdateSubTestAsync(page, "6/10: Przełączanie na pionowy widok miesiąca");
        await SwitchToMonthVerticalViewAsync(page);

        await UpdateSubTestAsync(page, "7/10: Weryfikacja wydarzenia w pionowym widoku miesiąca");
        await AssertEventInMonthVerticalViewAsync(page, action.EntryText);

        await UpdateSubTestAsync(page, "8/10: Powrót do widoku miesiąca");
        await SwitchToMonthViewAsync(page);

        await UpdateSubTestAsync(page, "9/10: Usuwanie wydarzenia");
        await DeleteCalendarEventAsync(page, action);

        await UpdateSubTestAsync(page, "10/10: Weryfikacja usunięcia wydarzenia");
        await AssertEventRemovedAsync(page, action);
    }

    private static Task UpdateSubTestAsync(IPage page, string subTestName) =>
        TestBannerHelper.UpdateTestStepAsync(page, subTestName);
}
