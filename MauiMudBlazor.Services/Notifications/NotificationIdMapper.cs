namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Maps Guid-based EventReminder IDs to integer notification IDs required by the notification system.
/// Provides deterministic mapping to ensure consistent notification ID for the same reminder.
/// </summary>
public static class NotificationIdMapper
{
    private const int TestNotificationId = 900001;
    private const int MinId = 1;
    private const int MaxId = 899999;

    /// <summary>
    /// Converts a Guid reminder ID to a positive integer notification ID in the range [1-899999].
    /// The conversion is deterministic - the same Guid always produces the same int.
    /// Uses XOR-folding of all 4 bytes to avoid Math.Abs(int.MinValue) overflow issue.
    /// </summary>
    /// <param name="reminderId">The Guid of the EventReminder entity.</param>
    /// <returns>A positive integer suitable for use as a notification ID.</returns>
    public static int ToNotificationId(Guid reminderId)
    {
        // Use XOR-folding of all bytes to get a stable, positive hash
        var bytes = reminderId.ToByteArray();
        
        // XOR fold all 4 bytes into a single int32, avoiding Math.Abs(int.MinValue) overflow
        int hash = 0;
        for (int i = 0; i < 4; i++)
        {
            hash ^= (bytes[i] << (i * 8));
        }
        
        // Ensure positive value and keep in safe range [1-899999] to avoid test ID collision
        // Using bitwise AND with 0x7FFFFFFF ensures positive value without overflow risk
        var id = hash & 0x7FFFFFFF; // Clear sign bit, keeps value positive
        var mappedId = (id % MaxId) + MinId;
        
        return mappedId;
    }

    /// <summary>
    /// Gets the reserved notification ID for test notifications.
    /// This ID is used exclusively by NotificationTestService.
    /// </summary>
    /// <returns>The test notification ID (900001).</returns>
    public static int GetTestNotificationId() => TestNotificationId;
}
