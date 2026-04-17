using MauiMudBlazor.Features.Summary.Models;
using MauiMudBlazor.Features.Summary.Services;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Summary.Pages;

public partial class SummaryPage : ComponentBase
{
    [Inject] private SummaryDataService SummaryDataService { get; set; } = null!;

    private TimePeriodType SelectedPeriod { get; set; } = TimePeriodType.Month;
    private DateTime FromDate { get; set; } = DateTime.Now.AddDays(-7);
    private DateTime ToDate { get; set; } = DateTime.Now;
    private DateTime SelectedMonth { get; set; } = DateTime.Now;
    private SummaryStatisticsModel? Statistics { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task OnSelectedPeriodChanged(TimePeriodType value)
    {
        SelectedPeriod = value;
        await LoadDataAsync();
    }

    private async Task OnFromDateChanged(DateTime? value)
    {
        if (value.HasValue)
        {
            FromDate = value.Value;
            if (SelectedPeriod == TimePeriodType.Custom)
                await LoadDataAsync();
        }
    }

    private async Task OnToDateChanged(DateTime? value)
    {
        if (value.HasValue)
        {
            ToDate = value.Value;
            if (SelectedPeriod == TimePeriodType.Custom)
                await LoadDataAsync();
        }
    }

    private async Task OnMonthChanged(DateTime value)
    {
        SelectedMonth = value;
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var (from, to) = GetDateRange();
        Statistics = await SummaryDataService.GetStatisticsAsync(from, to);

        if (SelectedPeriod == TimePeriodType.Week)
        {
            Statistics.WeeklyCounts = await SummaryDataService.GetWeeklyCountsAsync(from, to);
        }
        else if (SelectedPeriod == TimePeriodType.Month)
        {
            Statistics.MonthlyCounts = await SummaryDataService.GetMonthlyCountsAsync(SelectedMonth.Year, SelectedMonth.Month);
        }

        StateHasChanged();
    }

    private (DateTime from, DateTime to) GetDateRange()
    {
        return SelectedPeriod switch
        {
            TimePeriodType.Week => (DateTime.Now.AddDays(-7), DateTime.Now),
            TimePeriodType.Month => (new DateTime(SelectedMonth.Year, SelectedMonth.Month, 1),
                                  new DateTime(SelectedMonth.Year, SelectedMonth.Month, DateTime.DaysInMonth(SelectedMonth.Year, SelectedMonth.Month)).AddDays(1)),
            TimePeriodType.Custom => (FromDate, ToDate),
            _ => (DateTime.Now.AddDays(-7), DateTime.Now)
        };
    }
}
