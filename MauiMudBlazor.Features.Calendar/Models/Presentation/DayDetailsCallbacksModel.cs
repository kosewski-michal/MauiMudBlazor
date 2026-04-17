using MauiMudBlazor.Data.Entities;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

// TODO
public class DayDetailsCallbacksModel
{
    public EventCallback OnClose { get; set; }
    public EventCallback<DateTime> AddEvent { get; set; } = EventCallback<DateTime>.Empty;
    public EventCallback<CalendarEvent> EditEvent { get; set; }
    public EventCallback<CalendarEvent> DeleteEvent { get; set; }
    public EventCallback<CalendarEvent> MoveEventUp { get; set; }
    public EventCallback<CalendarEvent> MoveEventDown { get; set; }
    public EventCallback<Note> EditNote { get; set; }
    public EventCallback<TodoTask> EditTodo { get; set; }
    public EventCallback<DateTime> OnDayChanged { get; set; }
}
