using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Todos.Dialogs;

public sealed class MicroHabitDialogViewModel
{
    public Guid? EditingId { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;
    public bool IsDone { get; set; }
    public int RenewalIntervalDays { get; set; } = 1;
    public TimeSpan? TimeWindowStart { get; set; }
    public TimeSpan? TimeWindowEnd { get; set; }
    public List<string> Tags { get; set; } = [];

    public bool IsDisabled => string.IsNullOrWhiteSpace(TaskName) || RenewalIntervalDays < 1;

    public void MapFrom(MicroHabit? editing)
    {
        if (editing is not null)
        {
            EditingId = editing.Id;
            TaskName = editing.TaskName;
            Priority = editing.Priority;
            IsDone = editing.IsDone;
            RenewalIntervalDays = Math.Max(1, editing.RenewalIntervalDays);
            TimeWindowStart = editing.TimeWindowStart;
            TimeWindowEnd = editing.TimeWindowEnd;
            Tags = editing.MicroHabitTags.Select(t => t.Tag).OrderBy(t => t).ToList();
        }
        else
        {
            EditingId = null;
            TaskName = string.Empty;
            Priority = TodoPriority.Medium;
            IsDone = false;
            RenewalIntervalDays = 1;
            TimeWindowStart = null;
            TimeWindowEnd = null;
            Tags = [];
        }
    }
}
