using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Todos.Dialogs;

public class TodoDialogViewModel
{
    public Guid? EditingTodoId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;
    public DateTime? Deadline { get; set; }
    public bool IsDone { get; set; }
    public List<string> Tags { get; set; } = [];

    public bool IsDisabled => string.IsNullOrWhiteSpace(TaskName);

    public void MapFrom(TodoTask? editingTodo)
    {
        if (editingTodo is not null)
        {
            EditingTodoId = editingTodo.Id;
            TaskName = editingTodo.TaskName;
            Priority = editingTodo.Priority;
            IsDone = editingTodo.IsDone;
            Deadline = editingTodo.DeadlineUtc?.ToLocalTime().Date;
            Tags = editingTodo.TodoTaskTags.Select(t => t.Tag).OrderBy(t => t).ToList();
        }
        else
        {
            EditingTodoId = null;
            TaskName = string.Empty;
            Priority = TodoPriority.Medium;
            IsDone = false;
            Deadline = null;
            Tags = [];
        }
    }
}
