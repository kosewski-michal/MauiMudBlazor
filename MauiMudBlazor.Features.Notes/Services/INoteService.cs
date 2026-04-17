using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Notes.Dialogs;

namespace MauiMudBlazor.Features.Notes.Services;

public interface INoteService
{
    Task<Note?> GetNoteByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> SaveNoteAsync(NoteDialogViewModel viewModel);
}
