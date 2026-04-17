using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;

namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardWeatherSlot
{
    public int Hour { get; init; }
    public WeatherHourPoint? HourPoint { get; init; }
    public WeatherConditionKind ConditionKind { get; init; }
    public string SummaryText { get; init; } = string.Empty;
    public bool HasData => HourPoint is not null;
}
