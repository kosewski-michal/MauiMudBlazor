using MauiMudBlazor.Features.Astronomy.Models;

namespace MauiMudBlazor.Features.Astronomy.Services.Interfaces;

public interface IOpenMeteoWeatherService
{
    Task<WeatherDayForecast?> GetHourlyForecastAsync(
        double latitude,
        double longitude,
        DateTime date,
        CancellationToken cancellationToken = default);
}
