using System.Globalization;
using System.Text;
using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Dashboard.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Dashboard.Services;

public static class DashboardWeatherChartBuilder
{
    private const double Height = 200;
    private const double MarginLeft = 36;
    private const double MarginRight = 8;
    private const double MarginTop = 12;
    private const double PlotBottom = 118;
    private const double FooterTop = 128;
    private const double MinBarWidth = 32;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Build(WeatherDayForecast? forecast, DashboardWeatherWindow window, string instanceId)
    {
        if (forecast is null || forecast.Hourly.Count == 0)
            return string.Empty;

        var hourly = forecast.Hourly
            .Where(h => h.Time >= window.RangeStart && h.Time <= window.RangeEnd)
            .OrderBy(h => h.Time)
            .ToList();

        if (hourly.Count == 0)
            return string.Empty;

        var width = Math.Max(280, MarginLeft + MarginRight + hourly.Count * MinBarWidth);
        var validTemps = hourly.Where(h => h.TemperatureC.HasValue).Select(h => h.TemperatureC!.Value).ToList();
        var tempAxis = WeatherChartHelper.ComputeTemperatureAxis(validTemps);
        var axisMin = tempAxis.Base;
        var axisMax = validTemps.Count > 0
            ? Math.Ceiling((validTemps.Max() + 2) / tempAxis.TickStep) * tempAxis.TickStep
            : axisMin + tempAxis.TickStep * 4;
        var tempSpan = Math.Max(axisMax - axisMin, tempAxis.TickStep);

        var maxPrecip = hourly.Max(h => h.PrecipitationMm ?? 0);
        var precipScale = maxPrecip > 0 ? maxPrecip : 1;

        var plotLeft = MarginLeft;
        var plotRight = width - MarginRight;
        var plotWidth = plotRight - plotLeft;
        var count = hourly.Count;
        var stepX = count > 1 ? plotWidth / (count - 1) : 0;

        double X(int index) => plotLeft + index * stepX;
        double TempY(double celsius) => MarginTop + (axisMax - celsius) / tempSpan * (PlotBottom - MarginTop);

        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"");
        sb.Append(F(0)).Append(' ').Append(F(0)).Append(' ').Append(F(width)).Append(' ').Append(F(Height));
        sb.Append("\" preserveAspectRatio=\"xMinYMid meet\" role=\"img\">");

        sb.Append("<defs>");
        var fillId = $"dashTempFill_{SanitizeId(instanceId)}";
        sb.Append("<linearGradient id=\"").Append(fillId).Append("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">");
        sb.Append("<stop offset=\"0%\" stop-color=\"").Append(WeatherChartHelper.TemperatureColor).Append("\" stop-opacity=\"0.3\"/>");
        sb.Append("<stop offset=\"100%\" stop-color=\"").Append(WeatherChartHelper.TemperatureColor).Append("\" stop-opacity=\"0.02\"/>");
        sb.Append("</linearGradient></defs>");

        for (var t = axisMin; t <= axisMax + 0.001; t += tempAxis.TickStep)
        {
            var y = TempY(t);
            sb.Append("<line x1=\"").Append(F(plotLeft)).Append("\" y1=\"").Append(F(y))
                .Append("\" x2=\"").Append(F(plotRight)).Append("\" y2=\"").Append(F(y))
                .Append("\" stroke=\"var(--mud-palette-lines-default)\" stroke-width=\"0.75\" opacity=\"0.6\"/>");
            sb.Append("<text x=\"").Append(F(MarginLeft - 4)).Append("\" y=\"").Append(F(y + 3))
                .Append("\" text-anchor=\"end\" fill=\"var(--mud-palette-text-secondary)\" font-size=\"9\">")
                .Append(((int)t).ToString(Inv)).Append("°</text>");
        }

        if (window.CurrentHourMarker is { } marker)
        {
            var markerIndex = hourly.FindIndex(h => h.Time == marker);
            if (markerIndex >= 0)
            {
                var mx = X(markerIndex);
                sb.Append("<line x1=\"").Append(F(mx)).Append("\" y1=\"").Append(F(MarginTop))
                    .Append("\" x2=\"").Append(F(mx)).Append("\" y2=\"").Append(F(PlotBottom))
                    .Append("\" stroke=\"var(--mud-palette-primary)\" stroke-width=\"1.5\" stroke-dasharray=\"4 3\" opacity=\"0.85\"/>");
            }
        }

        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var x = X(i);
            var colW = count > 1 ? stepX : plotWidth;
            var cloud = hour.CloudCoverPercent ?? 0;
            var opacity = (cloud / 100.0 * 0.28).ToString("0.##", Inv);
            sb.Append("<rect x=\"").Append(F(x - colW * 0.45)).Append("\" y=\"").Append(F(MarginTop))
                .Append("\" width=\"").Append(F(colW * 0.9)).Append("\" height=\"").Append(F(PlotBottom - MarginTop))
                .Append("\" fill=\"").Append(WeatherChartHelper.CloudCoverColor).Append("\" opacity=\"").Append(opacity).Append("\"/>");
        }

