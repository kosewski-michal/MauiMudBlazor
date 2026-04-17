namespace MauiMudBlazor.Shared.Services.Interfaces;

public interface IAppPlatformCapabilities
{
    bool SupportsAudio { get; }
    bool SupportsLocalNotifications { get; }
    bool SupportsMapFileAccess { get; }
}
