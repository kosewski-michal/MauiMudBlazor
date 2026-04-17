using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class ThreeDayTimeGrid
{
    [Parameter] public DateTime CenterDate { get; set; }
    [Parameter] public CalendarDataModel CalendarData { get; set; } = new();
    [Parameter] public bool IsCompactView { get; set; } = true;
    [Parameter] public int GridStartHour { get; set; } = 6;
    [Parameter] public int GridEndHour { get; set; } = 24;
    [Parameter] public string SlideAnimationClass { get; set; } = string.Empty;
    [Parameter] public EventCallback<(TimeSpan?, DateTime)> OnAddEvent { get; set; }
    [Parameter] public EventCallback<CalendarEvent> OnEditEvent { get; set; }
    [Parameter] public EventCallback<CalendarEvent> OnDeleteEvent { get; set; }

    [Inject] private ITagColorService TagColorService { get; set; } = null!;
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;

    private IEnumerable<DateTime> GetThreeDayDates()
    {
        var previousDay = CenterDate.AddDays(-1);
        var nextDay = CenterDate.AddDays(1);
        return new[] { previousDay, CenterDate, nextDay };
    }

    private List<CalendarEvent> GetEventsForDate(DateTime date)
    {
        var dateOnly = DateOnly.FromDateTime(date);
        return CalendarData.EventsByDay.GetValueOrDefault(dateOnly, new List<CalendarEvent>());
    }

    private List<CalendarEvent> AllDayEvents => GetThreeDayDates()
        .SelectMany(date => GetEventsForDate(date))
        .Where(e => e.IsAllDay)
        .OrderBy(e => e.StartsAtUtc)
        .ToList();

    private string GetDayName(DateTime date) => CalendarEventHelper.GetDayName(date);

    private string FormatTime(TimeSpan time) => CalendarEventHelper.FormatTime(time);

    private string FormatDate(DateTime date) => CalendarEventHelper.FormatDate(date);

    private string GetEventBackgroundColor(CalendarEvent evt) => CalendarEventHelper.GetEventBackgroundColor(evt, TagColorService);

    private string? GetEventIcon(CalendarEvent evt) => CalendarEventHelper.GetEventIcon(evt, TagColorService);

    private string GetEventTextColor(CalendarEvent evt) => CalendarEventHelper.GetEventTextColor(evt, TagColorService);

    private (int StartSlot, int DurationSlots) GetEventDisplaySlots(CalendarEvent evt, DateTime targetDate) =>
        CalendarEventHelper.GetEventDisplaySlots(evt, targetDate, GridStartHour, GridEndHour);

    private void stopPropagation(MouseEventArgs e)
    {
        // Prevent event bubbling for nested click handlers
    }

    private string? GetDayBackgroundColor(DateTime date)
    {
        return CalendarFormattingService.GetWeekendBackgroundColor(date, DarkModeService.IsDarkMode);
    }
}
