using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Dialogs;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Todos.Services;

public sealed class TodoDialogService : ITodoDialogService
{
    private readonly IDialogService _dialogService;
    private readonly ITodoRepository _todoRepository;
    private readonly IAudioService _audioService;

    public TodoDialogService(
        IDialogService dialogService,
        ITodoRepository todoRepository,
        IAudioService audioService)
    {
        _dialogService = dialogService;
        _todoRepository = todoRepository;
        _audioService = audioService;
    }

    public async Task<bool> OpenTodoEditorAsync(Guid? todoId)
    {
        var parameters = new DialogParameters();
        if (todoId.HasValue)
        {
            var todo = await _todoRepository.GetByIdAsync(todoId.Value);
            parameters.Add(nameof(TodoDialog.EditingTodo), todo);
        }

        var options = new DialogOptions { FullScreen = true, CloseButton = false };
        var title = todoId.HasValue ? "Edytuj zadanie" : "Nowe zadanie";

        var dialog = await _dialogService.ShowAsync<TodoDialog>(title, parameters, options);
        var result = await dialog.Result;

        return result is not null && !result.Canceled;
    }

    public async Task<bool> ConfirmDeleteTodoAsync(Guid todoId, string taskName)
    {
        var confirm = await _dialogService.ShowMessageBox(
            AppLabels.TodoDeleteConfirm,
            AppLabels.TodoDeleteConfirmMessage,
            AppLabels.ActionDelete,
            cancelText: AppLabels.ActionCancel);

        if (confirm == true)
        {
            await _todoRepository.DeleteAsync(todoId);
            await _audioService.PlayThudSoundAsync();
            return true;
        }

        return false;
    }
}
