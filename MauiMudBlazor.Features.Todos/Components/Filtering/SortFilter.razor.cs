using MauiMudBlazor.Features.Todos.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Todos.Components.Filtering;

public partial class SortFilter
{
    [Parameter] public bool ShowManualOrder { get; set; }
    [Parameter] public bool ShowCreatedAtSort { get; set; } = true;
    [Parameter][EditorRequired] public TodoSortField SortField { get; set; } = TodoSortField.CreatedAt;
    [Parameter][EditorRequired] public EventCallback<TodoSortField> SortFieldChanged { get; set; }
    [Parameter][EditorRequired] public bool SortDescending { get; set; } = true;
    [Parameter][EditorRequired] public EventCallback<bool> SortDescendingChanged { get; set; }

    private string SortDirectionIcon =>
        SortDescending ? Icons.Material.Filled.ArrowDownward : Icons.Material.Filled.ArrowUpward;

    private void ToggleSortDirection()
    {
        SortDescending = !SortDescending;
        SortDescendingChanged.InvokeAsync(SortDescending);
    }

    private void SetSortField(TodoSortField value)
    {
        SortField = value;
        SortFieldChanged.InvokeAsync(value);
    }

    private void HandleChipClick(TodoSortField field)
    {
        if (SortField == field)
            // Active chip: toggle sort direction
            ToggleSortDirection();
        else
            // Non-active chip: change sort field
            SetSortField(field);
    }

    private Color GetChipColor(TodoSortField field)
    {
        if (SortField != field)
            return Color.Default;

        return field switch
        {
            TodoSortField.ManualOrder => Color.Success,
            TodoSortField.CreatedAt => Color.Info,
            TodoSortField.Priority => Color.Error,
            TodoSortField.Deadline => Color.Warning,
            _ => Color.Primary
        };
    }

    private Variant GetChipVariant(TodoSortField field)
    {
        return SortField == field ? Variant.Filled : Variant.Outlined;
    }
}
