using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.Maui.ApplicationModel;

namespace MauiMudBlazor.Services;

public sealed class MauiAppVersionInfo : IAppVersionInfo
{
    public string Version => AppInfo.Current.VersionString;

    public string Build => AppInfo.Current.BuildString;

    public string DisplayText => Version;
}
