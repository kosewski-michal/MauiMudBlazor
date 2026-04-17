using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Implementations;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Todos.Models;

public static class MicroHabitTableHelper
{
    public static string GetRowStyle(MicroHabitRowViewModel item, DarkModeService darkModeService)
    {
        if (!item.IsDone || !item.IsRenewalDue)
            return string.Empty;

        var isDark = darkModeService.IsDarkMode;
        return isDark
            ? "border-left:4px solid #81c784; background-color:rgba(129,199,132,0.15);"
            : "border-left:4px solid #388e3c; background-color:rgba(56,142,60,0.12);";
    }

    public static Color GetPriorityColor(MicroHabitRowViewModel item) =>
        item.Priority switch
        {
            TodoPriority.High => Color.Error,
            TodoPriority.Medium => Color.Warning,
            TodoPriority.Low => Color.Success,
            _ => Color.Default
        };

    public static string GetPriorityLabel(MicroHabitRowViewModel item) =>
        item.Priority switch
        {
            TodoPriority.High => AppLabels.TodoPriorityHigh,
            TodoPriority.Medium => AppLabels.TodoPriorityMedium,
            TodoPriority.Low => AppLabels.TodoPriorityLow,
            _ => string.Empty
        };
}
