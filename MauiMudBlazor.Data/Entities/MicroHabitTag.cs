using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class MicroHabitTag
{
    public Guid Id { get; set; }

    public Guid MicroHabitId { get; set; }

    public MicroHabit MicroHabit { get; set; } = null!;

    [MaxLength(200)] public string Tag { get; set; } = string.Empty;
}
