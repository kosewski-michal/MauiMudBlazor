namespace MauiMudBlazor.Features.Calendar.Reminders;

/// <summary>
/// Defines a rule for calculating when a reminder should trigger, relative to an event's date and time.
/// </summary>
public class ReminderRule
{
    /// <summary>
    /// Number of days to offset from the event date (positive means days before event, 0 for same day).
    /// UI shows positive values: 1 = 1 day before, 3 = 3 days before, etc.
    /// </summary>
    public int OffsetDays { get; set; }

    /// <summary>
    /// Number of months to offset from the event date (negative for before, 0 for same month).
    /// </summary>
    public int OffsetMonths { get; set; }

    /// <summary>
    /// Fixed time of day for the reminder (e.g., 06:00). If null, uses the event's start time.
    /// </summary>
    public TimeSpan? FixedTimeOfDay { get; set; }

    /// <summary>
    /// Calculates the UTC datetime when this reminder should trigger.
    /// </summary>
    /// <param name="eventDate">The date of the event (local date).</param>
    /// <param name="eventStartTime">The start time of the event (local time). If null, defaults to 06:00.</param>
    /// <returns>DateTime in UTC when the reminder should trigger.</returns>
    public DateTime CalculateTriggerDateTimeUtc(DateTime eventDate, TimeSpan? eventStartTime)
    {
        // Apply month offset (subtract months)
        var triggerDate = eventDate.AddMonths(-OffsetMonths);
        
        // Apply day offset (subtract days - positive OffsetDays means days before event)
        triggerDate = triggerDate.AddDays(-OffsetDays);

        // Determine the time
        var timeOfDay = FixedTimeOfDay ?? eventStartTime ?? TimeSpan.FromHours(6);

        // Combine date and time
        var localDateTime = triggerDate.Date.Add(timeOfDay);

        // Convert to UTC
        var utcDateTime = DateTime.SpecifyKind(localDateTime, DateTimeKind.Local).ToUniversalTime();

        return utcDateTime;
    }
}
