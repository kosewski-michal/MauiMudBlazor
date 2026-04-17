using MauiMudBlazor.Features.Summary.Models;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class TagDistributionChart : ComponentBase
{
    [Parameter] public Dictionary<string, int> TagDistribution { get; set; } = new();
    [Inject] private ITagColorService TagColorService { get; set; } = null!;

    private double[] ChartData { get; set; } = Array.Empty<double>();
    private string[] ChartLabels { get; set; } = Array.Empty<string>();
    private string[] ChartColors { get; set; } = Array.Empty<string>();
    private Dictionary<string, string> TagIcons { get; set; } = new();
    private ChartOptions ChartOptions { get; set; } = new();

    protected override void OnParametersSet()
    {
        if (!TagDistribution.Any()) return;

        var (tagData, tagLabels) = ChartDataModel.ConvertTagDistributionToChart(TagDistribution);
        ChartData = tagData;
        ChartLabels = tagLabels;
        ChartColors = tagLabels.Select(label => TagColorService.GetHexForTag(label)).ToArray();
        TagIcons = tagLabels.ToDictionary(label => label, label => TagColorService.GetIcon(label));
        ChartOptions = new ChartOptions { ChartPalette = ChartColors };
    }
}
