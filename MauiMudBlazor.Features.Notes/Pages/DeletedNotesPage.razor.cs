using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Notes.Dialogs;
using MauiMudBlazor.Features.Notes.Models;
using MauiMudBlazor.Features.Notes.Services;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Notes.Pages;

public partial class DeletedNotesPage
{
    private readonly HashSet<Guid> _expandedNotes = [];

    private List<NoteItem> _deletedNotes = [];
    private bool _isLoading = true;
    [Inject] private INoteRepository NoteRepository { get; set; } = null!;
    [Inject] private ISnackbar SnackBar { get; set; } = null!;

    [Inject] private IDialogService DialogService { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        await LoadDeletedNotesAsync();
    }

    private async Task LoadDeletedNotesAsync()
    {
        _isLoading = true;
        var entities = await NoteRepository.GetDeletedAsync();
        _deletedNotes = entities.Select(NoteItemMapper.MapFrom).ToList();
        _isLoading = false;
    }

    private bool IsNoteExpanded(Guid id)
    {
        return _expandedNotes.Contains(id);
    }

    private void ToggleNoteExpanded(Guid id)
    {
        if (!_expandedNotes.Remove(id))
            _expandedNotes.Add(id);
    }

    private async Task RestoreNoteAsync(NoteItem note)
    {
        await NoteRepository.RestoreAsync(note.Id);
        SnackBar.Add(AppLabels.NoteRestoredSuccess, Severity.Success);
        await LoadDeletedNotesAsync();
    }

    private async Task ConfirmPermanentlyDeleteNoteAsync(NoteItem note)
    {
        var result = await DialogService.ShowMessageBox(
            AppLabels.NotePermanentlyDeleteConfirm,
            AppLabels.NotePermanentlyDeleteConfirmMessage,
            AppLabels.ActionDelete,
            cancelText: AppLabels.Cancel);

        if (result == true)
        {
            await NoteRepository.PermanentlyDeleteAsync(note.Id);
            SnackBar.Add(AppLabels.NotePermanentlyDeletedSuccess, Severity.Success);
            await LoadDeletedNotesAsync();
        }
    }

    private async Task OpenNoteDialog(NoteItem note)
    {
        var parameters = new DialogParameters { ["NoteId"] = note.Id };
        var options = new DialogOptions { CloseOnEscapeKey = true };
        var dialog = await DialogService.ShowAsync<NoteDialog>(AppLabels.NoteDialogEditTitle, parameters, options);
        var result = await dialog.Result;

        if (result?.Data is true) await LoadDeletedNotesAsync();
    }
}
