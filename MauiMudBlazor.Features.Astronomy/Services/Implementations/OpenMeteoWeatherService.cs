using System.Globalization;
using System.Text.Json;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Astronomy.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace MauiMudBlazor.Features.Astronomy.Services.Implementations;

public sealed class OpenMeteoWeatherService(HttpClient httpClient, ILogger<OpenMeteoWeatherService> logger)
    : IOpenMeteoWeatherService
{
    private const int MaxForecastDays = 16;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<WeatherDayForecast?> GetHourlyForecastAsync(
        double latitude,
        double longitude,
        DateTime date,
        CancellationToken cancellationToken = default)
    {
        var day = date.Date;
        var today = DateTime.Today;
        if (day < today || day > today.AddDays(MaxForecastDays))
            return null;

        var dateStr = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lng = longitude.ToString(CultureInfo.InvariantCulture);

        var url =
            $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lng}" +
            "&hourly=temperature_2m,precipitation,cloud_cover" +
            "&models=ecmwf_ifs025" +
            "&timezone=Europe%2FWarsaw" +
            $"&start_date={dateStr}&end_date={dateStr}";

        try
        {
            var response = await httpClient.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Open-Meteo forecast failed with status {StatusCode} for {Date}",
                    response.StatusCode,
                    dateStr);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<OpenMeteoForecastResponse>(stream, JsonOptions, cancellationToken);
            return MapToForecast(day, data);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Open-Meteo forecast request failed for {Date}", dateStr);
            return null;
        }
    }

    private static WeatherDayForecast? MapToForecast(DateTime day, OpenMeteoForecastResponse? data)
    {
        var hourly = data?.Hourly;
        if (hourly?.Time is null || hourly.Time.Count == 0)
            return null;

        var points = new List<WeatherHourPoint>();
        for (var i = 0; i < hourly.Time.Count; i++)
        {
            if (!DateTime.TryParse(hourly.Time[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
                continue;

            points.Add(new WeatherHourPoint
            {
                Time = time,
                TemperatureC = GetAt(hourly.Temperature2m, i),
                PrecipitationMm = GetAt(hourly.Precipitation, i),
                CloudCoverPercent = GetCloudCoverAt(hourly.CloudCover, i)
            });
        }

        if (points.Count == 0)
            return null;

        var temps = points.Where(p => p.TemperatureC.HasValue).Select(p => p.TemperatureC!.Value).ToList();
        var precip = points.Where(p => p.PrecipitationMm.HasValue).Sum(p => p.PrecipitationMm!.Value);
        var clouds = points.Where(p => p.CloudCoverPercent.HasValue).Select(p => (double)p.CloudCoverPercent!.Value).ToList();

        return new WeatherDayForecast
        {
            Date = day,
            Hourly = points,
            MinTemp = temps.Count > 0 ? temps.Min() : null,
            MaxTemp = temps.Count > 0 ? temps.Max() : null,
            TotalPrecipitationMm = precip,
            AverageCloudCoverPercent = clouds.Count > 0 ? clouds.Average() : null
        };
    }

    private static double? GetAt(List<double?>? list, int index) =>
        list is not null && index < list.Count ? list[index] : null;

    private static int? GetCloudCoverAt(List<double?>? list, int index)
    {
        var value = GetAt(list, index);
        return value.HasValue ? (int)Math.Round(value.Value) : null;
    }
}
