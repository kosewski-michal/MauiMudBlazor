using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Shared.Components.Tags;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Todos.Dialogs;

public partial class TodoDialog
{
    private readonly TodoDialogViewModel _viewModel = new();
    private MudForm _form = null!;
    private TagComposer _tagComposer = null!;
    [Inject] private ITodoService TodoService { get; set; } = null!;
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public TodoTask? EditingTodo { get; set; }

    protected override void OnParametersSet()
    {
        _viewModel.MapFrom(EditingTodo);
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
            await _form.Validate();
    }

    private Task OnTaskNameChanged(string taskName)
    {
        _viewModel.TaskName = taskName;
        return InvokeAsync(StateHasChanged);
    }

    private async Task SubmitAsync()
    {
        await _form.Validate();
        if (!_form.IsValid || _viewModel.IsDisabled)
            return;

        // Commit pending custom tag before saving
        await _tagComposer.CommitPendingCustomTagAsync();

        var success = await TodoService.SaveTodoAsync(_viewModel);
        if (success)
            MudDialog.Close(DialogResult.Ok(true));
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }
}
