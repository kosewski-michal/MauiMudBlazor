using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Components.Controls;

public partial class CalendarDayDot
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;

    [Parameter] public string? Tag { get; set; }
    [Parameter] public string? TooltipText { get; set; }

    private string Tooltip => TooltipText ?? string.Empty;

    private string DotStyle => string.IsNullOrEmpty(Tag)
        ? "background-color: #ccc; color: #1a1a1a;"
        : TagColors.GetChipStyle(Tag);

    private string IconName => TagColors.GetIcon(Tag ?? string.Empty);
}
