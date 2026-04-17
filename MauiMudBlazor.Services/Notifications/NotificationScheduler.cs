using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// High-level service for orchestrating notification scheduling based on EventReminder entities.
/// Integrates database state with platform notification system.
/// </summary>
public class NotificationScheduler
{
    private readonly ILocalNotificationService _notificationService;
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
    private readonly ILogger<NotificationScheduler> _logger;

    public NotificationScheduler(
        ILocalNotificationService notificationService,
        IDbContextFactory<AppDbContext> dbContextFactory,
        ILogger<NotificationScheduler> logger)
    {
        _notificationService = notificationService;
        _dbContextFactory = dbContextFactory;
        _logger = logger;
    }

    /// <summary>
    /// Schedules all reminders for a specific calendar event.
    /// Past triggers are marked as triggered (missed) and are not scheduled.
    /// </summary>
    /// <param name="eventId">The ID of the calendar event.</param>
    /// <returns>Number of reminders successfully scheduled.</returns>
    public async Task<int> ScheduleRemindersForEventAsync(Guid eventId)
    {
        try
        {
            _logger.LogInformation("Scheduling reminders for event {EventId}", eventId);

            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var calendarEvent = await db.CalendarEvents
                .Include(e => e.Reminders)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (calendarEvent == null)
            {
                _logger.LogWarning("Event {EventId} not found", eventId);
                return 0;
            }

            var now = DateTime.UtcNow;
            var reminders = calendarEvent.Reminders
                .Where(r => !r.IsTriggered)
                .ToList();

            if (!reminders.Any())
            {
                _logger.LogInformation("No reminders to schedule for event {EventId}", eventId);
                return 0;
            }

            var permissionGranted = await _notificationService.RequestNotificationPermissionAsync(
                requestExactAlarmAccess: true);
            if (!permissionGranted)
            {
                _logger.LogWarning(
                    "Notification permission not granted — skipping schedule for event {EventId}",
                    eventId);
                return 0;
            }

            int scheduledCount = 0;
            var missedChanged = false;

            foreach (var reminder in reminders)
            {
                var notifyAtUtc = NotificationTriggerClamp.ResolveNotifyAtUtc(
                    reminder.TriggerAtUtc,
                    calendarEvent.StartsAtUtc,
                    now);

                if (notifyAtUtc is null)
                {
                    reminder.IsTriggered = true;
                    missedChanged = true;
                    _logger.LogInformation(
                        "Marked reminder {ReminderId} as triggered (missed — trigger already past)",
                        reminder.Id);
                    continue;
                }

                var notificationId = NotificationIdMapper.ToNotificationId(reminder.Id);
                var triggerAt = new DateTimeOffset(DateTime.SpecifyKind(notifyAtUtc.Value, DateTimeKind.Utc));

                var (title, description) = ReminderNotificationText.Build(
                    calendarEvent.Title,
                    calendarEvent.Description,
                    calendarEvent.StartsAtUtc,
                    notifyAtUtc.Value,
                    calendarEvent.IsAllDay);

                var success = await _notificationService.ScheduleNotificationAsync(
                    notificationId,
                    title,
                    description,
                    triggerAt,
                    returningData: reminder.Id.ToString("N"));

                if (success)
                {
                    scheduledCount++;
                    _logger.LogDebug(
                        "Scheduled reminder {ReminderId} (notification ID {NotificationId}) for {TriggerAt:yyyy-MM-dd HH:mm:ss}",
                        reminder.Id, notificationId, triggerAt.ToLocalTime());
                }
                else
                {
                    _logger.LogWarning("Failed to schedule reminder {ReminderId} for event {EventId}",
                        reminder.Id, eventId);
                }
            }

            if (missedChanged)
                await db.SaveChangesAsync();

            _logger.LogInformation("Scheduled {Count} reminders for event {EventId}", scheduledCount, eventId);
            return scheduledCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scheduling reminders for event {EventId}", eventId);
            return 0;
        }
    }

    /// <summary>
    /// Cancels all reminders for a specific calendar event.
    /// Used when an event is deleted or before rescheduling.
    /// </summary>
    public async Task<int> CancelRemindersForEventAsync(Guid eventId)
    {
        try
        {
            _logger.LogInformation("Canceling reminders for event {EventId}", eventId);

            await using var db = await _dbContextFactory.CreateDbContextAsync();

            var reminders = await db.EventReminders
                .Where(r => r.EventId == eventId)
                .ToListAsync();

            if (!reminders.Any())
            {
                _logger.LogDebug("No reminders to cancel for event {EventId}", eventId);
                return 0;
            }

            int canceledCount = 0;

            foreach (var reminder in reminders)
            {
                var notificationId = NotificationIdMapper.ToNotificationId(reminder.Id);
                await _notificationService.CancelNotificationAsync(notificationId);
                canceledCount++;

                _logger.LogDebug("Canceled reminder {ReminderId} (notification ID {NotificationId})",
                    reminder.Id, notificationId);
            }

            _logger.LogInformation("Canceled {Count} reminders for event {EventId}", canceledCount, eventId);
            return canceledCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling reminders for event {EventId}", eventId);
            return 0;
        }
    }

    /// <summary>
    /// Reschedules all reminders for a specific calendar event.
    /// Cancels existing notifications and schedules new ones based on current database state.
    /// </summary>
    public async Task<int> RescheduleRemindersForEventAsync(Guid eventId)
    {
        try
        {
            _logger.LogInformation("Rescheduling reminders for event {EventId}", eventId);

            await CancelRemindersForEventAsync(eventId);
            var scheduledCount = await ScheduleRemindersForEventAsync(eventId);

            _logger.LogInformation("Rescheduled {Count} reminders for event {EventId}", scheduledCount, eventId);
            return scheduledCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rescheduling reminders for event {EventId}", eventId);
            return 0;
        }
    }
}
