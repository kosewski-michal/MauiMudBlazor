using MauiMudBlazor.Features.Todos.Models;

namespace MauiMudBlazor.Features.Todos.Services;

public class TodoFilteringService : ITodoFilteringService
{
    public IEnumerable<TodoRowViewModel> FilterAndSort(IEnumerable<TodoRowViewModel> items, TodoSortField sortField,
        bool sortDescending, HashSet<string> filterTags)
    {
        var filtered = items.Where(item => MatchesTagFilter(item, filterTags));
        return SortRows(filtered, sortField, sortDescending);
    }

    public bool MatchesTagFilter(TodoRowViewModel item, HashSet<string> filterTags)
    {
        return filterTags.Count == 0 || item.Tags.Any(filterTags.Contains);
    }

    private static IEnumerable<TodoRowViewModel> SortRows(IEnumerable<TodoRowViewModel> items, TodoSortField sortField,
        bool sortDescending)
    {
        return sortField switch
        {
            TodoSortField.CreatedAt => sortDescending
                ? items.OrderByDescending(r => r.CreatedAtUtc)
                : items.OrderBy(r => r.CreatedAtUtc),
            TodoSortField.Priority => sortDescending
                ? items.OrderByDescending(r => (int)r.Priority)
                : items.OrderBy(r => (int)r.Priority),
            TodoSortField.Deadline => sortDescending
                ? items.OrderByDescending(r => r.DeadlineUtc ?? DateTime.MinValue)
                : items.OrderBy(r => r.DeadlineUtc ?? DateTime.MaxValue),
            _ => items
        };
    }
}
