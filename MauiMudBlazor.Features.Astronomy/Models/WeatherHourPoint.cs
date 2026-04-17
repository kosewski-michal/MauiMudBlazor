namespace MauiMudBlazor.Features.Astronomy.Models;

public sealed class WeatherHourPoint
{
    public required DateTime Time { get; init; }
    public double? TemperatureC { get; init; }
    public double? PrecipitationMm { get; init; }
    public int? CloudCoverPercent { get; init; }
}
