using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Notes.Dialogs;
using MauiMudBlazor.Features.Notes.Models;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Notes.Services;

public sealed class NoteDialogService : INoteDialogService
{
    private readonly IDialogService _dialogService;
    private readonly INoteRepository _noteRepository;

    public NoteDialogService(IDialogService dialogService, INoteRepository noteRepository)
    {
        _dialogService = dialogService;
        _noteRepository = noteRepository;
    }

    public async Task<bool> OpenNoteEditorAsync(NoteItem? note)
    {
        var parameters = new DialogParameters();
        if (note != null) parameters.Add(nameof(NoteDialog.NoteId), note.Id);

        var options = new DialogOptions { FullScreen = true, CloseButton = false };
        var title = note == null ? AppLabels.NoteDialogTitle : AppLabels.NoteDialogEditTitle;

        var dialog = await _dialogService.ShowAsync<NoteDialog>(title, parameters, options);
        var result = await dialog.Result;

        return result is { Canceled: false };
    }

    public async Task<bool> ConfirmDeleteNoteAsync(NoteItem note)
    {
        var confirm = await _dialogService.ShowMessageBox(
            AppLabels.NotesDeleteNote,
            AppLabels.MessageConfirmDeleteNote,
            AppLabels.ActionDelete,
            cancelText: AppLabels.DialogCancel);

        if (confirm == true)
        {
            await _noteRepository.DeleteAsync(note.Id);
            return true;
        }

        return false;
    }
}
