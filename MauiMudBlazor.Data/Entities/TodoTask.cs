using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class TodoTask
{
    public Guid Id { get; set; }

    [MaxLength(200)] public string TaskName { get; set; } = string.Empty;

    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    public bool IsDone { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    /// <summary>Deadline in UTC (calendar day chosen in UI is converted from local date).</summary>
    public DateTime? DeadlineUtc { get; set; }

    public ICollection<TodoTaskTag> TodoTaskTags { get; set; } = new List<TodoTaskTag>();
}
