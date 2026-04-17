using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Shared.Components.Tags;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Todos.Dialogs;

public partial class MicroHabitDialog
{
    private readonly MicroHabitDialogViewModel _viewModel = new();
    private MudForm _form = null!;
    private TagComposer _tagComposer = null!;

    [Inject] private IMicroHabitService MicroHabitService { get; set; } = null!;
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public MicroHabit? EditingHabit { get; set; }

    protected override void OnParametersSet() => _viewModel.MapFrom(EditingHabit);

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

        await _tagComposer.CommitPendingCustomTagAsync();

        if (await MicroHabitService.SaveAsync(_viewModel))
            MudDialog.Close(DialogResult.Ok(true));
    }

    private void Cancel() => MudDialog.Cancel();
}
