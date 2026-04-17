using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor;

public sealed class MauiAppPlatformCapabilities : IAppPlatformCapabilities
{
    public bool SupportsAudio => true;
#if ANDROID
    public bool SupportsLocalNotifications => true;
#else
    public bool SupportsLocalNotifications => false;
#endif
    public bool SupportsMapFileAccess => true;
}