        var precipBarMaxH = 22;
        for (var i = 0; i < count; i++)
        {
            var precip = hourly[i].PrecipitationMm ?? 0;
            if (precip <= 0)
                continue;
            var x = X(i);
            var barH = precip / precipScale * precipBarMaxH;
            var barW = Math.Max(stepX * 0.4, 3);
            sb.Append("<rect x=\"").Append(F(x - barW / 2)).Append("\" y=\"").Append(F(PlotBottom - barH))
                .Append("\" width=\"").Append(F(barW)).Append("\" height=\"").Append(F(barH))
                .Append("\" rx=\"1\" fill=\"").Append(WeatherChartHelper.PrecipitationColor).Append("\" opacity=\"0.9\"/>");
        }

        var linePoints = new List<string>();
        var areaPoints = new List<string> { $"{F(plotLeft)},{F(PlotBottom)}" };
        for (var i = 0; i < count; i++)
        {
            var temp = hourly[i].TemperatureC ?? axisMin;
            var x = X(i);
            var y = TempY(temp);
            var pt = $"{F(x)},{F(y)}";
            linePoints.Add(pt);
            areaPoints.Add(pt);
        }
        areaPoints.Add($"{F(X(count - 1))},{F(PlotBottom)}");

        sb.Append("<polygon points=\"").Append(string.Join(' ', areaPoints)).Append("\" fill=\"url(#").Append(fillId).Append(")\"/>");
        sb.Append("<polyline points=\"").Append(string.Join(' ', linePoints))
            .Append("\" fill=\"none\" stroke=\"").Append(WeatherChartHelper.TemperatureColor)
            .Append("\" stroke-width=\"2\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");

        for (var i = 0; i < count; i++)
        {
            var temp = hourly[i].TemperatureC ?? axisMin;
            var x = X(i);
            var y = TempY(temp);
            sb.Append("<circle cx=\"").Append(F(x)).Append("\" cy=\"").Append(F(y))
                .Append("\" r=\"3\" fill=\"").Append(WeatherChartHelper.TemperatureColor).Append("\"/>");
        }

        var rangeDay = window.RangeStart.Date;
        var labelStep = count <= 8 ? 1 : 2;
        for (var i = 0; i < count; i++)
        {
            if (i % labelStep != 0 && i != count - 1)
                continue;
            var x = X(i);
            sb.Append("<text x=\"").Append(F(x)).Append("\" y=\"").Append(F(PlotBottom + 12))
                .Append("\" text-anchor=\"middle\" fill=\"var(--mud-palette-text-secondary)\" font-size=\"9\">")
                .Append(FormatAxisHour(hourly[i].Time, rangeDay)).Append("</text>");
        }

        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var x = X(i);
            var iconY = FooterTop + 18;
            var kind = WeatherChartHelper.GetConditionKind(hour);
            sb.Append("<g>");
            sb.Append(Tooltip(hour));
            sb.Append(WeatherChartHelper.GetConditionSymbolSvg(kind, x, iconY, 14));
            var tempLabel = hour.TemperatureC.HasValue ? $"{hour.TemperatureC.Value:F0}°" : "—";
            sb.Append("<text x=\"").Append(F(x)).Append("\" y=\"").Append(F(FooterTop + 38))
                .Append("\" text-anchor=\"middle\" fill=\"var(--mud-palette-text-primary)\" font-size=\"8\" font-weight=\"600\">")
                .Append(tempLabel).Append("</text>");
            sb.Append("</g>");
        }

        sb.Append("</svg>");
        return sb.ToString();
    }

    private static string Tooltip(WeatherHourPoint hour)
    {
        var temp = hour.TemperatureC.HasValue ? $"{hour.TemperatureC.Value:F1} °C" : "—";
        var precip = hour.PrecipitationMm.HasValue ? $"{hour.PrecipitationMm.Value:F1} mm" : "—";
        var cloud = hour.CloudCoverPercent.HasValue ? $"{hour.CloudCoverPercent.Value} %" : "—";
        var time = hour.Time.ToString("HH:mm", AppLabels.Culture);
        var text = $"{time}: {temp}, opady {precip}, zachmurzenie {cloud}";
        return $"<title>{EscapeXml(text)}</title>";
    }

    private static string EscapeXml(string text) =>
        text.Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal);

    private static string FormatAxisHour(DateTime time, DateTime rangeDay) =>
        time.Date == rangeDay ? time.ToString("HH", Inv) : "+" + time.ToString("HH", Inv);

    private static string F(double v) => v.ToString("0.##", Inv);

    private static string SanitizeId(string id) =>
        string.Concat(id.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
}
