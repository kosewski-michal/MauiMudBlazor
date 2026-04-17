using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Notes.Dialogs;
using MauiMudBlazor.Features.Todos.Dialogs;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;

namespace MauiMudBlazor.Services;

public class GlobalDialogService : IGlobalDialogService
{
    private static readonly DialogOptions DialogOptions = new()
    {
        CloseOnEscapeKey = true,
        FullScreen = true,
        CloseButton = false
    };

    private readonly IDialogService _dialogService;
    private readonly ITodoRepository _todoRepository;

    public GlobalDialogService(IDialogService dialogService, ITodoRepository todoRepository)
    {
        _dialogService = dialogService;
        _todoRepository = todoRepository;
    }

    public async Task<bool> OpenTodoEditorAsync(Guid id)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo is null)
            return false;

        var parameters = new DialogParameters { [nameof(TodoDialog.EditingTodo)] = todo };
        var dialog = await _dialogService.ShowAsync<TodoDialog>("Edytuj zadanie", parameters, DialogOptions);
        var result = await dialog.Result;
        return result is { Canceled: false };
    }

    public async Task<bool> OpenNoteEditorAsync(Note note)
    {
        var parameters = new DialogParameters { [nameof(NoteDialog.EditingNote)] = note };
        var title = note.Id == Guid.Empty ? AppLabels.NoteDialogTitle : AppLabels.NoteDialogEditTitle;
        var dialog = await _dialogService.ShowAsync<NoteDialog>(title, parameters, DialogOptions);
        var result = await dialog.Result;
        return result is { Canceled: false };
    }
}
