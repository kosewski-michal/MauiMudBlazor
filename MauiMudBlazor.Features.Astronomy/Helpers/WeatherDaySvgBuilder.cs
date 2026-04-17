using System.Globalization;
using System.Text;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Astronomy.Helpers;

public static class WeatherDaySvgBuilder
{
    private const double Width = 480;
    private const double Height = 340;
    private const double MarginLeft = 44;
    private const double MarginRight = 8;
    private const double MarginTop = 18;
    private const double PlotBottom = 205;
    private const double FooterTop = 215;
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Build(WeatherDayForecast forecast)
    {
        var hourly = forecast.Hourly;
        if (hourly.Count == 0)
            return string.Empty;

        var validTemps = hourly.Where(h => h.TemperatureC.HasValue).Select(h => h.TemperatureC!.Value).ToList();
        var tempAxis = WeatherChartHelper.ComputeTemperatureAxis(validTemps);
        var axisMin = tempAxis.Base;
        var axisMax = validTemps.Count > 0
            ? Math.Ceiling((validTemps.Max() + 2) / tempAxis.TickStep) * tempAxis.TickStep
            : axisMin + tempAxis.TickStep * 5;
        var tempSpan = Math.Max(axisMax - axisMin, tempAxis.TickStep);

        var maxPrecip = hourly.Max(h => h.PrecipitationMm ?? 0);
        var precipScale = maxPrecip > 0 ? maxPrecip : 1;

        var plotLeft = MarginLeft;
        var plotRight = Width - MarginRight;
        var plotWidth = plotRight - plotLeft;
        var count = hourly.Count;
        var stepX = count > 1 ? plotWidth / (count - 1) : 0;

        double X(int index) => plotLeft + index * stepX;
        double TempY(double celsius) => MarginTop + (axisMax - celsius) / tempSpan * (PlotBottom - MarginTop);

        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"");
        sb.Append(F(0)).Append(' ').Append(F(0)).Append(' ').Append(F(Width)).Append(' ').Append(F(Height));
        sb.Append("\" width=\"100%\" height=\"auto\" role=\"img\">");

        sb.Append("<defs>");
        sb.Append("<linearGradient id=\"tempFill\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\">");
        sb.Append("<stop offset=\"0%\" stop-color=\"").Append(WeatherChartHelper.TemperatureColor).Append("\" stop-opacity=\"0.35\"/>");
        sb.Append("<stop offset=\"100%\" stop-color=\"").Append(WeatherChartHelper.TemperatureColor).Append("\" stop-opacity=\"0.02\"/>");
        sb.Append("</linearGradient></defs>");

        // Y-axis gridlines and temperature labels
        for (var t = axisMin; t <= axisMax + 0.001; t += tempAxis.TickStep)
        {
            var y = TempY(t);
            sb.Append("<line x1=\"").Append(F(plotLeft)).Append("\" y1=\"").Append(F(y))
                .Append("\" x2=\"").Append(F(plotRight)).Append("\" y2=\"").Append(F(y))
                .Append("\" stroke=\"var(--mud-palette-lines-default)\" stroke-width=\"1\"/>");
            sb.Append("<text x=\"").Append(F(MarginLeft - 5)).Append("\" y=\"").Append(F(y + 4))
                .Append("\" text-anchor=\"end\" fill=\"var(--mud-palette-text-secondary)\" font-size=\"12\">")
                .Append(((int)t).ToString(Inv)).Append("°</text>");
        }

