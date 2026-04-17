using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Dashboard.Helpers;

public static class CalendarEventOccurrenceHelper
{
    private static readonly TimeSpan AllDayCutoff = TimeSpan.FromHours(20);

    public static bool HasOccurredToday(CalendarEvent ev, DateTime localNow)
    {
        if (ev.IsAllDay)
            return localNow.TimeOfDay >= AllDayCutoff;

        var endUtc = ev.EndsAtUtc ?? ev.StartsAtUtc.AddHours(1);
        return endUtc <= DateTime.UtcNow;
    }
}
