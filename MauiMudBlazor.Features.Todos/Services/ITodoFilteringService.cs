using MauiMudBlazor.Features.Todos.Models;

namespace MauiMudBlazor.Features.Todos.Services;

public interface ITodoFilteringService
{
    IEnumerable<TodoRowViewModel> FilterAndSort(IEnumerable<TodoRowViewModel> items, TodoSortField sortField,
        bool sortDescending, HashSet<string> filterTags);

    // ReSharper disable once UnusedMemberInSuper.Global
    bool MatchesTagFilter(TodoRowViewModel item, HashSet<string> filterTags);
}
