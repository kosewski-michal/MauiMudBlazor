using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Service for synchronizing scheduled notifications with the database.
/// Ensures consistency between system-scheduled notifications and EventReminder entities
/// after app restart or notification system changes.
/// 
/// Safety principles:
/// - If reading pending notifications fails, sync stops without canceling any alarms
/// - If reading database fails, sync stops without canceling any alarms
/// - Only reschedule missing future notifications; only cancel orphaned after both reads succeed
/// - Past untriggered reminders are marked triggered (missed), never re-scheduled
/// </summary>
public class NotificationSyncService
{
    private readonly ILocalNotificationService _notificationService;
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly ILogger<NotificationSyncService> _logger;

    public NotificationSyncService(
        ILocalNotificationService notificationService,
        IDbContextFactory<AppDbContext> dbContextFactory,
        ILogger<NotificationSyncService> logger)
    {
        _notificationService = notificationService;
        _dbContextFactory = dbContextFactory;
        _logger = logger;
    }

    /// <summary>
    /// Synchronizes pending system notifications with the database.
    /// Re-schedules missing future notifications and optionally cancels orphaned ones.
    /// </summary>
    /// <param name="cancelOrphaned">If true, cancels system notifications that don't exist in the database.
    /// Only executed if both pending and database reads succeed completely.</param>
    /// <returns>Sync statistics (added, canceled, already synced, failed).</returns>
    public async Task<SyncResult> SyncNotificationsAsync(bool cancelOrphaned = true)
    {
        try
        {
            _logger.LogInformation("Starting notification synchronization (cancelOrphaned: {CancelOrphaned})", cancelOrphaned);

            // Step 1: Get pending notification IDs from the system
            var (pendingSuccess, pendingIds) = await _notificationService.GetPendingNotificationIdsAsync();
            
            if (!pendingSuccess)
            {
                _logger.LogError("Failed to read pending notifications from system. Aborting sync to avoid data loss.");
                return new SyncResult 
                { 
                    Added = 0, 
                    Canceled = 0, 
                    AlreadySynced = 0,
                    Failed = 1,
                    FailureReason = "Could not read pending notifications from system"
                };
            }

            var pendingSet = pendingIds.ToHashSet();
            _logger.LogDebug("Successfully read {Count} pending notifications in system", pendingIds.Count);

            await using var db = await _dbContextFactory.CreateDbContextAsync();
            var now = DateTime.UtcNow;
            
            List<EventReminder> untriggeredReminders;
            try
            {
                untriggeredReminders = await db.EventReminders
                    .Include(r => r.CalendarEvent)
                    .Where(r => !r.IsTriggered)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read reminders from database. Aborting sync to avoid data loss.");
                return new SyncResult 
                { 
                    Added = 0, 
                    Canceled = 0, 
                    AlreadySynced = 0,
                    Failed = 1,
                    FailureReason = "Could not read database"
                };
            }

            // Mark past triggers as missed — never re-schedule them
            var missed = untriggeredReminders
                .Where(r => NotificationTriggerClamp.ResolveNotifyAtUtc(
                    r.TriggerAtUtc, r.CalendarEvent.StartsAtUtc, now) is null)
                .ToList();

            foreach (var reminder in missed)
            {
                reminder.IsTriggered = true;
                _logger.LogInformation(
                    "Marked reminder {ReminderId} as triggered during sync (missed — trigger already past)",
                    reminder.Id);
            }

            if (missed.Count > 0)
                await db.SaveChangesAsync();

            var candidateReminders = untriggeredReminders
                .Where(r => !r.IsTriggered)
                .Where(r => NotificationTriggerClamp.ResolveNotifyAtUtc(
                    r.TriggerAtUtc, r.CalendarEvent.StartsAtUtc, now) is not null)
                .ToList();

            _logger.LogDebug(
                "Sync candidates: {CandidateCount} future, {MissedCount} marked missed",
                candidateReminders.Count, missed.Count);

            int added = 0;
            int alreadySynced = 0;
            int failed = 0;
            var expectedIds = new HashSet<int>();

            foreach (var reminder in candidateReminders)
            {
                var notifyAtUtc = NotificationTriggerClamp.ResolveNotifyAtUtc(
                    reminder.TriggerAtUtc,
                    reminder.CalendarEvent.StartsAtUtc,
                    now);

                if (notifyAtUtc is null)
                    continue;

                var notificationId = NotificationIdMapper.ToNotificationId(reminder.Id);
                expectedIds.Add(notificationId);

                if (pendingSet.Contains(notificationId))
                {
                    alreadySynced++;
                    continue;
                }

                var (title, description) = ReminderNotificationText.Build(
                    reminder.CalendarEvent.Title,
                    reminder.CalendarEvent.Description,
                    reminder.CalendarEvent.StartsAtUtc,
                    notifyAtUtc.Value,
                    reminder.CalendarEvent.IsAllDay);

                var triggerAt = new DateTimeOffset(DateTime.SpecifyKind(notifyAtUtc.Value, DateTimeKind.Utc));

                try
                {
                    var success = await _notificationService.ScheduleNotificationAsync(
                        notificationId,
                        title,
                        description,
                        triggerAt,
                        returningData: reminder.Id.ToString("N"));

                    if (success)
                    {
                        added++;
                        _logger.LogInformation("Re-scheduled missing notification ID {NotificationId} for reminder {ReminderId}",
                            notificationId, reminder.Id);
                    }
                    else
                    {
                        failed++;
                        _logger.LogWarning("Failed to re-schedule notification ID {NotificationId} for reminder {ReminderId}",
                            notificationId, reminder.Id);
                    }
                }
                catch (Exception ex)
                {
                    failed++;
                    _logger.LogWarning(ex, "Exception while scheduling notification ID {NotificationId} for reminder {ReminderId}",
                        notificationId, reminder.Id);
                }
            }

            int canceled = 0;

            if (cancelOrphaned && pendingSuccess)
            {
                var orphanedIds = pendingIds.Where(id => !expectedIds.Contains(id)).ToList();

                foreach (var orphanedId in orphanedIds)
                {
                    if (orphanedId == NotificationIdMapper.GetTestNotificationId())
                        continue;

                    try
                    {
                        await _notificationService.CancelNotificationAsync(orphanedId);
                        canceled++;
                        _logger.LogInformation("Canceled orphaned notification ID {OrphanedId}", orphanedId);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to cancel orphaned notification ID {OrphanedId}", orphanedId);
                    }
                }
            }

            var result = new SyncResult
            {
                Added = added,
                Canceled = canceled,
                AlreadySynced = alreadySynced,
                Failed = failed,
                FailureReason = null
            };

            _logger.LogInformation("Notification sync completed: {Added} added, {Canceled} canceled, {AlreadySynced} already synced, {Failed} failed",
                result.Added, result.Canceled, result.AlreadySynced, result.Failed);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during notification synchronization");
            return new SyncResult 
            { 
                Added = 0, 
                Canceled = 0, 
                AlreadySynced = 0,
                Failed = 1,
                FailureReason = $"Unexpected error: {ex.Message}"
            };
        }
    }

    public record SyncResult
    {
        public int Added { get; init; }
        public int Canceled { get; init; }
        public int AlreadySynced { get; init; }
        public int Failed { get; init; }
        public string? FailureReason { get; init; }
    }
}
