using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor.Web;

public sealed class WebAppPlatformCapabilities : IAppPlatformCapabilities
{
    public bool SupportsAudio => false;
    public bool SupportsLocalNotifications => false;
    public bool SupportsMapFileAccess => false;
}
