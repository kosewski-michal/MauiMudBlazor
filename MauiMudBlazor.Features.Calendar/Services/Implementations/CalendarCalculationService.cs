using System.Globalization;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public static class CalendarCalculationService
{
    public static string[] GetWeekdayAbbreviations()
    {
        var culture = AppLabels.Culture;
        var firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;
        var labels = new string[7];
        for (var i = 0; i < 7; i++)
        {
            var dow = (DayOfWeek)(((int)firstDayOfWeek + i) % 7);
            labels[i] = culture.DateTimeFormat.GetAbbreviatedDayName(dow);
        }

        return labels;
    }

    public static IEnumerable<DateTime> GetCalendarCells(DateTime monthAnchor)
    {
        var culture = AppLabels.Culture;
        var firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;
        var firstOfMonth = new DateTime(monthAnchor.Year, monthAnchor.Month, 1, 0, 0, 0, DateTimeKind.Local);
        var offset = ((int)firstOfMonth.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        var gridStart = firstOfMonth.AddDays(-offset);

        for (var i = 0; i < 42; i++)
            yield return gridStart.AddDays(i);
    }

    public static IEnumerable<DateTime> GetWeekDays(DateTime weekAnchor)
    {
        for (var i = 0; i < 7; i++)
            yield return weekAnchor.AddDays(i);
    }

    public static IEnumerable<DateTime> GetMonthDays(DateTime monthAnchor)
    {
        var culture = AppLabels.Culture;
        var firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;
        var firstOfMonth = new DateTime(monthAnchor.Year, monthAnchor.Month, 1, 0, 0, 0, DateTimeKind.Local);
        var offset = ((int)firstOfMonth.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        var gridStart = firstOfMonth.AddDays(-offset);

        for (var i = 0; i < 42; i++)
            yield return gridStart.AddDays(i);
    }
}
