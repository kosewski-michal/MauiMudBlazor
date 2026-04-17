namespace MauiMudBlazor.Features.Notes.Models;

public class NoteItem
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string Text { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public bool WasEdited { get; set; }
    public bool IsPinned { get; set; }
}
