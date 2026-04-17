using MauiMudBlazor.Features.Astronomy.Models;
using MudBlazor;

namespace MauiMudBlazor.Features.Astronomy.Helpers;

public enum WeatherConditionKind
{
    Sunny,
    PartlyCloudy,
    Cloudy,
    Drizzle,
    Rain,
    Storm
}

public static class WeatherChartHelper
{
    public const string TemperatureColor = "#FF9800";
    public const string PrecipitationColor = "#2196F3";
    public const string CloudCoverColor = "#78909C";

    public static WeatherConditionKind GetConditionKind(WeatherHourPoint hour)
    {
        var precip = hour.PrecipitationMm ?? 0;
        var cloud = hour.CloudCoverPercent ?? 0;

        if (precip >= 2)
            return WeatherConditionKind.Storm;
        if (precip >= 0.5)
            return WeatherConditionKind.Rain;
        if (precip > 0)
            return WeatherConditionKind.Drizzle;
        if (cloud >= 80)
            return WeatherConditionKind.Cloudy;
        if (cloud >= 40)
            return WeatherConditionKind.PartlyCloudy;
        return WeatherConditionKind.Sunny;
    }

    public static string GetConditionColorHex(WeatherConditionKind kind) =>
        kind switch
        {
            WeatherConditionKind.Storm => "#f44336",
            WeatherConditionKind.Rain => PrecipitationColor,
            WeatherConditionKind.Drizzle => "#5c6bc0",
            WeatherConditionKind.Cloudy => CloudCoverColor,
            WeatherConditionKind.PartlyCloudy => "#7e57c2",
            _ => TemperatureColor
        };

    public static string GetConditionSymbolSvg(WeatherConditionKind kind, double cx, double cy, double size)
    {
        var s = size;
        var fill = GetConditionColorHex(kind);
        return kind switch
        {
            WeatherConditionKind.Sunny =>
                $"<circle cx=\"{F(cx)}\" cy=\"{F(cy)}\" r=\"{F(s * 0.38)}\" fill=\"{fill}\" opacity=\"0.95\"/>" +
                $"<g stroke=\"{fill}\" stroke-width=\"{F(s * 0.07)}\" stroke-linecap=\"round\">" +
                Ray(cx, cy, s, 0) + Ray(cx, cy, s, 45) + Ray(cx, cy, s, 90) + Ray(cx, cy, s, 135) +
                "</g>",
            WeatherConditionKind.PartlyCloudy =>
                $"<circle cx=\"{F(cx - s * 0.22)}\" cy=\"{F(cy - s * 0.2)}\" r=\"{F(s * 0.2)}\" fill=\"{fill}\" opacity=\"0.85\"/>" +
                CloudPath(cx + s * 0.05, cy + s * 0.08, s * 0.55, fill),
            WeatherConditionKind.Cloudy =>
                CloudPath(cx, cy, s * 0.7, fill),
            WeatherConditionKind.Drizzle =>
                CloudPath(cx, cy - s * 0.12, s * 0.55, fill) +
                RainLines(cx, cy + s * 0.15, s, fill, 3),
            WeatherConditionKind.Rain =>
                CloudPath(cx, cy - s * 0.15, s * 0.55, fill) +
                RainLines(cx, cy + s * 0.12, s, fill, 5),
            WeatherConditionKind.Storm =>
                CloudPath(cx, cy - s * 0.18, s * 0.55, fill) +
                $"<path d=\"M {F(cx + s * 0.02)} {F(cy + s * 0.05)} l {F(-s * 0.12)} {F(s * 0.2)} h {F(s * 0.1)} l {F(-s * 0.08)} {F(s * 0.22)} l {F(s * 0.14)} {F(-s * 0.34)} h {F(-s * 0.1)} z\" fill=\"{fill}\"/>",
            _ => ""
        };
    }

    public static string GetConditionIcon(WeatherHourPoint hour) =>
        GetConditionKind(hour) switch
        {
            WeatherConditionKind.Storm => Icons.Material.Filled.Thunderstorm,
            WeatherConditionKind.Rain => Icons.Material.Filled.WaterDrop,
            WeatherConditionKind.Drizzle => Icons.Material.Filled.Grain,
            WeatherConditionKind.Cloudy => Icons.Material.Filled.Cloud,
            WeatherConditionKind.PartlyCloudy => Icons.Material.Filled.WbCloudy,
            _ => Icons.Material.Filled.WbSunny
        };

