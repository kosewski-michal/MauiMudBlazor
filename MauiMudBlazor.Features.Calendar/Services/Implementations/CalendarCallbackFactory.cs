using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

/// <summary>
/// Factory for creating calendar callback delegates.
/// </summary>
public static class CalendarCallbackFactory
{
    public static DayDetailsCallbacksModel CreateWeekViewCallbacks(
        ComponentBase owner,
        Func<DateTime, Task> addEvent,
        Func<CalendarEvent, Task> editEvent,
        Func<CalendarEvent, Task> deleteEvent,
        Func<CalendarEvent, Task>? moveEventUp = null,
        Func<CalendarEvent, Task>? moveEventDown = null)
    {
        return new DayDetailsCallbacksModel
        {
            AddEvent = EventCallback.Factory.Create<DateTime>(owner, addEvent),
            EditEvent = EventCallback.Factory.Create<CalendarEvent>(owner, editEvent),
            DeleteEvent = EventCallback.Factory.Create<CalendarEvent>(owner, deleteEvent),
            MoveEventUp = moveEventUp is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventUp),
            MoveEventDown = moveEventDown is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventDown)
        };
    }

    public static DayDetailsCallbacksModel CreateGridViewCallbacks(
        ComponentBase owner,
        Func<DateTime, Task> addEvent,
        Func<CalendarEvent, Task> editEvent,
        Func<CalendarEvent, Task> deleteEvent,
        Func<Note, Task> editNote,
        Func<TodoTask, Task> editTodo,
        Func<CalendarEvent, Task>? moveEventUp = null,
        Func<CalendarEvent, Task>? moveEventDown = null)
    {
        return new DayDetailsCallbacksModel
        {
            AddEvent = EventCallback.Factory.Create<DateTime>(owner, addEvent),
            EditEvent = EventCallback.Factory.Create<CalendarEvent>(owner, editEvent),
            DeleteEvent = EventCallback.Factory.Create<CalendarEvent>(owner, deleteEvent),
            EditNote = EventCallback.Factory.Create<Note>(owner, editNote),
            EditTodo = EventCallback.Factory.Create<TodoTask>(owner, editTodo),
            MoveEventUp = moveEventUp is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventUp),
            MoveEventDown = moveEventDown is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventDown)
        };
    }

    public static DayDetailsCallbacksModel CreateDayDetailsCallbacks(
        ComponentBase owner,
        Action onClose,
        Func<DateTime, Task> addEvent,
        Func<CalendarEvent, Task> editEvent,
        Func<CalendarEvent, Task> deleteEvent,
        Func<Note, Task> editNote,
        Func<TodoTask, Task> editTodo,
        Func<DateTime, Task> onDayChanged,
        Func<CalendarEvent, Task>? moveEventUp = null,
        Func<CalendarEvent, Task>? moveEventDown = null)
    {
        return new DayDetailsCallbacksModel
        {
            OnClose = EventCallback.Factory.Create(owner, onClose),
            AddEvent = EventCallback.Factory.Create<DateTime>(owner, addEvent),
            EditEvent = EventCallback.Factory.Create<CalendarEvent>(owner, editEvent),
            DeleteEvent = EventCallback.Factory.Create<CalendarEvent>(owner, deleteEvent),
            EditNote = EventCallback.Factory.Create<Note>(owner, editNote),
            EditTodo = EventCallback.Factory.Create<TodoTask>(owner, editTodo),
            OnDayChanged = EventCallback.Factory.Create<DateTime>(owner, onDayChanged),
            MoveEventUp = moveEventUp is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventUp),
            MoveEventDown = moveEventDown is null
                ? default
                : EventCallback.Factory.Create<CalendarEvent>(owner, moveEventDown)
        };
    }
}
