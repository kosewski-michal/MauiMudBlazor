using MauiMudBlazor.Features.Notes.Models;

namespace MauiMudBlazor.Features.Notes.Services;

public interface INoteDialogService
{
    Task<bool> OpenNoteEditorAsync(NoteItem? note);
    Task<bool> ConfirmDeleteNoteAsync(NoteItem note);
}
