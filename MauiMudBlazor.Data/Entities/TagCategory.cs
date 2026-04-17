using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class TagCategory
{
    public int Id { get; set; }

    [MaxLength(200)]
    [Required]
    public string Name { get; set; } = string.Empty;

    [MaxLength(7)]
    [Required]
    public string Color { get; set; } = "#808080";
}
