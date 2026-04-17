using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Notes.Dialogs;

public class NoteDialogViewModel
{
    public Guid? EditingNoteId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = [];

    public bool IsDisabled => string.IsNullOrWhiteSpace(Body);

    public void MapFrom(Note? note)
    {
        if (note is not null)
        {
            EditingNoteId = note.Id;
            Title = note.Title ?? string.Empty;
            Body = note.Body;
            Tags = note.NoteTags.Select(t => t.Tag).OrderBy(t => t).ToList();
        }
        else
        {
            Reset();
        }
    }

    private void Reset()
    {
        EditingNoteId = null;
        Title = string.Empty;
        Body = string.Empty;
        Tags = [];
    }
}
