namespace MauiMudBlazor.Features.Astronomy.Models;

public sealed class WeatherDayForecast
{
    public required DateTime Date { get; init; }
    public required IReadOnlyList<WeatherHourPoint> Hourly { get; init; }
    public double? MinTemp { get; init; }
    public double? MaxTemp { get; init; }
    public double TotalPrecipitationMm { get; init; }
    public double? AverageCloudCoverPercent { get; init; }
    public string ModelName { get; init; } = "ECMWF IFS 0,25°";
}
