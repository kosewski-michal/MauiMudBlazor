using MauiMudBlazor.Services.Notifications;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Services;

/// <summary>
/// Service for testing local notifications via <see cref="ILocalNotificationService"/>.
/// Platform-specific delivery lives in the MAUI app implementation.
/// </summary>
public class NotificationTestService
{
    private readonly ILocalNotificationService _notificationService;
    private readonly ILogger<NotificationTestService> _logger;

    public NotificationTestService(
        ILocalNotificationService notificationService,
        ILogger<NotificationTestService> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Complete test flow for sending a test notification with permission check.
    /// </summary>
    public async Task<(bool Success, string Message)> ExecuteTestAsync()
    {
        try
        {
            _logger.LogInformation("Starting test notification flow...");

            _logger.LogInformation("Requesting notification permission...");
            var notificationsEnabled = await _notificationService.AreNotificationsEnabledAsync();
            _logger.LogInformation("Notifications enabled: {Enabled}", notificationsEnabled);

            var granted = await _notificationService.RequestNotificationPermissionAsync(requestExactAlarmAccess: true);
            _logger.LogInformation("Permission granted: {Granted}", granted);

            if (!granted)
                return (false, AppLabels.SettingsNotificationPermissionDenied);

            var targetTime = DateTimeOffset.Now.AddSeconds(10);
            _logger.LogInformation("Scheduling notification for: {TargetTime:yyyy-MM-dd HH:mm:ss}", targetTime);

            var notificationId = NotificationIdMapper.GetTestNotificationId();
            var scheduled = await _notificationService.ScheduleNotificationAsync(
                notificationId,
                AppLabels.SettingsNotificationTestTitleText,
                AppLabels.SettingsNotificationTestBody,
                targetTime);

            if (!scheduled)
                return (false, AppLabels.SettingsNotificationScheduleFailed);

            _logger.LogInformation("Notification sent successfully!");
            return (true, string.Format(AppLabels.SettingsNotificationScheduled, notificationId));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during test notification flow");
            return (false, string.Format(AppLabels.SettingsNotificationError, ex.Message));
        }
    }
}
