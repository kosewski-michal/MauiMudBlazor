using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class Note
{
    public Guid Id { get; set; }

    [MaxLength(200)] public string? Title { get; set; }

    [MaxLength(8000)] public string Body { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ModifiedAtUtc { get; set; }

    public bool IsRemoved { get; set; }

    public bool IsPinned { get; set; }

    public ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
}
