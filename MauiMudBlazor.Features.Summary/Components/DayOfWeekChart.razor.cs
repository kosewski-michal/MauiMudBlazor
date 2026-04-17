using MauiMudBlazor.Features.Summary.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class DayOfWeekChart : ComponentBase
{
    [Parameter] public Dictionary<string, int> DayOfWeekDistribution { get; set; } = new();

    private List<ChartSeries> ChartSeries { get; set; } = new();
    private string[] ChartLabels { get; set; } = Array.Empty<string>();

    protected override void OnParametersSet()
    {
        if (!DayOfWeekDistribution.Any()) return;

        var (dowTodoData, dowEventData, dowNoteData, dowLabels) =
            ChartDataModel.ConvertDayOfWeekDistributionToChart(DayOfWeekDistribution);

        ChartSeries = new List<ChartSeries>
        {
            new() { Name = "Zadania", Data = dowTodoData },
            new() { Name = "Wydarzenia", Data = dowEventData },
            new() { Name = "Notatki", Data = dowNoteData }
        };
        ChartLabels = dowLabels;
    }
}
