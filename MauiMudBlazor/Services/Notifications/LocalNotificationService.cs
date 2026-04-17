#if ANDROID
using Android.App;
using Android.Content;
using Android.OS;
using Android.Provider;
using Plugin.LocalNotification;
using Plugin.LocalNotification.AndroidOption;
using Application = Android.App.Application;
#endif

using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Android implementation of local notification service using Plugin.LocalNotification.
/// Lives in the MAUI app so #if ANDROID is defined for net10.0-android builds.
/// Uses <see cref="AndroidAlarmType.RtcWakeup"/>; the plugin uses exact alarms when the OS allows them
/// (<c>USE_EXACT_ALARM</c> / <c>SCHEDULE_EXACT_ALARM</c> / CanScheduleExactAlarms).
/// </summary>
public class LocalNotificationService : ILocalNotificationService
{
    private readonly ILogger<LocalNotificationService> _logger;

    /// <summary>
    /// Triggers scheduled within this window may fire before pending-list verification.
    /// </summary>
    private static readonly TimeSpan ImmediateScheduleGrace = TimeSpan.FromSeconds(15);

    public LocalNotificationService(ILogger<LocalNotificationService> logger)
    {
        _logger = logger;
    }

#if ANDROID
    public async Task<bool> AreNotificationsEnabledAsync()
    {
        try
        {
            var enabled = await LocalNotificationCenter.Current.AreNotificationsEnabled();
            _logger.LogDebug("Notifications enabled: {Enabled}", enabled);
            return enabled;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if notifications are enabled");
            return false;
        }
    }

    public async Task<bool> RequestNotificationPermissionAsync(bool requestExactAlarmAccess = false)
    {
        try
        {
            _logger.LogInformation(
                "Requesting notification permission (exactAlarmAccess requested: {RequestExactAlarm})",
                requestExactAlarmAccess);

            // Plugin.LocalNotification 11.1.0: POST_NOTIFICATIONS via AskPermission only.
            var granted = await LocalNotificationCenter.Current.RequestNotificationPermission(
                new NotificationPermission { AskPermission = true });
            _logger.LogInformation("Notification permission granted: {Granted}", granted);

            if (requestExactAlarmAccess)
            {
                var canExact = CanScheduleExactAlarms();
                _logger.LogInformation("CanScheduleExactAlarms: {CanExact}", canExact);
                if (!canExact)
                {
                    _logger.LogWarning(
                        "Exact alarms not permitted — opening system exact-alarm settings");
                    OpenExactAlarmSettings();
                }
            }

            return granted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error requesting notification permission");
            return false;
        }
    }

    public async Task<bool> ScheduleNotificationAsync(
        int notificationId,
        string title,
        string description,
        DateTimeOffset notifyAt,
        string? returningData = null)
    {
        try
        {
            var canExact = CanScheduleExactAlarms();
            _logger.LogInformation(
                "Scheduling notification ID {NotificationId} for {NotifyAt:yyyy-MM-dd HH:mm:ss} (RtcWakeup, CanScheduleExactAlarms={CanExact})",
                notificationId, notifyAt.ToLocalTime(), canExact);

            // One-shot: never repeat; AutoCancel so sticky high-priority alerts do not re-buzz on OEM skins.
            // Plugin 11.1.0 uses DateTime? for NotifyTime — build local wall-clock with Kind.Local.
            var localOffset = notifyAt.ToLocalTime();
            var localNotifyAt = DateTime.SpecifyKind(localOffset.DateTime, DateTimeKind.Local);
            var request = new NotificationRequest
            {
                NotificationId = notificationId,
                Title = title,
                Description = description,
                ReturningData = returningData ?? string.Empty,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = localNotifyAt,
                    RepeatType = NotificationRepeat.No,
                    Android = new AndroidScheduleOptions
                    {
                        AlarmType = AndroidAlarmType.RtcWakeup
                    }
                },
                Android = new AndroidOptions
                {
                    Priority = AndroidPriority.High,
                    ChannelId = "event_reminders",
                    AutoCancel = true,
                    VibrationPattern = new long[] { 0, 500, 200, 500 }
                }
            };

            await LocalNotificationCenter.Current.Show(request);

            // Near-immediate schedules may deliver before they appear as pending.
            if (notifyAt <= DateTimeOffset.Now.Add(ImmediateScheduleGrace))
            {
                _logger.LogInformation(
                    "Scheduled notification ID {NotificationId} (near-immediate; skipped pending verify)",
                    notificationId);
                return true;
            }

            var (pendingOk, pendingIds) = await GetPendingNotificationIdsAsync();
            if (!pendingOk)
            {
                _logger.LogWarning(
                    "Could not verify pending list after scheduling ID {NotificationId}; CanScheduleExactAlarms={CanExact}",
                    notificationId, canExact);
                return false;
            }

            if (!pendingIds.Contains(notificationId))
            {
                _logger.LogWarning(
                    "Notification ID {NotificationId} missing from pending list after Show(); CanScheduleExactAlarms={CanExact}",
                    notificationId, canExact);
                return false;
            }

            _logger.LogInformation("Successfully scheduled notification ID {NotificationId}", notificationId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scheduling notification ID {NotificationId}", notificationId);
            return false;
        }
    }

