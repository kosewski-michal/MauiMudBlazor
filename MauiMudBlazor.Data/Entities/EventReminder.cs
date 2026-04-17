using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class EventReminder
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public CalendarEvent CalendarEvent { get; set; } = null!;

    /// <summary>
    /// Key mapping to a preset in ReminderPresets (e.g., "day_before_6am").
    /// </summary>
    [MaxLength(50)]
    public string OptionKey { get; set; } = string.Empty;

    /// <summary>
    /// Serialized ReminderRule as JSON, allows recalculation if event changes.
    /// </summary>
    [MaxLength(2000)]
    public string RuleJson { get; set; } = string.Empty;

    /// <summary>
    /// Calculated UTC datetime when this reminder should trigger.
    /// </summary>
    public DateTime TriggerAtUtc { get; set; }

    /// <summary>
    /// Whether this reminder has already been triggered (for future notification system).
    /// </summary>
    public bool IsTriggered { get; set; } = false;
}
