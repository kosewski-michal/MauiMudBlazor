using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Todos.Models;

public sealed class MicroHabitRowViewModel
{
    public Guid Id { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public TodoPriority Priority { get; set; }
    public bool IsDone { get; set; }
    public int Order { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public int RenewalIntervalDays { get; set; } = 1;
    public DateTime? LastCompletedAtUtc { get; set; }
    public TimeSpan? TimeWindowStart { get; set; }
    public TimeSpan? TimeWindowEnd { get; set; }
    public List<string> Tags { get; set; } = [];

    public DateTime? NextDueUtc =>
        IsDone && LastCompletedAtUtc.HasValue
            ? LastCompletedAtUtc.Value.AddDays(RenewalIntervalDays)
            : null;

    public bool IsRenewalDue =>
        IsDone && NextDueUtc.HasValue && NextDueUtc.Value <= DateTime.UtcNow;
}
