using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using System.Globalization;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

/// <summary>
/// Provides formatted titles for calendar views.
/// </summary>
public sealed class CalendarTitleService : ICalendarTitleService
{

    public string GetMonthTitle(DateTime monthAnchor)
    {
        var monthName = AppLabels.Culture.TextInfo.ToTitleCase(
            AppLabels.Culture.DateTimeFormat.GetMonthName(monthAnchor.Month));
        return $"{monthName} {monthAnchor.Year}";
    }

    public string GetWeekTitle(DateTime weekAnchor)
    {
        var weekStart = weekAnchor;
        var weekEnd = weekAnchor.AddDays(6);

        return weekStart.Month == weekEnd.Month
            ? $"{weekStart:dd} - {weekEnd:dd MMMM yyyy}"
            : $"{weekStart:dd MMMM} - {weekEnd:dd MMMM yyyy}";
    }

    public DateTime GetInitialMonthAnchor()
    {
        return new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1, 0, 0, 0, DateTimeKind.Local);
    }

    public DateTime GetInitialWeekAnchor()
    {
        var diff = (7 + (DateTime.Today.DayOfWeek - AppLabels.Culture.DateTimeFormat.FirstDayOfWeek)) % 7;
        return DateTime.Today.AddDays(-1 * diff).Date;
    }
}
