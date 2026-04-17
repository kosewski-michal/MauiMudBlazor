using System.Globalization;
using MauiMudBlazor.Features.Astronomy.Components;
using MauiMudBlazor.Features.Astronomy.Helpers;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Astronomy.Services.Interfaces;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Implementations;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Astronomy.Pages;

public partial class SunMoonPage : IDisposable
{

    [Inject] private IAstronomyService AstronomyService { get; set; } = null!;
    [Inject] private IOpenMeteoWeatherService WeatherService { get; set; } = null!;
    [Inject] private NavCenterTextService NavCenterTextService { get; set; } = null!;
    [Inject] private IAppSettingsService AppSettings { get; set; } = null!;
    [Inject] private DailyPlanDataService CalendarDataService { get; set; } = null!;

    private CancellationTokenSource? _weatherCts;

    private readonly DailyPlanPageViewModel _calendarVm = new();
    private DateTime? SelectedDate { get; set; } = DateTime.Today;
    private AstronomyDayInfo DayInfo { get; set; } = CreatePlaceholderDayInfo(DateTime.Today);
    private WeatherDayForecast? WeatherForecast { get; set; }
    private bool WeatherLoading { get; set; }
    private string? _errorDetails;

    private string MoonPhaseIcon => MoonPhaseHelper.GetPhaseIcon(DayInfo.MoonPhaseIndex);

    private double MoonIlluminationPercent => DayInfo.MoonIlluminationFraction * 100.0;

    private double MoonPhaseCyclePercent
    {
        get
        {
            var phase = ((DayInfo.MoonPhaseIndex % 1) + 1) % 1;
            return phase * 100.0;
        }
    }

    private string MoonPhaseSvgAria =>
        $"{DayInfo.MoonPhaseName}, {AppLabels.SunMoonIllumination} {MoonIlluminationPercent:F0}%";

