using MauiMudBlazor.Features.Summary.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class PriorityChart : ComponentBase
{
    [Parameter] public Dictionary<string, int> PriorityDistribution { get; set; } = new();

    private double[] ChartData { get; set; } = Array.Empty<double>();
    private string[] ChartLabels { get; set; } = Array.Empty<string>();
    private ChartOptions ChartOptions { get; set; } = new();

    protected override void OnParametersSet()
    {
        if (!PriorityDistribution.Any()) return;

        var (prioData, prioLabels, prioColors) = ChartDataModel.ConvertPriorityDistributionToChart(PriorityDistribution);
        ChartData = prioData;
        ChartLabels = prioLabels;
        ChartOptions = new ChartOptions { ChartPalette = prioColors };
    }
}
