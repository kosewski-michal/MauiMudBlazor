using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class MicroHabit
{
    public Guid Id { get; set; }

    [MaxLength(200)] public string TaskName { get; set; } = string.Empty;

    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    public bool IsDone { get; set; }

    /// <summary>Days after completion before the habit becomes pending again (min 1).</summary>
    public int RenewalIntervalDays { get; set; } = 1;

    public DateTime? LastCompletedAtUtc { get; set; }

    /// <summary>Optional local time-of-day window start.</summary>
    public TimeSpan? TimeWindowStart { get; set; }

    /// <summary>Optional local time-of-day window end.</summary>
    public TimeSpan? TimeWindowEnd { get; set; }

    public int Order { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<MicroHabitTag> MicroHabitTags { get; set; } = new List<MicroHabitTag>();

    public ICollection<MicroHabitCompletion> Completions { get; set; } = new List<MicroHabitCompletion>();
}
