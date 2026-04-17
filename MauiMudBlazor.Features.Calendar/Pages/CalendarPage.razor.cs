using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Calendar.Components.Controls;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Pages;

public partial class CalendarPage(
    ICalendarEventRepository calendarEventRepository,
    INoteRepository noteRepository,
    ITodoRepository todoRepository,
    ICalendarDialogService calendarDialogs,
    ICalendarEventService calendarEventService,
    IDialogService dialogService,
    IGlobalDialogService globalDialogService,
    ICalendarTitleService titleService)
{
    private string _slideAnimationClass = string.Empty;
    private bool _isHeaderControlsCollapsed;

    public DateTime MonthAnchor { get; private set; } = titleService.GetInitialMonthAnchor();
    public DateTime WeekAnchor { get; private set; } = titleService.GetInitialWeekAnchor();
    public bool IsWeeklyView { get; private set; }
    public bool IsMonthVerticalView { get; private set; }
    public DateTime? SelectedDay { get; private set; }

    private CalendarDataModel _calendarData = new();

    public bool ShowEvents { get; private set; } = true;
    public bool ShowNotes { get; private set; } = true;
    public bool ShowTodos { get; private set; } = true;

    private void ToggleHeaderControls()
    {
        _isHeaderControlsCollapsed = !_isHeaderControlsCollapsed;
        StateHasChanged();
    }

    protected override async Task OnInitializedAsync() => await ReloadAsync();

    public CalendarDataModel FilteredCalendarData => new()
    {
        EventsByDay = ShowEvents ? _calendarData.EventsByDay : [],
        NotesByDay = ShowNotes ? _calendarData.NotesByDay : [],
        TodosByDay = ShowTodos ? _calendarData.TodosByDay : []
    };

    private DateTime CurrentAnchor => IsWeeklyView ? WeekAnchor : MonthAnchor;

    #region Data Loading

    public async Task ReloadAsync()
    {
        var (y, m) = (CurrentAnchor.Year, CurrentAnchor.Month);

        var events = IsWeeklyView
            ? await calendarEventRepository.GetEventsInRangeAsync(
                DateTimeHelper.ToUtc(WeekAnchor.Date),
                DateTimeHelper.ToUtc(WeekAnchor.Date.AddDays(7)))
            : await calendarEventRepository.GetInLocalMonthAsync(y, m);
        var notes = await noteRepository.GetCreatedInLocalMonthAsync(y, m);
        var todos = await todoRepository.GetPendingWithDeadlineInLocalMonthAsync(y, m);

        _calendarData.EventsByDay = GroupByLocalDay(events, e => e.StartsAtUtc);
        _calendarData.NotesByDay = GroupByLocalDay(notes, n => n.CreatedAtUtc);
        _calendarData.TodosByDay = GroupByLocalDay(todos, t => t.DeadlineUtc ?? DateTime.MinValue);

        StateHasChanged();
    }

    private static Dictionary<DateOnly, List<T>> GroupByLocalDay<T>(IEnumerable<T> items, Func<T, DateTime> dateSelector)
        => items.GroupBy(item => DateOnly.FromDateTime(dateSelector(item).ToLocalTime().Date))
                .ToDictionary(g => g.Key, g => g.ToList());

    #endregion

    #region Navigation

    public Task PreviousMonthAsync() => UpdateAnchor(MonthAnchor.AddMonths(-1), false);
    public Task NextMonthAsync() => UpdateAnchor(MonthAnchor.AddMonths(1), false);
    public Task PreviousWeekAsync() => UpdateAnchor(WeekAnchor.AddDays(-7), true);
    public Task NextWeekAsync() => UpdateAnchor(WeekAnchor.AddDays(7), true);

    private async Task UpdateAnchor(DateTime newAnchor, bool isWeek)
    {
        _slideAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (isWeek) WeekAnchor = newAnchor;
        else MonthAnchor = newAnchor;
        await ReloadAsync();

        _slideAnimationClass = "fade-animation";
        StateHasChanged();
    }

    public async Task SetViewMode(bool isWeekly, bool isMonthVertical)
    {
        IsWeeklyView = isWeekly;
        IsMonthVerticalView = isMonthVertical;

        if (isWeekly) WeekAnchor = titleService.GetInitialWeekAnchor();
        else if (isMonthVertical) MonthAnchor = titleService.GetInitialMonthAnchor();

        await ReloadAsync();
    }

    public void HandleFilterChanged(CalendarFilter.FilterType filterType)
    {
        switch (filterType)
        {
            case CalendarFilter.FilterType.Events: ShowEvents = !ShowEvents; break;
            case CalendarFilter.FilterType.Notes: ShowNotes = !ShowNotes; break;
            case CalendarFilter.FilterType.Todos: ShowTodos = !ShowTodos; break;
        }
        StateHasChanged();
    }

    public void OnDaySelected(DateTime? selectedDay)
    {
        SelectedDay = selectedDay;
        StateHasChanged();
    }

    public Task OnMonthPickerChangedAsync(DateTime newMonth) => UpdateAnchor(newMonth, false);
    public Task OnMonthChanged(DateTime newMonth) => UpdateAnchor(newMonth, false);

    public Task OnDayChanged(DateTime newDay)
    {
        SelectedDay = newDay;
        StateHasChanged();
        return Task.CompletedTask;
    }

    public Task OnWeekChanged(DateTime newWeekAnchor) => UpdateAnchor(newWeekAnchor, true);

    #endregion

    #region Dialogs

    public async Task OpenEventDialogAsync(DateTime? dayLocal = null, CalendarEvent? eventToEdit = null)
    {
        var ok = eventToEdit is not null
            ? await calendarDialogs.OpenEventEditorAsync(eventToEdit)
            : await calendarDialogs.OpenNewEventAsync(dayLocal ?? DateTime.Today);

        if (ok) await ReloadAsync();
    }

    public async Task ConfirmDeleteEventAsync(CalendarEvent ev)
    {
        var confirm = await dialogService.ShowMessageBox(
            AppLabels.ActionDelete,
            AppLabels.MessageConfirmDeleteEvent,
            AppLabels.ActionDelete,
            cancelText: AppLabels.ActionCancel);

        if (confirm == true)
        {
            await calendarEventService.DeleteEventAsync(ev.Id);
            await ReloadAsync();
        }
    }

    public async Task MoveEventUpAsync(CalendarEvent ev)
    {
        var dayEvents = GetDayEvents(ev);
        var index = dayEvents.FindIndex(Matches(ev));
        if (index <= 0)
            return;

        (dayEvents[index - 1], dayEvents[index]) = (dayEvents[index], dayEvents[index - 1]);
        await calendarEventRepository.ApplyOrderAsync(dayEvents.Select(e => e.Id).ToList());
        await ReloadAsync();
    }

    public async Task MoveEventDownAsync(CalendarEvent ev)
    {
        var dayEvents = GetDayEvents(ev);
        var index = dayEvents.FindIndex(Matches(ev));
        if (index < 0 || index >= dayEvents.Count - 1)
            return;

        (dayEvents[index + 1], dayEvents[index]) = (dayEvents[index], dayEvents[index + 1]);
        await calendarEventRepository.ApplyOrderAsync(dayEvents.Select(e => e.Id).ToList());
        await ReloadAsync();
    }

    private static Predicate<CalendarEvent> Matches(CalendarEvent ev) =>
        e => e.Id == ev.Id && e.StartsAtUtc == ev.StartsAtUtc;

    private List<CalendarEvent> GetDayEvents(CalendarEvent ev)
    {
        foreach (var list in _calendarData.EventsByDay.Values)
        {
            if (list.Exists(Matches(ev)))
                return list.ToList();
        }

        foreach (var list in _calendarData.EventsByDay.Values)
        {
            if (list.Exists(e => e.Id == ev.Id))
                return list.ToList();
        }

        return [];
    }

    public async Task OpenNoteEditorDialogAsync(Note note)
    {
        if (await globalDialogService.OpenNoteEditorAsync(note))
            await ReloadAsync();
    }

    public async Task OpenTodoEditorDialogAsync(TodoTask todo)
    {
        if (await globalDialogService.OpenTodoEditorAsync(todo.Id))
            await ReloadAsync();
    }

    #endregion

    #region Title Helpers

    private string GetMonthTitle() => titleService.GetMonthTitle(MonthAnchor);
    private string GetWeekTitle() => titleService.GetWeekTitle(WeekAnchor);

    #endregion

    #region Callback Factories

    private DayDetailsViewModel GetDayDetailsModel() => SelectedDay.HasValue
        ? new DayDetailsViewModel
        {
            SelectedDay = SelectedDay.Value,
            // No close (X) button in this view
            ShowCloseButton = false,
            EnableSwipeNavigation = true,
            CalendarData = FilteredCalendarData
        }
        : new DayDetailsViewModel();

    private DayDetailsCallbacksModel GetWeekViewCallbacks() =>
        CalendarCallbackFactory.CreateWeekViewCallbacks(
            this,
            day => OpenEventDialogAsync(day),
            ev => OpenEventDialogAsync(eventToEdit: ev),
            ConfirmDeleteEventAsync,
            MoveEventUpAsync,
            MoveEventDownAsync);

    private DayDetailsCallbacksModel GetGridViewCallbacks() =>
        CalendarCallbackFactory.CreateGridViewCallbacks(
            this,
            cell => OpenEventDialogAsync(cell),
            ev => OpenEventDialogAsync(eventToEdit: ev),
            ConfirmDeleteEventAsync,
            OpenNoteEditorDialogAsync,
            OpenTodoEditorDialogAsync,
            MoveEventUpAsync,
            MoveEventDownAsync);

    private DayDetailsCallbacksModel GetDayDetailsCallbacks() =>
        CalendarCallbackFactory.CreateDayDetailsCallbacks(
            this,
            () => OnDaySelected(null),
            day => OpenEventDialogAsync(day),
            ev => OpenEventDialogAsync(eventToEdit: ev),
            ConfirmDeleteEventAsync,
            OpenNoteEditorDialogAsync,
            OpenTodoEditorDialogAsync,
            OnDayChanged,
            MoveEventUpAsync,
            MoveEventDownAsync);

    #endregion
}
