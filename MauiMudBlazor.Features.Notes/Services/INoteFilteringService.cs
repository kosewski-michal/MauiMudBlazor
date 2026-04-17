using MauiMudBlazor.Features.Notes.Models;

namespace MauiMudBlazor.Features.Notes.Services;

public interface INoteFilteringService
{
    IEnumerable<NoteItem> Filter(IEnumerable<NoteItem> items, HashSet<string> filterTags, string searchText);
}
