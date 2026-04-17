using MauiMudBlazor.Features.Summary.Models;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Summary.Components;

public partial class StatisticsCards : ComponentBase
{
    [Parameter, EditorRequired] public SummaryStatisticsModel Statistics { get; set; } = null!;
}
