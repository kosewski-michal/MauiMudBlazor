namespace MauiMudBlazor.Data.Entities;

public sealed class MicroHabitCompletion
{
    public Guid Id { get; set; }

    public Guid MicroHabitId { get; set; }

    public MicroHabit MicroHabit { get; set; } = null!;

    public DateTime CompletedAtUtc { get; set; }
}
