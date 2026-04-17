using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Astronomy.Components;

public partial class WeatherHourlySvgView
{
    [Parameter] public WeatherDayForecast? Forecast { get; set; }

    private MarkupString? _svgMarkup;

    protected override void OnParametersSet()
    {
        _svgMarkup = Forecast is not null && Forecast.Hourly.Count > 0
            ? new MarkupString(WeatherDaySvgBuilder.Build(Forecast))
            : null;
    }
}
