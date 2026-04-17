using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Shared.Services;
using System.Globalization;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public static class CalendarEventHelper
{
    public static string GetDayName(DateTime date)
    {
        return date.ToString("dddd", AppLabels.Culture);
    }

    public static string FormatTime(TimeSpan time)
    {
        return $"{time.Hours:D2}:{time.Minutes:D2}";
    }

    public static string FormatDate(DateTime date)
    {
        return date.ToString("dd.MM.yyyy", AppLabels.Culture);
    }

    public static string GetEventBackgroundColor(CalendarEvent evt, ITagColorService tagColorService)
    {
        var firstTag = evt.CalendarEventTags.FirstOrDefault()?.Tag;
        if (string.IsNullOrEmpty(firstTag))
            return "var(--mud-palette-primary)";

        var hexColor = tagColorService.GetHexForTag(firstTag);
        return string.IsNullOrEmpty(hexColor) ? "var(--mud-palette-primary)" : hexColor;
    }

    public static string? GetEventIcon(CalendarEvent evt, ITagColorService tagColorService)
    {
        var firstTag = evt.CalendarEventTags.FirstOrDefault()?.Tag;
        return string.IsNullOrEmpty(firstTag) ? null : tagColorService.GetIcon(firstTag);
    }

    public static string GetEventTextColor(CalendarEvent evt, ITagColorService tagColorService)
    {
        var firstTag = evt.CalendarEventTags.FirstOrDefault()?.Tag;
        if (string.IsNullOrEmpty(firstTag))
            return "var(--mud-palette-primary-contrast-text)";

        var hexColor = tagColorService.GetHexForTag(firstTag);
        if (string.IsNullOrEmpty(hexColor))
            return "var(--mud-palette-primary-contrast-text)";

        var r = Convert.ToInt32(hexColor[1..3], 16);
        var g = Convert.ToInt32(hexColor[3..5], 16);
        var b = Convert.ToInt32(hexColor[5..7], 16);
        var luminance = (0.299 * r + 0.587 * g + 0.114 * b) / 255;
        return luminance > 0.5 ? "#000000" : "#FFFFFF";
    }

    public static int GetEventStartSlot(CalendarEvent evt, DateTime targetDate, int gridStartHour)
    {
        var (startSlot, _) = GetEventDisplaySlots(evt, targetDate, gridStartHour, 24);
        return startSlot;
    }

    public static int GetEventDurationSlots(CalendarEvent evt, DateTime? targetDate = null, int gridStartHour = 0, int gridEndHour = 24)
    {
        if (!targetDate.HasValue)
            return GetEventDurationSlotsWithoutGrid(evt);

        var (_, durationSlots) = GetEventDisplaySlots(evt, targetDate.Value, gridStartHour, gridEndHour);
        return durationSlots;
    }

    public static (int StartSlot, int DurationSlots) GetEventDisplaySlots(
        CalendarEvent evt,
        DateTime targetDate,
        int gridStartHour,
        int gridEndHour)
    {
        var localStart = evt.StartsAtUtc.ToLocalTime();
        var localEnd = evt.EndsAtUtc?.ToLocalTime() ?? localStart.AddHours(1);
        var targetDay = targetDate.Date;

        if (localStart.Date != targetDay)
            return (0, 1);

        var gridEnd = targetDay.AddHours(gridEndHour);
        var dayEnd = targetDay.AddDays(1);

        var displayEnd = localEnd;
        if (displayEnd > dayEnd)
            displayEnd = dayEnd;
        if (displayEnd > gridEnd)
            displayEnd = gridEnd;

        if (displayEnd <= localStart || localStart >= gridEnd)
            return (0, 1);

        var gridStartSlotIndex = gridStartHour * 2;
        var startSlotIndex = (int)localStart.TimeOfDay.TotalMinutes / 30;
        var startSlot = Math.Max(0, startSlotIndex - gridStartSlotIndex);

        var durationMinutes = (int)(displayEnd - localStart).TotalMinutes;
        var durationSlots = Math.Max(1, durationMinutes / 30);

        var totalGridSlots = (gridEndHour - gridStartHour) * 2;
        durationSlots = Math.Min(durationSlots, Math.Max(1, totalGridSlots - startSlot));

        return (startSlot, durationSlots);
    }

    private static int GetEventDurationSlotsWithoutGrid(CalendarEvent evt)
    {
        if (!evt.EndsAtUtc.HasValue)
            return 2;

        var localStartTime = evt.StartsAtUtc.ToLocalTime();
        var localEndTime = evt.EndsAtUtc.Value.ToLocalTime();
        var duration = localEndTime - localStartTime;
        var totalMinutes = (int)duration.TotalMinutes;
        return Math.Max(1, totalMinutes / 30);
    }
}
