using MauiMudBlazor.Features.Map.Services;
using MauiMudBlazor.Services;
using MauiMudBlazor.Services.Notifications;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.Extensions.Logging;
using MauiMudBlazor.UI;
using Plugin.LocalNotification;
#if ANDROID
using Plugin.LocalNotification.AndroidOption;
#endif
using Plugin.Maui.Audio;


namespace MauiMudBlazor;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
#if ANDROID
            .UseLocalNotification(config =>
            {
                config.AddAndroid(android =>
                {
                    android.AddChannel(new NotificationChannelRequest
                    {
                        Id = "event_reminders",
                        Name = MauiMudBlazor.Shared.Common.AppLabels.NotificationChannelName,
                        Description = MauiMudBlazor.Shared.Common.AppLabels.NotificationChannelDescription,
                        Importance = AndroidImportance.High
                    });
                });
            })
#endif
            .ConfigureFonts(fonts => { fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); });

        var appDataDirectory = GetAppDataDirectory();
        var dbPath = Path.Combine(appDataDirectory, "app.db");
        var dbDir = Path.GetDirectoryName(dbPath);
        if (!string.IsNullOrEmpty(dbDir))
            Directory.CreateDirectory(dbDir);

        // Log database path for debugging
        Console.WriteLine("=== MAUI Application Database Info ===");
        Console.WriteLine($"Database path: {dbPath}");
        Console.WriteLine($"Database directory: {dbDir}");
        Console.WriteLine($"App data directory: {appDataDirectory}");
        Console.WriteLine("=======================================\n");

        builder.Services.AddMauiMudBlazorCore(appDataDirectory);
        builder.Services.AddSingleton<ILocalNotificationService, LocalNotificationService>();
        builder.Services.AddScoped<IMapImportFileAccess, MapImportFileAccess>();
        builder.Services.AddSingleton<IAppVersionInfo, MauiAppVersionInfo>();
        builder.Services.AddSingleton<IAppPlatformCapabilities, MauiAppPlatformCapabilities>();


#if ANDROID
        builder.Services.AddSingleton<IFileDownloadService, Platforms.Android.FileDownloadService>();
#elif WINDOWS
        builder.Services.AddScoped<IFileDownloadService, Platforms.Windows.FileDownloadService>();
#elif IOS
        builder.Services.AddScoped<IFileDownloadService, Platforms.iOS.FileDownloadService>();
#elif MACCATALYST
        builder.Services.AddScoped<IFileDownloadService, Platforms.MacCatalyst.FileDownloadService>();
#else
        builder.Services.AddScoped<IFileDownloadService, Platforms.Windows.FileDownloadService>();
#endif

        // Audio services
        // ReSharper disable once RedundantTypeArgumentsOfMethod
        builder.Services.AddSingleton<IAudioManager>(AudioManager.Current);
        builder.Services.AddSingleton<IAudioService, AudioService>();

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
        
        // Configure logging to suppress EF Core SQL logs
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Error);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Query", LogLevel.Error);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Infrastructure", LogLevel.Error);
        builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Error);

        try
        {
            Directory.CreateDirectory(@"c:\temp");
            File.WriteAllText(@"c:\temp\maui-db-info.txt",
                $"Database path: {dbPath}\r\n" +
                $"Database directory: {dbDir}\r\n" +
                $"App data directory: {appDataDirectory}\r\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write Maui DB info: {ex.Message}");
        }
#endif

        return builder.Build();
    }

    private static string GetAppDataDirectory()
    {
        if (Environment.GetEnvironmentVariable("PLAYWRIGHT_TEST") != "1")
            return FileSystem.AppDataDirectory;

        var playwrightAppDataDir = Environment.GetEnvironmentVariable("PLAYWRIGHT_APP_DATA_DIR");
        if (!string.IsNullOrWhiteSpace(playwrightAppDataDir))
        {
            Directory.CreateDirectory(playwrightAppDataDir);
            return playwrightAppDataDir;
        }

        var isolatedDir = Path.Combine(Path.GetTempPath(), "mauimudblazor-playwright", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(isolatedDir);
        return isolatedDir;
    }
}
