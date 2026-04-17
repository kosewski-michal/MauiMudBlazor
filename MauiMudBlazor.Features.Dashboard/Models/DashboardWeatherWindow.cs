namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardWeatherWindow
{
    public DateTime RangeStart { get; init; }
    public DateTime RangeEnd { get; init; }
    public bool IsSliding { get; init; }
    public bool SpansNextDay { get; init; }
    public string RangeLabel { get; init; } = string.Empty;
    public DateTime? CurrentHourMarker { get; init; }
}
