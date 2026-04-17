using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class NoteTag
{
    public Guid Id { get; set; }

    public Guid NoteId { get; set; }

    public Note Note { get; set; } = null!;

    [MaxLength(200)] public string Tag { get; set; } = string.Empty;
}
