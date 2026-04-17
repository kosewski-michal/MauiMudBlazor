using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Todos.Components.Filtering;

public partial class TodoFilter
{
    [Parameter] public string SearchPlaceholder { get; set; } = AppLabels.TodoSearchPlaceholder;
    [Parameter] public string FilterLabel { get; set; } = AppLabels.TodoFilterByTags;
    [Parameter] public string ClearLabel { get; set; } = AppLabels.TodoClearFilter;
    [Parameter] public bool ShowManualOrder { get; set; }
    [Parameter] public bool ShowCreatedAtSort { get; set; } = true;
    [Parameter] public string SearchString { get; set; } = string.Empty;
    [Parameter] public TodoSortField SortField { get; set; }
    [Parameter] public bool SortDescending { get; set; } = true;
    [Parameter] public HashSet<string> FilterTags { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    [Parameter] public EventCallback<string> SearchStringChanged { get; set; }
    [Parameter] public EventCallback<TodoSortField> SortFieldChanged { get; set; }
    [Parameter] public EventCallback<bool> SortDescendingChanged { get; set; }
    [Parameter] public EventCallback<List<string>> OnFilterTagsChanged { get; set; }
    [Parameter] public EventCallback OnClearTagFilter { get; set; }

    private async Task HandleSortFieldChanged(TodoSortField value)
    {
        SortField = value;
        await SortFieldChanged.InvokeAsync(value);
    }

    private async Task HandleSortDescendingChanged(bool value)
    {
        SortDescending = value;
        await SortDescendingChanged.InvokeAsync(value);
    }
}