        // Cloud cover background columns
        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var x = X(i);
            var colW = count > 1 ? stepX : plotWidth;
            var cloud = hour.CloudCoverPercent ?? 0;
            var opacity = (cloud / 100.0 * 0.32).ToString("0.##", Inv);
            sb.Append("<rect x=\"").Append(F(x - colW * 0.45)).Append("\" y=\"").Append(F(MarginTop))
                .Append("\" width=\"").Append(F(colW * 0.9)).Append("\" height=\"").Append(F(PlotBottom - MarginTop))
                .Append("\" fill=\"").Append(WeatherChartHelper.CloudCoverColor).Append("\" opacity=\"").Append(opacity).Append("\"/>");
        }

        // Precipitation bars
        var precipBarMaxH = 42.0;
        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var precip = hour.PrecipitationMm ?? 0;
            if (precip <= 0)
                continue;
            var x = X(i);
            var barH = precip / precipScale * precipBarMaxH;
            var barW = Math.Max(stepX * 0.45, 3);
            sb.Append("<rect x=\"").Append(F(x - barW / 2)).Append("\" y=\"").Append(F(PlotBottom - barH))
                .Append("\" width=\"").Append(F(barW)).Append("\" height=\"").Append(F(barH))
                .Append("\" rx=\"1\" fill=\"").Append(WeatherChartHelper.PrecipitationColor).Append("\" opacity=\"0.85\"/>");

            // Precipitation value label above bar when amount is notable
            if (precip >= 0.5)
            {
                sb.Append("<text x=\"").Append(F(x)).Append("\" y=\"").Append(F(PlotBottom - barH - 4))
                    .Append("\" text-anchor=\"middle\" fill=\"").Append(WeatherChartHelper.PrecipitationColor)
                    .Append("\" font-size=\"9\">")
                    .Append(precip.ToString("0.#", Inv)).Append("</text>");
            }
        }

        // Temperature area fill and line
        var linePoints = new List<string>();
        var areaPoints = new List<string> { $"{F(plotLeft)},{F(PlotBottom)}" };
        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var temp = hour.TemperatureC ?? axisMin;
            var x = X(i);
            var y = TempY(temp);
            var pt = $"{F(x)},{F(y)}";
            linePoints.Add(pt);
            areaPoints.Add(pt);
        }
        areaPoints.Add($"{F(X(count - 1))},{F(PlotBottom)}");

        sb.Append("<polygon points=\"").Append(string.Join(' ', areaPoints)).Append("\" fill=\"url(#tempFill)\"/>");
        sb.Append("<polyline points=\"").Append(string.Join(' ', linePoints))
            .Append("\" fill=\"none\" stroke=\"").Append(WeatherChartHelper.TemperatureColor)
            .Append("\" stroke-width=\"2.5\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/>");

        // Temperature dots and value labels every 3 hours
        for (var i = 0; i < count; i++)
        {
            var hour = hourly[i];
            var temp = hour.TemperatureC ?? axisMin;
            var x = X(i);
            var y = TempY(temp);
            sb.Append("<circle cx=\"").Append(F(x)).Append("\" cy=\"").Append(F(y))
                .Append("\" r=\"3.5\" fill=\"").Append(WeatherChartHelper.TemperatureColor).Append("\"/>");

            if (i % 3 == 0 && hour.TemperatureC.HasValue)
            {
                var labelY = Math.Max(MarginTop + 10, y - 9);
                sb.Append("<text x=\"").Append(F(x)).Append("\" y=\"").Append(F(labelY))
                    .Append("\" text-anchor=\"middle\" fill=\"").Append(WeatherChartHelper.TemperatureColor)
                    .Append("\" font-size=\"10\" font-weight=\"500\">")
                    .Append(((int)Math.Round(hour.TemperatureC.Value)).ToString(Inv)).Append("°</text>");
            }
        }

        // X-axis separator line
        sb.Append("<line x1=\"").Append(F(plotLeft)).Append("\" y1=\"").Append(F(PlotBottom))
            .Append("\" x2=\"").Append(F(plotRight)).Append("\" y2=\"").Append(F(PlotBottom))
            .Append("\" stroke=\"var(--mud-palette-lines-default)\" stroke-width=\"1\"/>");

        // Footer: time labels + condition icons, every 3 hours
        for (var i = 0; i < count; i++)
        {
            if (i % 3 != 0)
                continue;
            var hour = hourly[i];
            var x = X(i);
            var kind = WeatherChartHelper.GetConditionKind(hour);
            sb.Append("<g>");
            sb.Append(Tooltip(hour));
            sb.Append("<text x=\"").Append(F(x)).Append("\" y=\"").Append(F(FooterTop + 12))
                .Append("\" text-anchor=\"middle\" fill=\"var(--mud-palette-text-secondary)\" font-size=\"11\">")
                .Append(hour.Time.ToString("HH")).Append("</text>");
            sb.Append(WeatherChartHelper.GetConditionSymbolSvg(kind, x, FooterTop + 52, 22));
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

    private static string F(double v) => v.ToString("0.##", Inv);
}
