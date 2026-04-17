using MauiMudBlazor.Features.Summary.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class MonthlyChart : ComponentBase
{
    [Parameter] public List<MonthlyCount> MonthlyCounts { get; set; } = new();

    private List<ChartSeries> ChartSeries { get; set; } = new();
    private string[] ChartLabels { get; set; } = Array.Empty<string>();

    protected override void OnParametersSet()
    {
        if (!MonthlyCounts.Any()) return;

        var series = ChartDataModel.ConvertToChartSeries(MonthlyCounts);
        ChartSeries = new List<ChartSeries>
        {
            new() { Name = "Zadania", Data = series[0].Select(d => (double)d).ToArray() },
            new() { Name = "Wydarzenia", Data = series[1].Select(d => (double)d).ToArray() },
            new() { Name = "Notatki", Data = series[2].Select(d => (double)d).ToArray() }
        };
        ChartLabels = MonthlyCounts.Select(m => m.MonthLabel).ToArray();
    }
}
