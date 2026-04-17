using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Marks EventReminder rows as triggered when a local notification is delivered or tapped.
/// Platform cancel is only for tap — leaving the shade entry visible after delivery.
/// </summary>
public sealed class NotificationDeliveryService(
    IDbContextFactory<AppDbContext> dbContextFactory,
    ILocalNotificationService notificationService,
    ILogger<NotificationDeliveryService> logger)
{
    /// <param name="cancelPlatformNotification">
    /// When true (user tap), remove the platform notification from the shade.
    /// When false (delivered / received), keep it visible until swipe or tap (<c>AutoCancel</c>).
    /// </param>
    public async Task MarkTriggeredAsync(
        string? returningData,
        int notificationId,
        bool cancelPlatformNotification = false)
    {
        try
        {
            await using var db = await dbContextFactory.CreateDbContextAsync();

            if (Guid.TryParse(returningData, out var reminderId))
            {
                var byGuid = await db.EventReminders.FirstOrDefaultAsync(r => r.Id == reminderId);
                if (byGuid is not null)
                {
                    if (!byGuid.IsTriggered)
                    {
                        byGuid.IsTriggered = true;
                        await db.SaveChangesAsync();
                        logger.LogInformation("Marked reminder {ReminderId} as triggered (ReturningData)", reminderId);
                    }

                    if (cancelPlatformNotification)
                        await notificationService.CancelNotificationAsync(notificationId);
                    return;
                }
            }

            if (notificationId == NotificationIdMapper.GetTestNotificationId())
            {
                if (cancelPlatformNotification)
                    await notificationService.CancelNotificationAsync(notificationId);
                return;
            }

            // Fallback: match by mapped notification id among pending reminders
            var candidates = await db.EventReminders
                .Where(r => !r.IsTriggered)
                .ToListAsync();

            var match = candidates.FirstOrDefault(r =>
                NotificationIdMapper.ToNotificationId(r.Id) == notificationId);

            if (match is null)
            {
                logger.LogDebug(
                    "No reminder found for delivered notification {NotificationId}",
                    notificationId);
                if (cancelPlatformNotification)
                    await notificationService.CancelNotificationAsync(notificationId);
                return;
            }

            match.IsTriggered = true;
            await db.SaveChangesAsync();
            logger.LogInformation(
                "Marked reminder {ReminderId} as triggered (NotificationId fallback {NotificationId})",
                match.Id, notificationId);

            if (cancelPlatformNotification)
                await notificationService.CancelNotificationAsync(notificationId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to mark reminder triggered for notification {NotificationId}", notificationId);
        }
    }
}
