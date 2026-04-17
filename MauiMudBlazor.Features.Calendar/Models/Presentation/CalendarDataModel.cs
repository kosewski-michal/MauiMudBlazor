using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public class CalendarDataModel
{
    public Dictionary<DateOnly, List<CalendarEvent>> EventsByDay { get; set; } = new();
    public Dictionary<DateOnly, List<Note>> NotesByDay { get; set; } = new();
    public Dictionary<DateOnly, List<TodoTask>> TodosByDay { get; set; } = new();
}
