using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Reminders;
using System.Text.Json;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public class CalendarEventDialogViewModel
{
    public Guid? EditingEventId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsAllDay { get; set; } = true;
    public bool IsRecurringAnnual { get; set; }
    public int WeeklyRepeatCount { get; set; } = 0;
    public bool IsWeeklyRepeatExpanded { get; set; } = false;
    public DateTime? SelectedDate { get; set; }
    public TimeSpan? StartTime { get; set; } = TimeSpan.FromHours(9);
    public TimeSpan? EndTime { get; set; }
    public List<string> Tags { get; set; } = [];

    /// <summary>
    /// User-configured reminders.
    /// </summary>
    public List<ReminderConfiguration> Reminders { get; set; } = [];

    public bool IsDisabled => string.IsNullOrWhiteSpace(Title) || !SelectedDate.HasValue;

    public string CreateStateFingerprint()
    {
        var tags = string.Join('\u001f', Tags.OrderBy(t => t, StringComparer.Ordinal));
        var reminders = string.Join('\u001f',
            Reminders
                .OrderBy(r => r.OffsetDays)
                .ThenBy(r => r.TimeOfDay)
                .Select(r => $"{r.OffsetDays}|{r.TimeOfDay:c}"));

        return string.Join('\u001e',
            Title,
            Description,
            IsAllDay,
            IsRecurringAnnual,
            WeeklyRepeatCount,
            SelectedDate?.Date.ToString("yyyy-MM-dd"),
            StartTime?.ToString("c"),
            EndTime?.ToString("c"),
            tags,
            reminders);
    }

    public void MapFrom(CalendarEvent? evt, TimeSpan? defaultNotificationTime = null)
    {
        var notificationTime = ClampTimeOfDay(defaultNotificationTime ?? TimeSpan.FromHours(6));

        if (evt is null)
        {
            Reset();
            return;
        }

        EditingEventId = evt.Id;
        Title = evt.Title;
        Description = evt.Description ?? string.Empty;
        IsAllDay = evt.IsAllDay;
        IsRecurringAnnual = evt.IsRecurringAnnual;

        Tags = evt.CalendarEventTags
                .Select(t => t.Tag)
                .OrderBy(t => t)
                .ToList();

        // Load reminders from database (empty when none were configured)
        Reminders = evt.Reminders?
            .Select(r =>
            {
                var rule = JsonSerializer.Deserialize<ReminderRule>(r.RuleJson) ?? new ReminderRule();
                return new ReminderConfiguration
                {
                    OffsetDays = rule.OffsetDays,
                    TimeOfDay = rule.FixedTimeOfDay ?? notificationTime
                };
            })
            .OrderBy(r => r.OffsetDays)
            .ToList() ?? [];

        var startLocal = evt.StartsAtUtc.ToLocalTime();
        SelectedDate = startLocal.Date;

        if (IsAllDay)
        {
            StartTime = TimeSpan.FromHours(9);
            EndTime = null;
        }
        else
        {
            StartTime = startLocal.TimeOfDay;
            EndTime = evt.EndsAtUtc?.ToLocalTime().TimeOfDay;
        }
    }

    private void Reset()
    {
        EditingEventId = null;
        Title = string.Empty;
        Description = string.Empty;
        IsAllDay = true;
        IsRecurringAnnual = false;
        WeeklyRepeatCount = 0;
        IsWeeklyRepeatExpanded = false;
        SelectedDate = null;
        StartTime = TimeSpan.FromHours(9);
        EndTime = null;
        Tags = [];
        Reminders = [];
    }

    private static TimeSpan ClampTimeOfDay(TimeSpan value)
    {
        var totalMinutes = (int)Math.Clamp(Math.Floor(value.TotalMinutes), 0, 23 * 60 + 59);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    public void SetInitialDate(DateTime initialDate)
    {
        SelectedDate ??= initialDate.Kind == DateTimeKind.Utc
            ? initialDate.ToLocalTime().Date
            : initialDate.Date;
    }

    public void SetInitialTime(TimeSpan? initialTime)
    {
        if (!initialTime.HasValue)
            return;

        StartTime = initialTime.Value;
        IsAllDay = false;
        // Reminders stay empty until the user clicks Add reminder.
    }
}
