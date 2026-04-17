namespace MauiMudBlazor.Shared.Services.Interfaces;

public interface IAppVersionInfo
{
    string Version { get; }
    string Build { get; }
    string DisplayText { get; }
}
