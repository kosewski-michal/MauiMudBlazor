using MauiMudBlazor.Features.Todos.Models;

namespace MauiMudBlazor.Features.Todos.Services;

public sealed class MicroHabitFilteringService : IMicroHabitFilteringService
{
    public IEnumerable<MicroHabitRowViewModel> FilterAndSort(
        IEnumerable<MicroHabitRowViewModel> items,
        TodoSortField sortField,
        bool sortDescending,
        HashSet<string> filterTags)
    {
        var filtered = items.Where(item => MatchesTagFilter(item, filterTags));
        return SortRows(filtered, sortField, sortDescending);
    }

    public bool MatchesTagFilter(MicroHabitRowViewModel item, HashSet<string> filterTags) =>
        filterTags.Count == 0 || item.Tags.Any(filterTags.Contains);

    private static IEnumerable<MicroHabitRowViewModel> SortRows(
        IEnumerable<MicroHabitRowViewModel> items,
        TodoSortField sortField,
        bool sortDescending)
    {
        return sortField switch
        {
            TodoSortField.ManualOrder => sortDescending
                ? items.OrderByDescending(r => r.Order)
                : items.OrderBy(r => r.Order),
            TodoSortField.CreatedAt => sortDescending
                ? items.OrderByDescending(r => r.CreatedAtUtc)
                : items.OrderBy(r => r.CreatedAtUtc),
            TodoSortField.Priority => sortDescending
                ? items.OrderByDescending(r => (int)r.Priority)
                : items.OrderBy(r => (int)r.Priority),
            TodoSortField.Deadline => sortDescending
                ? items.OrderByDescending(r => r.NextDueUtc ?? DateTime.MinValue)
                : items.OrderBy(r => r.NextDueUtc ?? DateTime.MaxValue),
            _ => items
        };
    }
}
