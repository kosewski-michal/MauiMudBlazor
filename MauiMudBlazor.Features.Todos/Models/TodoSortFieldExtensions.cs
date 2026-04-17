using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Todos.Models;

public static class TodoSortFieldExtensions
{
    public static string ToLabel(this TodoSortField sortField)
    {
        return sortField switch
        {
            TodoSortField.ManualOrder => AppLabels.SortManualOrder,
            TodoSortField.CreatedAt => AppLabels.SortCreatedAt,
            TodoSortField.Priority => AppLabels.SortPriority,
            TodoSortField.Deadline => AppLabels.SortDeadline,
            _ => sortField.ToString()
        };
    }
}
