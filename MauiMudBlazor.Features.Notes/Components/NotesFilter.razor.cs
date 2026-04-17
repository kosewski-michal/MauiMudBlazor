using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Notes.Components;

public partial class NotesFilter
{
    [Parameter] public HashSet<string> FilterTags { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    [Parameter] public string SearchText { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> SearchStringChanged { get; set; }
    [Parameter] public EventCallback<List<string>> OnFilterTagsChanged { get; set; }
    [Parameter] public EventCallback OnClearFilter { get; set; }
}