    public Task CancelNotificationAsync(int notificationId)
    {
        try
        {
            _logger.LogDebug("Canceling notification ID {NotificationId}", notificationId);
            LocalNotificationCenter.Current.Cancel(notificationId);
            _logger.LogDebug("Successfully canceled notification ID {NotificationId}", notificationId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling notification ID {NotificationId}", notificationId);
        }

        return Task.CompletedTask;
    }

    public async Task<(bool Success, List<int> NotificationIds)> GetPendingNotificationIdsAsync()
    {
        try
        {
            var pending = await LocalNotificationCenter.Current.GetPendingNotificationList();
            var ids = pending?.Select(n => n.NotificationId).ToList() ?? new List<int>();
            _logger.LogDebug("Found {Count} pending notifications", ids.Count);
            return (true, ids);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending notification list");
            return (false, new List<int>());
        }
    }

    private static bool CanScheduleExactAlarms()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.S)
            return true;

        var context = Platform.CurrentActivity ?? Application.Context;
        var alarmManager = context.GetSystemService(Context.AlarmService) as AlarmManager;
        return alarmManager?.CanScheduleExactAlarms() ?? false;
    }

    private static void OpenExactAlarmSettings()
    {
        var context = Platform.CurrentActivity ?? Application.Context;
        var intent = new Intent(Settings.ActionRequestScheduleExactAlarm);
        intent.SetData(Android.Net.Uri.Parse($"package:{context.PackageName}"));
        if (Platform.CurrentActivity is null)
            intent.AddFlags(ActivityFlags.NewTask);
        context.StartActivity(intent);
    }
#else
    // Non-Android platforms: no-op implementation
    public Task<bool> AreNotificationsEnabledAsync()
    {
        _logger.LogWarning("Local notifications are only supported on Android platform");
        return Task.FromResult(false);
    }

    public Task<bool> RequestNotificationPermissionAsync(bool requestExactAlarmAccess = false)
    {
        _logger.LogWarning("Local notifications are only supported on Android platform");
        return Task.FromResult(false);
    }

    public Task<bool> ScheduleNotificationAsync(
        int notificationId,
        string title,
        string description,
        DateTimeOffset notifyAt,
        string? returningData = null)
    {
        _logger.LogWarning("Local notifications are only supported on Android platform");
        return Task.FromResult(false);
    }

    public Task CancelNotificationAsync(int notificationId)
    {
        _logger.LogWarning("Local notifications are only supported on Android platform");
        return Task.CompletedTask;
    }

    public Task<(bool Success, List<int> NotificationIds)> GetPendingNotificationIdsAsync()
    {
        _logger.LogWarning("Local notifications are only supported on Android platform");
        return Task.FromResult((false, new List<int>()));
    }
#endif
}
