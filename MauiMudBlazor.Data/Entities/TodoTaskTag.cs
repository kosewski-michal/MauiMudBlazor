using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class TodoTaskTag
{
    public Guid Id { get; set; }

    public Guid TodoTaskId { get; set; }

    public TodoTask TodoTask { get; set; } = null!;

    [MaxLength(200)] public string Tag { get; set; } = string.Empty;
}
