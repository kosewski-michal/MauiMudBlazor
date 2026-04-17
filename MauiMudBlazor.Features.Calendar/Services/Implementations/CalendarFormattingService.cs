using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public static class CalendarFormattingService
{
    public static string? GetWeekendBackgroundColor(DateTime date, bool isDarkMode)
    {
        var dayOfWeek = date.DayOfWeek;

        return dayOfWeek switch
        {
            DayOfWeek.Saturday => isDarkMode ? "#232033" : "#FFF3E0",
            DayOfWeek.Sunday => isDarkMode ? "#332025" : "#FFEBEE",
            _ => null
        };
    }

    public static string? GetRelativeDayLabel(DateTime date, string todayLabel)
    {
        var today = DateTime.Today;
        var selectedDate = date.Date;
        var daysDiff = (selectedDate - today).Days;

        return daysDiff switch
        {
            0 => todayLabel,
            1 => AppLabels.CalendarTomorrow,
            2 => AppLabels.CalendarDayAfterTomorrow,
            > 2 and <= 7 => string.Format(AppLabels.CalendarInDays, daysDiff),
            _ => null
        };
    }

    public static List<string> OrderedTagLabels<T>(T entity, Func<T, IEnumerable<string>> tagSelector,
        ITagColorService? tagColorService = null)
    {
        var tags = tagSelector(entity).ToList();

        if (tags.Count == 0)
            return [];

        if (tagColorService == null) return tags.OrderBy(t => t, StringComparer.OrdinalIgnoreCase).ToList();

        var userOrder = tagColorService.GetOrderedTags();
        return tags.OrderBy(t =>
        {
            var index = userOrder.IndexOf(t);
            return index >= 0 ? index : int.MaxValue;
        }).ThenBy(t => t, StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static List<string> OrderedTagLabels(CalendarEvent ev, ITagColorService? tagColorService = null)
    {
        return OrderedTagLabels(ev, e => e.CalendarEventTags.Select(t => t.Tag), tagColorService);
    }

    public static List<string> OrderedTagLabels(Note note, ITagColorService? tagColorService = null)
    {
        return OrderedTagLabels(note, n => n.NoteTags.Select(t => t.Tag), tagColorService);
    }

    public static List<string> OrderedTagLabels(TodoTask task, ITagColorService? tagColorService = null)
    {
        return OrderedTagLabels(task, t => t.TodoTaskTags.Select(todoTaskTag => todoTaskTag.Tag),
            tagColorService);
    }

    public static string FormatTime(DateTime startsAtUtc)
    {
        var local = startsAtUtc.ToLocalTime();
        return local.ToString("HH:mm");
    }

    //public static string EventTitleLine(CalendarEvent ev)
    //{
    //    return ev.IsAllDay ? ev.Title : $"{ev.Title} ({FormatTime(ev.StartsAtUtc)})";
    //}

    public static Color PriorityColor(TodoPriority p)
    {
        return p switch
        {
            TodoPriority.High => Color.Error,
            TodoPriority.Medium => Color.Warning,
            TodoPriority.Low => Color.Info,
            _ => Color.Default
        };
    }

    //public static string PriorityLabel(TodoPriority p)
    //{
    //    return p switch
    //    {
    //        TodoPriority.High => "high priority",
    //        TodoPriority.Medium => "medium priority",
    //        TodoPriority.Low => "low priority",
    //        _ => string.Empty
    //    };
    //}
}
