using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public sealed class MicroHabitLocalDayCompletion
{
    public required MicroHabit Habit { get; init; }

    public required DateTime CompletedAtUtc { get; init; }
}
