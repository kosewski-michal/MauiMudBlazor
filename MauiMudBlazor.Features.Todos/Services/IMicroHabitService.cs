using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Dialogs;

namespace MauiMudBlazor.Features.Todos.Services;

public interface IMicroHabitService
{
    Task<bool> SaveAsync(MicroHabitDialogViewModel vm);
}
