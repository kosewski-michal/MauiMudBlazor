using System.Globalization;
using MauiMudBlazor.Features.Dashboard.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Dashboard.Services;

public static class DashboardWeatherWindowHelper
{
    public const int DefaultStartHour = 7;
    public const int DefaultEndHour = 17;
    public const int ForecastSpanHours = 24;

    /// <summary>Fixed 24-hour window from 7:00 for future days; sliding 24-hour window for today after 7:00 (may extend into the next calendar day).</summary>
    public static DashboardWeatherWindow GetWindow(DateTime sectionDate, DateTime? referenceNow = null)
    {
        var now = referenceNow ?? DateTime.Now;
        var day = sectionDate.Date;
        var isToday = day == now.Date;

        if (!isToday)
            return CreateFixedWindow(day);

        var hour = now.Hour;
        if (hour <= DefaultStartHour)
            return CreateFixedWindow(day, currentHourMarker: hour >= DefaultStartHour && hour <= DefaultEndHour ? now : null);

        var rangeStart = day.AddHours(hour);
        var rangeEnd = rangeStart.AddHours(ForecastSpanHours - 1);

        return new DashboardWeatherWindow
        {
            RangeStart = rangeStart,
            RangeEnd = rangeEnd,
            IsSliding = true,
            SpansNextDay = rangeEnd.Date > day,
            RangeLabel = FormatRangeLabel(rangeStart, rangeEnd),
            CurrentHourMarker = TruncateToHour(now)
        };
    }

    private static DashboardWeatherWindow CreateFixedWindow(DateTime day, DateTime? currentHourMarker = null)
    {
        var rangeStart = day.AddHours(DefaultStartHour);
        var rangeEnd = rangeStart.AddHours(ForecastSpanHours - 1);
        return new DashboardWeatherWindow
        {
            RangeStart = rangeStart,
            RangeEnd = rangeEnd,
            IsSliding = false,
            SpansNextDay = rangeEnd.Date > day,
            RangeLabel = FormatRangeLabel(rangeStart, rangeEnd),
            CurrentHourMarker = currentHourMarker is { } marker ? TruncateToHour(marker) : null
        };
    }

    public static string FormatRangeLabel(DateTime rangeStart, DateTime rangeEnd)
    {
        if (rangeStart.Date == rangeEnd.Date)
            return $"{FormatHour(rangeStart)} – {FormatHour(rangeEnd)}";

        return $"{FormatHour(rangeStart)} – {FormatHour(rangeEnd)} (+1)";
    }

    private static DateTime TruncateToHour(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, 0, 0, value.Kind);

    private static string FormatHour(DateTime time) => time.ToString("HH:mm", AppLabels.Culture);
}
