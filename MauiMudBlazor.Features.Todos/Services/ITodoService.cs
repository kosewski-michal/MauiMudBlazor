using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Dialogs;

namespace MauiMudBlazor.Features.Todos.Services;

public interface ITodoService
{
    Task<bool> SaveTodoAsync(TodoDialogViewModel viewModel);
    Task<TodoTask?> GetTodoByIdAsync(Guid id);
}
