using System.Text.Json.Serialization;

namespace MauiMudBlazor.Features.Astronomy.Models;

internal sealed class OpenMeteoForecastResponse
{
    [JsonPropertyName("hourly")]
    public OpenMeteoHourlyData? Hourly { get; set; }
}

internal sealed class OpenMeteoHourlyData
{
    [JsonPropertyName("time")]
    public List<string>? Time { get; set; }

    [JsonPropertyName("temperature_2m")]
    public List<double?>? Temperature2m { get; set; }

    [JsonPropertyName("precipitation")]
    public List<double?>? Precipitation { get; set; }

    [JsonPropertyName("cloud_cover")]
    public List<double?>? CloudCover { get; set; }
}
