using MauiMudBlazor.Features.Astronomy.Models;

namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardDaySection
{
    public DateTime Date { get; init; }
    public string HeaderText { get; init; } = string.Empty;
    public string? RelativeLabel { get; init; }
    public WeatherDayForecast? WeatherForecast { get; init; }
    public DashboardWeatherWindow WeatherWindow { get; init; } = new();
    public IReadOnlyList<DashboardAgendaItem> AgendaItems { get; init; } = [];

    public bool WeatherAvailable =>
        WeatherForecast?.Hourly.Any(h =>
            h.Time >= WeatherWindow.RangeStart && h.Time <= WeatherWindow.RangeEnd) == true;
}
