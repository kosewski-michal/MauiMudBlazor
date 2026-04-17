using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Implementations;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Todos.Models;

public static class TodoTableHelper
{
    public static string GetRowStyle(TodoRowViewModel item, DarkModeService darkModeService)
    {
        var status = item.DeadlineStatus;

        if (status == TodoDeadlineStatus.None)
            return string.Empty;

        var isDark = darkModeService.IsDarkMode;

        return status switch
        {
            TodoDeadlineStatus.Overdue => isDark
                ? "border-left:4px solid #ff6b6b; background-color:rgba(255,80,80,0.15);"
                : "border-left:4px solid #d32f2f; background-color:rgba(255,0,0,0.12);",

            TodoDeadlineStatus.Today => isDark
                ? "border-left:4px solid #ffb74d; background-color:rgba(255,183,77,0.15);"
                : "border-left:4px solid #f57c00; background-color:rgba(255,152,0,0.12);",

            TodoDeadlineStatus.Tomorrow => isDark
                ? "border-left:4px solid #fff176; background-color:rgba(255,241,118,0.12);"
                : "border-left:4px solid #fbc02d; background-color:rgba(255,235,59,0.12);",

            _ => string.Empty
        };
    }

    public static Color GetPriorityColor(TodoRowViewModel item)
    {
        return item.Priority switch
        {
            TodoPriority.High => Color.Error,
            TodoPriority.Medium => Color.Warning,
            TodoPriority.Low => Color.Success,
            _ => Color.Default
        };
    }

    public static string GetPriorityLabel(TodoRowViewModel item)
    {
        return item.Priority switch
        {
            TodoPriority.High => AppLabels.TodoPriorityHigh,
            TodoPriority.Medium => AppLabels.TodoPriorityMedium,
            TodoPriority.Low => AppLabels.TodoPriorityLow,
            _ => string.Empty
        };
    }

    public static string GetDeadlineDisplay(TodoRowViewModel item)
    {
        if (item.IsDone)
            return string.Empty;

        return item.DeadlineUtc?.ToLocalTime().ToString("dd.MM.yyyy") ?? "\u2014";
    }
}
