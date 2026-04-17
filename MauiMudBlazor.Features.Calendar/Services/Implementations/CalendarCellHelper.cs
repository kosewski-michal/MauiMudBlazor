using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Shared.Services;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public static class CalendarCellHelper
{
    public static CellData GetCellData(
        DateTime cell,
        DateTime monthAnchor,
        DateTime? selectedDate,
        CalendarDataModel calendarData)
    {
        var inMonth = cell.Month == monthAnchor.Month && cell.Year == monthAnchor.Year;
        var isSelected = selectedDate?.Date == cell.Date;
        var isToday = cell.Date == DateTime.Today;
        var key = DateOnly.FromDateTime(cell);

        return new CellData(
            inMonth,
            isSelected,
            isToday,
            key,
            calendarData.EventsByDay.GetValueOrDefault(key) ?? [],
            calendarData.NotesByDay.GetValueOrDefault(key) ?? [],
            calendarData.TodosByDay.GetValueOrDefault(key) ?? []
        );
    }

    public static string GetDayNumberStyle(bool isSelected, bool isToday, bool inMonth, bool isDarkMode)
    {
        if (isSelected)
            return "color: white; font-weight: bold;";
        if (isToday)
            return isDarkMode ? "color: white; font-weight: bold;" : "color: #BD93F9; font-weight: bold;";
        if (!inMonth)
            return "opacity: 0.7;";
        return "";
    }

    public static string GetBaseCellStyle(DateTime cell, bool inMonth, bool isSelected, bool isToday, bool isDarkMode)
    {
        var styles = new List<string>();

        var bgColor = CalendarFormattingService.GetWeekendBackgroundColor(cell, isDarkMode);
        if (bgColor != null)
            styles.Add($"background-color: {bgColor};");

        if (isSelected)
        {
            styles.Add("background-color: #6272A4;");
            styles.Add("border: none;");
        }
        else if (isToday)
        {
            styles.Add("border: 2px solid #BD93F9;");
        }
        else
        {
            styles.Add("border: 1px solid #999999;");
            if (isDarkMode) styles.Add("box-shadow: 0 0 4px rgba(255, 255, 255, 0.2);");
        }

        if (!inMonth)
            styles.Add("opacity: 0.5;");

        return string.Join(" ", styles);
    }

    public static string GetIndicatorColor(CellData cellData, int index, ITagColorService tagColorService)
    {
        var indicatorIndex = 0;
        string? tag = null;

        foreach (var ev in cellData.DayEvents)
        {
            if (indicatorIndex == index)
            {
                tag = ev.CalendarEventTags.FirstOrDefault()?.Tag;
                break;
            }
            indicatorIndex++;
        }

        if (tag == null)
        {
            foreach (var note in cellData.DayNotes)
            {
                if (indicatorIndex == index)
                {
                    tag = note.NoteTags.FirstOrDefault()?.Tag;
                    break;
                }
                indicatorIndex++;
            }
        }

        if (tag == null)
        {
            foreach (var td in cellData.DayTodos)
            {
                if (indicatorIndex == index)
                {
                    tag = td.TodoTaskTags.FirstOrDefault()?.Tag;
                    break;
                }
                indicatorIndex++;
            }
        }

        if (string.IsNullOrEmpty(tag))
            return "#ccc";

        var hexColor = tagColorService.GetHexForTag(tag);
        return string.IsNullOrEmpty(hexColor) ? "var(--mud-palette-primary)" : hexColor;
    }
}

public record CellData(
    bool InMonth,
    bool IsSelected,
    bool IsToday,
    DateOnly Key,
    List<CalendarEvent> DayEvents,
    List<Note> DayNotes,
    List<TodoTask> DayTodos
)
{
    public int TotalIndicators => DayEvents.Count + DayNotes.Count + DayTodos.Count;
}
