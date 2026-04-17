using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor.Web;

public sealed class WebAppVersionInfo : IAppVersionInfo
{
    public string Version => typeof(WebAppVersionInfo).Assembly.GetName().Version?.ToString() ?? "0.0.0";
    public string Build => "Web";
    public string DisplayText => $"Web {Version}";
}
