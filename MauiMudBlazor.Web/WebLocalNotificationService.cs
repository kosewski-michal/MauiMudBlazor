using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor.Web;

public sealed class WebLocalNotificationService(ILogger<WebLocalNotificationService> logger)
    : ILocalNotificationService
{
    public Task<bool> AreNotificationsEnabledAsync() => Task.FromResult(false);

    public Task<bool> RequestNotificationPermissionAsync(bool requestExactAlarmAccess = false)
    {
        logger.LogWarning("Local notifications are not available in the web host.");
        return Task.FromResult(false);
    }

    public Task<bool> ScheduleNotificationAsync(
        int notificationId,
        string title,
        string description,
        DateTimeOffset notifyAt,
        string? returningData = null)
    {
        logger.LogWarning("Local notification {NotificationId} was not scheduled in the web host.", notificationId);
        return Task.FromResult(false);
    }

    public Task CancelNotificationAsync(int notificationId) => Task.CompletedTask;

    public Task<(bool Success, List<int> NotificationIds)> GetPendingNotificationIdsAsync() =>
        Task.FromResult((false, new List<int>()));
}