    public static Color GetConditionColor(WeatherHourPoint hour)
    {
        var precip = hour.PrecipitationMm ?? 0;
        var cloud = hour.CloudCoverPercent ?? 0;

        if (precip >= 2)
            return Color.Error;
        if (precip >= 0.5)
            return Color.Info;
        if (precip > 0)
            return Color.Primary;
        if (cloud >= 80)
            return Color.Secondary;
        if (cloud >= 40)
            return Color.Tertiary;
        return Color.Warning;
    }

    public static Color GetTemperatureColor(double? temp)
    {
        if (!temp.HasValue)
            return Color.Default;
        return temp.Value switch
        {
            >= 28 => Color.Error,
            >= 22 => Color.Warning,
            >= 15 => Color.Success,
            >= 5 => Color.Info,
            _ => Color.Primary
        };
    }

    public static Color GetPrecipitationColor(double? mm) =>
        mm switch
        {
            >= 2 => Color.Error,
            >= 0.5 => Color.Info,
            > 0 => Color.Primary,
            _ => Color.Default
        };

    public static Color GetCloudCoverColor(int? percent) =>
        percent switch
        {
            >= 80 => Color.Secondary,
            >= 40 => Color.Tertiary,
            _ => Color.Warning
        };

    public sealed record TemperatureAxisConfig(double Base, int TickStep);

    public static TemperatureAxisConfig ComputeTemperatureAxis(IReadOnlyList<double> celsius)
    {
        if (celsius.Count == 0)
            return new(0, 2);

        var min = celsius.Min();
        var max = celsius.Max();
        var span = max - min;
        var tick = span <= 4 ? 1 : span <= 10 ? 2 : 5;
        var axisMin = Math.Floor((min - 2) / tick) * tick;
        return new(axisMin, tick);
    }

    private static string F(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    private static string Ray(double cx, double cy, double s, int degrees)
    {
        var rad = degrees * Math.PI / 180;
        var x1 = cx + Math.Cos(rad) * s * 0.48;
        var y1 = cy + Math.Sin(rad) * s * 0.48;
        var x2 = cx + Math.Cos(rad) * s * 0.68;
        var y2 = cy + Math.Sin(rad) * s * 0.68;
        return $"<line x1=\"{F(x1)}\" y1=\"{F(y1)}\" x2=\"{F(x2)}\" y2=\"{F(y2)}\"/>";
    }

    private static string CloudPath(double cx, double cy, double w, string fill)
    {
        var h = w * 0.55;
        return $"<ellipse cx=\"{F(cx - w * 0.2)}\" cy=\"{F(cy)}\" rx=\"{F(w * 0.28)}\" ry=\"{F(h * 0.45)}\" fill=\"{fill}\"/>" +
               $"<ellipse cx=\"{F(cx + w * 0.08)}\" cy=\"{F(cy - h * 0.12)}\" rx=\"{F(w * 0.32)}\" ry=\"{F(h * 0.5)}\" fill=\"{fill}\"/>" +
               $"<ellipse cx=\"{F(cx + w * 0.28)}\" cy=\"{F(cy + h * 0.05)}\" rx=\"{F(w * 0.24)}\" ry=\"{F(h * 0.4)}\" fill=\"{fill}\"/>";
    }

    private static string RainLines(double cx, double cy, double s, string fill, int count)
    {
        var sb = new System.Text.StringBuilder();
        var start = -(count - 1) * 0.12;
        for (var i = 0; i < count; i++)
        {
            var ox = cx + (start + i * 0.24) * s;
            sb.Append($"<line x1=\"{F(ox)}\" y1=\"{F(cy)}\" x2=\"{F(ox - s * 0.06)}\" y2=\"{F(cy + s * 0.22)}\" stroke=\"{fill}\" stroke-width=\"{F(s * 0.07)}\" stroke-linecap=\"round\"/>");
        }
        return sb.ToString();
    }
}