    protected override void OnInitialized()
    {
        try
        {
            NavCenterTextService.CenterText = AppLabels.SunMoonTitle;
            AppSettings.SettingsChanged += OnSettingsChanged;
            SyncCalendarViewModel();
            RefreshDayInfo();
        }
        catch (Exception ex)
        {
            CaptureError(ex, "Inicjalizacja strony");
        }
    }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await CalendarDataService.InitializeAsync(_calendarVm);
            await RefreshWeatherAsync();
        }
        catch (Exception ex)
        {
            CaptureError(ex, "Inicjalizacja strony (async)");
        }
    }

    private void OnSettingsChanged(object? sender, EventArgs e)
    {
        try
        {
            RefreshDayInfo();
            _ = RefreshWeatherAsync();
        }
        catch (Exception ex)
        {
            CaptureError(ex, AppLabels.AstronomySectionSettingsChange);
        }
    }

    public void Dispose()
    {
        AppSettings.SettingsChanged -= OnSettingsChanged;
        _weatherCts?.Cancel();
        _weatherCts?.Dispose();
    }

    private async Task OnMiniCalendarDaySelectedAsync(DateTime selectedDay)
    {
        try
        {
            var day = selectedDay.Date;
            if (SelectedDate?.Date == day)
                return;

            SelectedDate = day;
            _calendarVm.SelectedDate = day;
            await CalendarDataService.OnDayNavigationAsync(_calendarVm);
            SelectedDate = _calendarVm.SelectedDate;
            RefreshDayInfo();
            await RefreshWeatherAsync();
        }
        catch (Exception ex)
        {
            CaptureError(ex, AppLabels.AstronomySectionDayPick);
        }
    }

    private async Task PreviousMonthAsync()
    {
        try
        {
            _calendarVm.MonthAnchor = _calendarVm.MonthAnchor.AddMonths(-1);
            await CalendarDataService.LoadMonthAnchorDataAsync(_calendarVm);
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex)
        {
            CaptureError(ex, AppLabels.AstronomySectionPrevMonth);
        }
    }

    private async Task NextMonthAsync()
    {
        try
        {
            _calendarVm.MonthAnchor = _calendarVm.MonthAnchor.AddMonths(1);
            await CalendarDataService.LoadMonthAnchorDataAsync(_calendarVm);
            await InvokeAsync(StateHasChanged);
        }
        catch (Exception ex)
        {
            CaptureError(ex, AppLabels.AstronomySectionNextMonth);
        }
    }

    private async Task OnMonthPickerChangedAsync(DateTime newMonth)
    {
        try
        {
            _calendarVm.UpdateMonthAnchor(newMonth);
            SelectedDate = _calendarVm.SelectedDate;
            await CalendarDataService.LoadMonthAnchorDataAsync(_calendarVm);
            RefreshDayInfo();
            await RefreshWeatherAsync();
        }
        catch (Exception ex)
        {
            CaptureError(ex, AppLabels.AstronomySectionMonthChange);
        }
    }

    private void SyncCalendarViewModel()
    {
        var date = SelectedDate ?? DateTime.Today;
        _calendarVm.SelectedDate = date;
        _calendarVm.MonthAnchor = new DateTime(date.Year, date.Month, 1);
    }

    private void RefreshDayInfo()
    {
        try
        {
            var date = SelectedDate ?? DateTime.Today;
            DayInfo = AstronomyService.GetDayInfo(date);
            StateHasChanged();
        }
        catch (Exception ex)
        {
            DayInfo = CreatePlaceholderDayInfo(SelectedDate ?? DateTime.Today);
            CaptureError(ex, AppLabels.AstronomySectionRefresh);
        }
    }

    private static AstronomyDayInfo CreatePlaceholderDayInfo(DateTime date) => new()
    {
        Date = date.Date,
        LocationName = GeoDefaults.LocationDisplayName,
        Sunrise = date.Date.AddHours(6),
        Sunset = date.Date.AddHours(18),
        MoonPhaseIndex = 0,
        MoonPhaseName = "—",
        MoonIlluminationFraction = 0,
    };

    private async Task RefreshWeatherAsync()
    {
        _weatherCts?.Cancel();
        _weatherCts?.Dispose();
        _weatherCts = new CancellationTokenSource();
        var ct = _weatherCts.Token;

        WeatherLoading = true;
        WeatherForecast = null;
        await InvokeAsync(StateHasChanged);

        try
        {
            var date = SelectedDate ?? DateTime.Today;
            var geo = AppSettings.GeoLocation;
            WeatherForecast = await WeatherService.GetHourlyForecastAsync(
                geo.Latitude,
                geo.Longitude,
                date,
                ct);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            CaptureError(ex, "Pobieranie prognozy pogody");
        }
        finally
        {
            if (!ct.IsCancellationRequested)
            {
                WeatherLoading = false;
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    private Color GetMoonRiseColor() =>
        DayInfo.MoonRise.HasValue || DayInfo.MoonAlwaysUp ? Color.Info : Color.Default;

    private Color GetMoonSetColor() =>
        DayInfo.MoonSet.HasValue || DayInfo.MoonAlwaysUp ? Color.Secondary : Color.Default;

    private static string FormatTime(DateTime time) =>
        time.ToString("t", AppLabels.Culture);

    private static string FormatHour(DateTime time) =>
        time.ToString("HH:mm", AppLabels.Culture);

    private static string FormatTemperature(double? value) =>
        value.HasValue ? $"{value.Value:F1} °C" : "—";

    private static string FormatPrecipitation(double? value) =>
        value.HasValue ? $"{value.Value:F1} mm" : "—";

    private static string FormatCloudCover(int? value) =>
        value.HasValue ? $"{value.Value} %" : "—";

    private static string FormatAverageCloudCover(double? value) =>
        value.HasValue ? $"{value.Value:F0} %" : "—";

    private static string FormatTemperatureRange(WeatherDayForecast forecast)
    {
        if (forecast.MinTemp.HasValue && forecast.MaxTemp.HasValue)
            return $"{forecast.MinTemp.Value:F1} – {forecast.MaxTemp.Value:F1} °C";
        return "—";
    }

    private static Color GetSummaryTemperatureColor(WeatherDayForecast forecast) =>
        WeatherChartHelper.GetTemperatureColor(forecast.MaxTemp);

    private static Color GetSummaryPrecipitationColor(WeatherDayForecast forecast) =>
        WeatherChartHelper.GetPrecipitationColor(forecast.TotalPrecipitationMm);

    private static Color GetSummaryCloudColor(WeatherDayForecast forecast) =>
        WeatherChartHelper.GetCloudCoverColor(
            forecast.AverageCloudCoverPercent.HasValue
                ? (int)Math.Round(forecast.AverageCloudCoverPercent.Value)
                : null);

    private static string FormatMoonRise(AstronomyDayInfo info)
    {
        if (info.MoonAlwaysUp)
            return AppLabels.SunMoonAlwaysUp;
        if (info.MoonAlwaysDown)
            return AppLabels.SunMoonAlwaysDown;
        return info.MoonRise.HasValue ? FormatTime(info.MoonRise.Value) : AppLabels.SunMoonNoMoonRise;
    }

    private static string FormatMoonSet(AstronomyDayInfo info)
    {
        if (info.MoonAlwaysUp)
            return AppLabels.SunMoonAlwaysUp;
        if (info.MoonAlwaysDown)
            return AppLabels.SunMoonAlwaysDown;
        return info.MoonSet.HasValue ? FormatTime(info.MoonSet.Value) : AppLabels.SunMoonNoMoonSet;
    }

    private void CaptureError(Exception ex, string context)
    {
        _errorDetails = AstronomyErrorBoundary.FormatExceptionDetails(ex, context);
        _ = InvokeAsync(StateHasChanged);
    }
}
