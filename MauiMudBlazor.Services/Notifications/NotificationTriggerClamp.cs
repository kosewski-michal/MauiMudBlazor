namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Resolves whether a reminder should be scheduled: only future triggers are scheduled.
/// Past triggers are skipped (caller should mark them as missed / triggered).
/// </summary>
public static class NotificationTriggerClamp
{
    /// <summary>
    /// Returns the UTC time to schedule the notification, or <c>null</c> when the trigger
    /// is already in the past (including when the calendar event is still upcoming).
    /// </summary>
    public static DateTime? ResolveNotifyAtUtc(
        DateTime triggerAtUtc,
        DateTime eventStartsAtUtc,
        DateTime utcNow)
    {
        _ = eventStartsAtUtc;

        if (triggerAtUtc > utcNow)
            return DateTime.SpecifyKind(triggerAtUtc, DateTimeKind.Utc);

        return null;
    }
}
