using MauiMudBlazor.Features.Calendar.Models.Data;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Calendar.Components.Controls;

public partial class CalendarItemCard
{
    private CalendarItemCardPresentation _presentation = null!;
    [Inject] private ITagColorService TagColors { get; set; } = null!;


    [Parameter] public object Item { get; set; } = null!;
    [Parameter] public CalendarItemType ItemType { get; set; }
    [Parameter] public EventCallback OnEdit { get; set; }
    [Parameter] public bool IsMonthGridView { get; set; }
    [Parameter] public bool IconOnly { get; set; }
    [Parameter] public bool HasActions { get; set; }
    [Parameter] public RenderFragment? Actions { get; set; }

    private bool IsExpanded { get; set; }

    private string PaperClass =>
        $"item-card mb-1{(_presentation.Display.HasTags ? " item-card-colored" : "")}{(HasActions ? " item-card-with-actions" : "")}";

    private string PaperStyle
    {
        get
        {
            var d = _presentation.Display;

            // Background from tag color (highest priority)
            if (d is { HasTags: true, ChipStyle: not null })
                return d.ChipStyle;

            // Outlined: transparent with thematic color border
            return d.ChipVariant == Variant.Outlined
                ? $"background: transparent; border: 1px solid {ToMudCssVar(d.ChipColor)};"
                :
                // Filled: full background color, white text
                $"background: {ToMudCssVar(d.ChipColor)}; color: var(--mud-palette-white);";
        }
    }

    private static string ToMudCssVar(Color c)
    {
        return c switch
        {
            Color.Primary => "var(--mud-palette-primary)",
            Color.Secondary => "var(--mud-palette-secondary)",
            Color.Tertiary => "var(--mud-palette-tertiary)",
            Color.Error => "var(--mud-palette-error)",
            Color.Warning => "var(--mud-palette-warning)",
            Color.Info => "var(--mud-palette-info)",
            _ => "var(--mud-palette-action-default-hover)"
        };
    }

    protected override void OnParametersSet()
    {
        _presentation = CalendarItemDisplayMapper.BuildCardPresentation(
            Item,
            ItemType,
            IsMonthGridView,
            IconOnly,
            TagColors);
    }

    private void ToggleExpand()
    {
        IsExpanded = !IsExpanded;
    }

    private void ExpandClick()
    {
        ToggleExpand();
    }
}
