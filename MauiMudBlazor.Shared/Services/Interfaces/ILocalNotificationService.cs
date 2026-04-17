namespace MauiMudBlazor.Shared.Services.Interfaces;

/// <summary>
/// Platform-agnostic interface for scheduling and managing local notifications.
/// Android implementation uses Plugin.LocalNotification with <c>RtcWakeup</c>
/// (exact alarms via <c>USE_EXACT_ALARM</c> / <c>SCHEDULE_EXACT_ALARM</c>).
/// </summary>
public interface ILocalNotificationService
{
    /// <summary>
    /// Checks if notifications are currently enabled for the application.
    /// </summary>
    /// <returns>True if notifications are enabled, false otherwise.</returns>
    Task<bool> AreNotificationsEnabledAsync();

    /// <summary>
    /// Requests notification permission from the user (required on Android 13+).
    /// </summary>
    /// <param name="requestExactAlarmAccess">If true, also requests access to exact alarms (Android 12+).</param>
    /// <returns>True if permission was granted, false otherwise.</returns>
    Task<bool> RequestNotificationPermissionAsync(bool requestExactAlarmAccess = false);

    /// <summary>
    /// Schedules a notification to be delivered at a specific time.
    /// On Android uses <c>RtcWakeup</c>; exact delivery depends on OS exact-alarm permission.
    /// </summary>
    /// <param name="notificationId">Unique notification identifier (must be positive integer).</param>
    /// <param name="title">Notification title.</param>
    /// <param name="description">Notification body text.</param>
    /// <param name="notifyAt">When the notification should be delivered (DateTimeOffset with timezone).</param>
    /// <param name="returningData">Optional payload (e.g. reminder Guid) returned on delivery/tap.</param>
    /// <returns>True if scheduled successfully, false otherwise.</returns>
    Task<bool> ScheduleNotificationAsync(
        int notificationId,
        string title,
        string description,
        DateTimeOffset notifyAt,
        string? returningData = null);

    /// <summary>
    /// Cancels a previously scheduled notification.
    /// </summary>
    /// <param name="notificationId">The ID of the notification to cancel.</param>
    Task CancelNotificationAsync(int notificationId);

    /// <summary>
    /// Gets a list of all pending (scheduled but not yet delivered) notification IDs.
    /// Useful for debugging and synchronization.
    /// </summary>
    /// <returns>
    /// A result tuple: (success, notificationIds).
    /// success=true: notificationIds contains the full pending list (may be empty if no notifications).
    /// success=false: notificationIds is empty and an error occurred; don't treat as "no notifications".
    /// </returns>
    Task<(bool Success, List<int> NotificationIds)> GetPendingNotificationIdsAsync();
}
