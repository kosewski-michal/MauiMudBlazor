using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Pages;

public partial class UpcomingEventsPage
{
    private const double SwipeThreshold = 100;
    private CalendarDataModel _calendarData = new();

    private DateTime? _filterFromDate = DateTime.Today;
    private DateTime? _filterToDate = DateTime.Today.AddMonths(1);
    private bool _showRecurring;

    // Swipe gesture support
    private double _touchStartX;

    // Animation support
    private string _slideAnimationClass = string.Empty;
    [Inject] private ICalendarEventRepository CalendarEventRepository { get; set; } = null!;
    [Inject] private ICalendarEventService CalendarEventService { get; set; } = null!;
    [Inject] private ICalendarDialogService CalendarDialogService { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;


    private int TotalEvents => _calendarData.EventsByDay.Values.Sum(events => events.Count);

    protected override async Task OnInitializedAsync()
    {
        await LoadEventsAsync();
    }

    private async Task LoadEventsAsync()
    {
        if (_showRecurring)
        {
            _filterFromDate = DateTime.Today;
            _filterToDate = DateTime.Today.AddYears(1);
        }

        if (_filterFromDate == null || _filterToDate == null)
            return;

        var fromUtc = _filterFromDate.Value.ToUniversalTime();
        var toUtc = _filterToDate.Value.ToUniversalTime();

        var events = await CalendarEventRepository.GetEventsInRangeAsync(fromUtc, toUtc, _showRecurring);

        _calendarData.EventsByDay = GroupByLocalDay(events, e => e.StartsAtUtc);
    }

    private static Dictionary<DateOnly, List<T>> GroupByLocalDay<T>(IEnumerable<T> items,
        Func<T, DateTime> dateSelector)
    {
        return items
            .GroupBy(item => DateOnly.FromDateTime(dateSelector(item).ToLocalTime().Date))
            .ToDictionary(g => g.Key, g => g.ToList());
    }

    private async Task HandleDateFilterChanged()
    {
        await LoadEventsAsync();
    }

    private async Task OpenEventDialogAsync(DateTime? dayLocal = null, CalendarEvent? eventToEdit = null)
    {
        var ok = eventToEdit is not null
            ? await CalendarDialogService.OpenEventEditorAsync(eventToEdit)
            : await CalendarDialogService.OpenNewEventAsync(dayLocal ?? DateTime.Today);

        if (ok)
            await LoadEventsAsync();
    }

    private async Task ConfirmDeleteEventAsync(CalendarEvent ev)
    {
        var confirm = await DialogService.ShowMessageBox(
            AppLabels.ActionDelete,
            AppLabels.MessageConfirmDeleteEvent,
            AppLabels.ActionDelete,
            cancelText: AppLabels.ActionCancel);

        if (confirm == true)
        {
            await CalendarEventService.DeleteEventAsync(ev.Id);
            await LoadEventsAsync();
        }
    }

    private void ToggleShowRecurring()
    {
        _showRecurring = !_showRecurring;
        _ = LoadEventsAsync();
    }

    private async Task PreviousRange()
    {
        _slideAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (_filterFromDate.HasValue && _filterToDate.HasValue)
        {
            var range = _filterToDate.Value - _filterFromDate.Value;
            _filterFromDate = _filterFromDate.Value.AddDays(-range.TotalDays);
            _filterToDate = _filterToDate.Value.AddDays(-range.TotalDays);
            await LoadEventsAsync();
        }

        _slideAnimationClass = "fade-animation";
        StateHasChanged();
    }

    private async Task NextRange()
    {
        _slideAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (_filterFromDate.HasValue && _filterToDate.HasValue)
        {
            var range = _filterToDate.Value - _filterFromDate.Value;
            _filterFromDate = _filterFromDate.Value.AddDays(range.TotalDays);
            _filterToDate = _filterToDate.Value.AddDays(range.TotalDays);
            await LoadEventsAsync();
        }

        _slideAnimationClass = "fade-animation";
        StateHasChanged();
    }

    private void OnTouchStart(TouchEventArgs e)
    {
        _touchStartX = e.Touches[0].ClientX;
    }

    private async Task OnTouchEnd(TouchEventArgs e)
    {
        var touchEndX = e.ChangedTouches[0].ClientX;
        var diff = touchEndX - _touchStartX;

        if (Math.Abs(diff) > SwipeThreshold)
        {
            if (diff > 0)
                await PreviousRange();
            else
                await NextRange();
        }
    }

    private DayDetailsViewModel GetDayDetailsModel(DateOnly day) => new()
    {
        SelectedDay = day.ToDateTime(TimeOnly.MinValue),
        ShowCloseButton = false,
        ShowEventsLabel = false,
        EnableSwipeNavigation = false,
        CalendarData = _calendarData
    };

    private DayDetailsCallbacksModel GetCallbacks() => new()
    {
        AddEvent = EventCallback.Factory.Create<DateTime>(this, d => OpenEventDialogAsync(d)),
        EditEvent = EventCallback.Factory.Create<CalendarEvent>(this, ev => OpenEventDialogAsync(eventToEdit: ev)),
        DeleteEvent = EventCallback.Factory.Create<CalendarEvent>(this, ConfirmDeleteEventAsync)
    };
}
