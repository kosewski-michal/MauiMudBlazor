using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Dialogs;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Todos.Services;

public sealed class MicroHabitDialogService(
    IDialogService dialogService,
    IMicroHabitRepository repository,
    IAudioService audioService) : IMicroHabitDialogService
{
    public async Task<bool> OpenEditorAsync(Guid? habitId)
    {
        var parameters = new DialogParameters();
        if (habitId.HasValue)
        {
            var habit = await repository.GetByIdAsync(habitId.Value);
            parameters.Add(nameof(MicroHabitDialog.EditingHabit), habit);
        }

        var options = new DialogOptions { FullScreen = true, CloseButton = false };
        var title = habitId.HasValue ? AppLabels.MicroHabitEdit : AppLabels.MicroHabitNew;

        var dialog = await dialogService.ShowAsync<MicroHabitDialog>(title, parameters, options);
        var result = await dialog.Result;

        return result is not null && !result.Canceled;
    }

    public async Task<bool> ConfirmDeleteAsync(Guid habitId, string taskName)
    {
        var confirm = await dialogService.ShowMessageBox(
            AppLabels.MicroHabitDeleteConfirm,
            AppLabels.TodoDeleteConfirmMessage,
            AppLabels.ActionDelete,
            cancelText: AppLabels.ActionCancel);

        if (confirm == true)
        {
            await repository.DeleteAsync(habitId);
            await audioService.PlayThudSoundAsync();
            return true;
        }

        return false;
    }
}
