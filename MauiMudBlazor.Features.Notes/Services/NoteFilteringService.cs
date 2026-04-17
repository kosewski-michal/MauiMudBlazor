using MauiMudBlazor.Features.Notes.Models;

namespace MauiMudBlazor.Features.Notes.Services;

public class NoteFilteringService : INoteFilteringService
{
    public IEnumerable<NoteItem> Filter(IEnumerable<NoteItem> items, HashSet<string> filterTags, string searchText)
    {
        var filtered = items;

        // Apply tag filter
        if (filterTags.Count > 0) filtered = filtered.Where(n => n.Tags.Any(filterTags.Contains));

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(searchText))
            filtered = filtered.Where(n =>
                (!string.IsNullOrEmpty(n.Title) && n.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(n.Text) && n.Text.Contains(searchText, StringComparison.OrdinalIgnoreCase)));

        return filtered;
    }
}
