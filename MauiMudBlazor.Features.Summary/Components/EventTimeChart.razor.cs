using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class EventTimeChart : ComponentBase
{
    [Parameter] public Dictionary<string, TimeSpan> EventTimeDistribution { get; set; } = new();
    [Inject] private ITagColorService TagColorService { get; set; } = null!;

    private double[] ChartData { get; set; } = Array.Empty<double>();
    private string[] ChartLabels { get; set; } = Array.Empty<string>();
    private string[] ChartColors { get; set; } = Array.Empty<string>();
    private ChartOptions ChartOptions { get; set; } = new();
    private Dictionary<string, string> TagIcons { get; set; } = new();
    private string TotalTime { get; set; } = string.Empty;

    protected override void OnParametersSet()
    {
        if (!EventTimeDistribution.Any()) return;

        ChartLabels = EventTimeDistribution.Keys.ToArray();
        ChartData = EventTimeDistribution.Values.Select(ts => ts.TotalHours).ToArray();

        ChartColors = ChartLabels.Select(label =>
        {
            var firstTag = label.Split(" + ").FirstOrDefault();
            return !string.IsNullOrEmpty(firstTag) && firstTag != AppLabels.NoTags
                ? TagColorService.GetHexForTag(firstTag)
                : "#808080";
        }).ToArray();

        TagIcons = ChartLabels.ToDictionary(label => label, label =>
        {
            var firstTag = label.Split(" + ").FirstOrDefault();
            return !string.IsNullOrEmpty(firstTag) && firstTag != AppLabels.NoTags
                ? TagColorService.GetIcon(firstTag)
                : "";
        });

        ChartOptions = new ChartOptions { ChartPalette = ChartColors };

        var totalTime = EventTimeDistribution.Values.Aggregate(TimeSpan.Zero, (sum, ts) => sum + ts);
        TotalTime = FormatDuration(totalTime);
    }

    private static string FormatDuration(TimeSpan duration)
    {
        if (duration.TotalDays >= 1)
            return $"{(int)duration.TotalDays}d {duration.Hours}h {duration.Minutes}m";
        if (duration.TotalHours >= 1)
            return $"{(int)duration.TotalHours}h {duration.Minutes}m";
        return $"{duration.Minutes}m";
    }
}
