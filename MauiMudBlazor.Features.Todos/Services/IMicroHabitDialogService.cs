namespace MauiMudBlazor.Features.Todos.Services;

public interface IMicroHabitDialogService
{
    Task<bool> OpenEditorAsync(Guid? habitId);

    Task<bool> ConfirmDeleteAsync(Guid habitId, string taskName);
}
