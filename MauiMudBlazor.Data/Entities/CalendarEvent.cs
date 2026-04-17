using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class CalendarEvent
{
    public Guid Id { get; set; }

    [MaxLength(200)] public string Title { get; set; } = string.Empty;

    [MaxLength(4000)] public string? Description { get; set; }

    /// <summary>Start instant in UTC (all-day uses local midnight converted to UTC, same idea as todo deadlines).</summary>
    public DateTime StartsAtUtc { get; set; }

    public DateTime? EndsAtUtc { get; set; }

    public bool IsAllDay { get; set; }

    /// <summary>If true, this event repeats annually (e.g., birthdays, name days).</summary>
    public bool IsRecurringAnnual { get; set; }

    /// <summary>Manual display order within calendar day lists (lower = higher on screen).</summary>
    public int Order { get; set; }

    public ICollection<CalendarEventTag> CalendarEventTags { get; set; } = new List<CalendarEventTag>();

    public ICollection<EventReminder> Reminders { get; set; } = new List<EventReminder>();
}
