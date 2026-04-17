using System.Globalization;
using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Dashboard.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Dashboard.Services;

public static class DashboardWeatherFormatter
{

    public static IReadOnlyList<DashboardWeatherSlot> BuildSlots(WeatherDayForecast? forecast, int[] hours)
    {
        return hours.Select(hour => BuildSlot(forecast, hour)).ToList();
    }

    public static DashboardWeatherSlot BuildSlot(WeatherDayForecast? forecast, int hour)
    {
        var point = forecast?.Hourly.FirstOrDefault(h => h.Time.Hour == hour);
        if (point is null)
        {
            return new DashboardWeatherSlot
            {
                Hour = hour,
                SummaryText = "—"
            };
        }

        var kind = WeatherChartHelper.GetConditionKind(point);
        return new DashboardWeatherSlot
        {
            Hour = hour,
            HourPoint = point,
            ConditionKind = kind,
            SummaryText = FormatSummary(point, kind)
        };
    }

    public static string FormatHourLabel(int hour) =>
        new DateTime(1, 1, 1, hour, 0, 0).ToString("HH:mm", AppLabels.Culture);

    private static string FormatSummary(WeatherHourPoint point, WeatherConditionKind kind)
    {
        var temp = point.TemperatureC.HasValue ? $"{point.TemperatureC.Value:F0} °C" : "—";
        var precip = point.PrecipitationMm.HasValue ? $"{point.PrecipitationMm.Value:F1} mm" : "0 mm";
        var condition = GetConditionLabel(kind);
        return $"{temp} · {precip} · {condition}";
    }

    public static string GetConditionLabel(WeatherConditionKind kind) =>
        kind switch
        {
            WeatherConditionKind.Storm => AppLabels.WeatherStorm,
            WeatherConditionKind.Rain => AppLabels.WeatherRain,
            WeatherConditionKind.Drizzle => AppLabels.WeatherDrizzle,
            WeatherConditionKind.Cloudy => AppLabels.WeatherCloudy,
            WeatherConditionKind.PartlyCloudy => AppLabels.WeatherPartlyCloudy,
            _ => AppLabels.WeatherSunny
        };
}
