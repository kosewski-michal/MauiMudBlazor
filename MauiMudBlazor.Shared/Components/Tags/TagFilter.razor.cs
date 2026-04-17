using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagFilter
{
    [Parameter] public HashSet<string> FilterTags { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    [Parameter] public EventCallback<List<string>> OnFilterTagsChanged { get; set; }
    [Parameter] public EventCallback OnClearFilter { get; set; }

    [Parameter] public string FilterLabel { get; set; } = AppLabels.ActionFilter;
    [Parameter] public string ClearLabel { get; set; } = AppLabels.ActionClear;

    private bool _expanded;

    private void ToggleExpanded() => _expanded = !_expanded;

    private void HandleFilterTagsChanged(List<string> tags)
    {
        OnFilterTagsChanged.InvokeAsync(tags);
    }

    private void ClearFilter()
    {
        OnClearFilter.InvokeAsync();
    }
}
