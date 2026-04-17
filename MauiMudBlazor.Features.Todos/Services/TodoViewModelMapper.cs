using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Models;

namespace MauiMudBlazor.Features.Todos.Services;

/// <summary>
/// Maps TodoTask entities to TodoRowViewModel presentation models.
/// </summary>
public static class TodoViewModelMapper
{
    public static TodoRowViewModel MapToViewModel(TodoTask entity)
    {
        return new TodoRowViewModel
        {
            Id = entity.Id,
            TaskName = entity.TaskName,
            Priority = entity.Priority,
            IsDone = entity.IsDone,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc,
            DeadlineUtc = entity.DeadlineUtc,
            Tags = entity.TodoTaskTags.OrderBy(t => t.Tag).Select(t => t.Tag).ToList()
        };
    }

    public static bool IsArchived(TodoRowViewModel todo)
    {
        if (!todo.IsDone) return false;
        if (!todo.UpdatedAtUtc.HasValue) return false;

        var daysSinceCompletion = (DateTime.UtcNow - todo.UpdatedAtUtc.Value).TotalDays;
        return daysSinceCompletion > 7;
    }
}
