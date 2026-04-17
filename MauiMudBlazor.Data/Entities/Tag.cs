using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;



public sealed class Tag
{
    public int Id { get; set; }

    [MaxLength(200)][Required] public string Name { get; set; } = string.Empty;

    [MaxLength(7)][Required] public string Color { get; set; } = string.Empty;

    [MaxLength(200)][Required] public string Icon { get; set; } = string.Empty;

    public int Order { get; set; }

    [MaxLength(200)]
    public string? Category { get; set; }
}
