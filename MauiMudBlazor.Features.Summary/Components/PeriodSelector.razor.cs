using MauiMudBlazor.Features.Summary.Models;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class PeriodSelector : ComponentBase
{
    [Parameter] public TimePeriodType SelectedPeriod { get; set; }
    [Parameter] public EventCallback<TimePeriodType> SelectedPeriodChanged { get; set; }

    [Parameter] public DateTime SelectedMonth { get; set; }
    [Parameter] public EventCallback<DateTime> SelectedMonthChanged { get; set; }

    [Parameter] public DateTime? FromDate { get; set; }
    [Parameter] public EventCallback<DateTime?> FromDateChanged { get; set; }

    [Parameter] public DateTime? ToDate { get; set; }
    [Parameter] public EventCallback<DateTime?> ToDateChanged { get; set; }

    private async Task OnSelectedPeriodChanged(TimePeriodType value)
    {
        await SelectedPeriodChanged.InvokeAsync(value);
    }

    private async Task OnMonthChanged(DateTime value)
    {
        await SelectedMonthChanged.InvokeAsync(value);
    }

    private async Task OnFromDateChanged(DateTime? value)
    {
        await FromDateChanged.InvokeAsync(value);
    }

    private async Task OnToDateChanged(DateTime? value)
    {
        await ToDateChanged.InvokeAsync(value);
    }
}
