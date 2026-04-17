namespace MauiMudBlazor.Features.Todos.Services;

public interface ITodoDialogService
{
    Task<bool> OpenTodoEditorAsync(Guid? todoId);
    Task<bool> ConfirmDeleteTodoAsync(Guid todoId, string taskName);
}
