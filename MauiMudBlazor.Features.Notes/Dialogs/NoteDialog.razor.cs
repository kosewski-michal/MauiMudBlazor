using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Notes.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Components.Tags;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Notes.Dialogs;

public partial class NoteDialog
{
    private readonly NoteDialogViewModel _viewModel = new();
    private MudForm _form = null!;
    private TagComposer _tagComposer = null!;
    [Inject] private INoteService NoteService { get; set; } = null!;
    [Inject] private ISnackbar SnackBar { get; set; } = null!;


    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    [Parameter] public Note? EditingNote { get; set; }
    [Parameter] public Guid? NoteId { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (EditingNote is not null)
        {
            _viewModel.MapFrom(EditingNote);
        }
        else if (NoteId.HasValue)
        {
            var note = await NoteService.GetNoteByIdAsync(NoteId.Value);
            _viewModel.MapFrom(note);
        }
        else
        {
            _viewModel.MapFrom(null);
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await _form.Validate();
    }

    private void OnFieldChanged()
    {
        StateHasChanged();
    }

    private async Task SubmitAsync()
    {
        await _form.Validate();
        if (!_form.IsValid || _viewModel.IsDisabled)
            return;

        // Commit pending custom tag before saving
        await _tagComposer.CommitPendingCustomTagAsync();
        StateHasChanged();

        var success = await NoteService.SaveNoteAsync(_viewModel);

        if (success)
        {
            SnackBar.Add(_viewModel.EditingNoteId.HasValue ? AppLabels.NoteUpdatedSuccess : AppLabels.NoteAddedSuccess,
                Severity.Success);
            MudDialog.Close(DialogResult.Ok(true));
        }
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }
}
