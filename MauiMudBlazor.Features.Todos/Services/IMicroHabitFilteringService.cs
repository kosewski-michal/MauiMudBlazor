using MauiMudBlazor.Features.Todos.Models;

namespace MauiMudBlazor.Features.Todos.Services;

public interface IMicroHabitFilteringService
{
    IEnumerable<MicroHabitRowViewModel> FilterAndSort(
        IEnumerable<MicroHabitRowViewModel> items,
        TodoSortField sortField,
        bool sortDescending,
        HashSet<string> filterTags);

    bool MatchesTagFilter(MicroHabitRowViewModel item, HashSet<string> filterTags);
}
