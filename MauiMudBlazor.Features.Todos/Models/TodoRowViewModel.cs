using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Todos.Models;

public enum TodoDeadlineStatus
{
    None,
    Overdue,
    Today,
    Tomorrow
}

public sealed class TodoRowViewModel
{
    public Guid Id { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public TodoPriority Priority { get; set; }
    public bool IsDone { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public DateTime? DeadlineUtc { get; set; }
    public List<string> Tags { get; set; } = [];

    public DateTime CreatedAtLocal => CreatedAtUtc.ToLocalTime();

    // 🔥 POPRAWKA
    public bool IsOverdue =>
        DeadlineUtc.HasValue &&
        !IsDone &&
        DeadlineUtc.Value < DateTime.UtcNow;

    public TodoDeadlineStatus DeadlineStatus
    {
        get
        {
            if (IsDone || !DeadlineUtc.HasValue)
                return TodoDeadlineStatus.None;

            var local = DeadlineUtc.Value.ToLocalTime().Date;
            var today = DateTime.Now.Date;

            if (local < today)
                return TodoDeadlineStatus.Overdue;

            if (local == today)
                return TodoDeadlineStatus.Today;

            if (local == today.AddDays(1))
                return TodoDeadlineStatus.Tomorrow;

            return TodoDeadlineStatus.None;
        }
    }
}
