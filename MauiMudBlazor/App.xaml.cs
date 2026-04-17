using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Services;
using MauiMudBlazor.Services.Notifications;
using MauiMudBlazor.Shared.Services.Interfaces;
using System.Diagnostics;
#if ANDROID
using Plugin.LocalNotification;
#endif

namespace MauiMudBlazor;

// ReSharper disable once RedundantExtendsListEntry
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new MainPage());

        if (Environment.GetEnvironmentVariable("PLAYWRIGHT_FULLSCREEN") == "1")
        {
            window.Width = 1920;
            window.Height = 1080;
            window.X = 0;
            window.Y = 0;
        }

        return window;
    }

    // ReSharper disable once AsyncVoidMethod
    protected override async void OnStart()
    {
        base.OnStart();

        // Initialize database migrations
        try
        {
            var dbInitializer = Current?.Handler?.MauiContext?.Services.GetService<AppDbInitializer>();
            if (dbInitializer != null) await dbInitializer.MigrateAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to initialize database: {ex}");
            var appSettings = Current?.Handler?.MauiContext?.Services.GetService<IAppSettingsService>();
            if (appSettings is not null)
                appSettings.TagMigrationMessage = string.Format(
                    MauiMudBlazor.Shared.Common.AppLabels.DatabaseMigrationError, ex.Message);
        }

        // Register delivery handlers before sync so immediate deliveries can mark IsTriggered.
        RegisterNotificationDeliveryHandlers();

        // Synchronize notifications with database (after DB is initialized)
        try
        {
            var notificationSync = Current?.Handler?.MauiContext?.Services.GetService<NotificationSyncService>();
            if (notificationSync != null)
            {
                var result = await notificationSync.SyncNotificationsAsync(cancelOrphaned: false);
                Debug.WriteLine($"Notification sync completed: Added={result.Added}, Canceled={result.Canceled}, AlreadySynced={result.AlreadySynced}, Failed={result.Failed}");
                if (result.FailureReason != null)
                    Debug.WriteLine($"Notification sync warning: {result.FailureReason}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to synchronize notifications: {ex}");
        }

        // Initialize audio service
        try
        {
            var audioService = Current?.Handler?.MauiContext?.Services.GetService<IAudioService>();
            if (audioService != null) await audioService.InitializeAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to initialize audio service: {ex.Message}");
        }
    }

    private static void RegisterNotificationDeliveryHandlers()
    {
#if ANDROID
        // Delivered: mark DB only — keep entry in the Android notification shade.
        LocalNotificationCenter.Current.NotificationReceived += e =>
            _ = MarkNotificationTriggeredAsync(
                e.Request.ReturningData,
                e.Request.NotificationId,
                cancelPlatformNotification: false);

        // Tapped: mark + cancel so AutoCancel / explicit cancel clears the shade entry.
        LocalNotificationCenter.Current.NotificationActionTapped += e =>
        {
            if (e.IsTapped)
                _ = MarkNotificationTriggeredAsync(
                    e.Request.ReturningData,
                    e.Request.NotificationId,
                    cancelPlatformNotification: true);
        };
#endif
    }

#if ANDROID
    private static async Task MarkNotificationTriggeredAsync(
        string? returningData,
        int notificationId,
        bool cancelPlatformNotification)
    {
        try
        {
            var services = Current?.Handler?.MauiContext?.Services;
            if (services is null)
                return;

            await using var scope = services.CreateAsyncScope();
            var delivery = scope.ServiceProvider.GetRequiredService<NotificationDeliveryService>();
            await delivery.MarkTriggeredAsync(returningData, notificationId, cancelPlatformNotification);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to mark notification triggered: {ex}");
        }
    }
#endif
}
