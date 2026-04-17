using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class SingleDayView
{
    [Parameter] public DateTime Date { get; set; }
    [Parameter] public List<CalendarEvent> Events { get; set; } = new();
    [Parameter] public bool IsCompactView { get; set; } = true;
    [Parameter] public bool IsCenterDay { get; set; }
    [Parameter] public int GridStartHour { get; set; } = 6;
    [Parameter] public int GridEndHour { get; set; } = 24;
    [Parameter] public string WeekendBackgroundColor { get; set; } = "var(--mud-palette-surface)";
    [Parameter] public string SlideAnimationClass { get; set; } = string.Empty;
    [Parameter] public EventCallback<TimeSpan?> OnAddEvent { get; set; }
    [Parameter] public EventCallback<CalendarEvent> OnEditEvent { get; set; }
    [Parameter] public EventCallback<CalendarEvent> OnDeleteEvent { get; set; }

    [Inject] private ITagColorService TagColorService { get; set; } = null!;
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;

    private List<CalendarEvent> AllDayEvents => Events
        .Where(e => e.IsAllDay)
        .OrderBy(e => e.Title)
        .ToList();

    private List<CalendarEvent> TimedEvents => Events
        .Where(e => !e.IsAllDay)
        .OrderBy(e => e.StartsAtUtc)
        .ToList();

    private string GetDayName(DateTime date) => CalendarEventHelper.GetDayName(date);

    private string FormatTime(TimeSpan time) => CalendarEventHelper.FormatTime(time);

    private string GetEventBackgroundColor(CalendarEvent evt) => CalendarEventHelper.GetEventBackgroundColor(evt, TagColorService);

    private string? GetEventIcon(CalendarEvent evt) => CalendarEventHelper.GetEventIcon(evt, TagColorService);

    private string GetEventTextColor(CalendarEvent evt) => CalendarEventHelper.GetEventTextColor(evt, TagColorService);

    private (int StartSlot, int DurationSlots) GetEventDisplaySlots(CalendarEvent evt) =>
        CalendarEventHelper.GetEventDisplaySlots(evt, Date, GridStartHour, GridEndHour);

    private string? RelativeDayLabel => CalendarFormattingService.GetRelativeDayLabel(Date, AppLabels.CalendarToday);
}
