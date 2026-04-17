using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Globalization;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Pages;

public partial class DailyPlanPage
{
    private DailyPlanPageViewModel _viewModel = new();

    [Inject] private DailyPlanDataService DataService { get; set; } = null!;
    [Inject] private DailyPlanNavigationService NavigationService { get; set; } = null!;
    [Inject] private DailyPlanDialogService DialogService { get; set; } = null!;
    [Inject] private NavCenterTextService NavCenterTextService { get; set; } = null!;
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;

    private List<CalendarEvent> GetEventsForDate(DateTime date)
    {
        var dateOnly = DateOnly.FromDateTime(date);
        return _viewModel.CalendarData.EventsByDay.GetValueOrDefault(dateOnly, []);
    }

    private IEnumerable<DateTime> GetThreeDayDates() => _viewModel.GetThreeDayDates();

    protected override async Task OnInitializedAsync()
    {
        UpdateNavCenterText();
        await DataService.InitializeAsync(_viewModel);
        CalculateTimeRange();
    }

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender) UpdateNavCenterText();
    }

    private void CalculateTimeRange()
    {
        var minHour = DailyPlanPageViewModel.DefaultStartHour;
        var maxHour = DailyPlanPageViewModel.DefaultEndHour;

        var allEvents = GetThreeDayDates().SelectMany(GetEventsForDate);
        foreach (var evt in allEvents.Where(e => !e.IsAllDay))
        {
            var startLocal = evt.StartsAtUtc.ToLocalTime();
            var endLocal = evt.EndsAtUtc?.ToLocalTime() ?? startLocal.AddHours(1);

            var startHour = (int)startLocal.TimeOfDay.TotalMinutes / 60;
            if (startHour < minHour)
                minHour = startHour;

            var endHour = endLocal.Date > startLocal.Date
                ? DailyPlanPageViewModel.DefaultEndHour
                : endLocal.Hour + (endLocal.Minute > 0 || endLocal.Second > 0 ? 1 : 0);

            if (endHour > maxHour)
                maxHour = Math.Min(DailyPlanPageViewModel.DefaultEndHour, endHour);
        }

        _viewModel.GridStartHour = minHour;
        _viewModel.GridEndHour = maxHour;
    }

    private async Task PreviousDay() =>
        await NavigationService.NavigateToPreviousDayAsync(_viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync);

    private async Task NextDay() =>
        await NavigationService.NavigateToNextDayAsync(_viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync);

    private async Task OnMiniCalendarDaySelected(DateTime selectedDay) =>
        await NavigationService.NavigateToDateAsync(selectedDay, _viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync);

    private async Task PreviousMonthAsync() =>
        await NavigationService.ChangeMonthAsync(_viewModel.MonthAnchor.AddMonths(-1), _viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync, ReloadMonthAnchorAndVisibleAsync);

    private async Task NextMonthAsync() =>
        await NavigationService.ChangeMonthAsync(_viewModel.MonthAnchor.AddMonths(1), _viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync, ReloadMonthAnchorAndVisibleAsync);

    private async Task OnMonthPickerChangedAsync(DateTime newMonth) =>
        await NavigationService.ChangeMonthAsync(newMonth, _viewModel, () => InvokeAsync(StateHasChanged), OnDayNavigationAndUpdateNavAsync, ReloadMonthAnchorAndVisibleAsync);

    private async Task OnDayNavigationAndUpdateNavAsync()
    {
        await DataService.OnDayNavigationAsync(_viewModel);
        CalculateTimeRange();
        UpdateNavCenterText();
        await InvokeAsync(StateHasChanged);
    }

    private async Task ReloadMonthAnchorAndVisibleAsync()
    {
        await DataService.LoadMonthAnchorDataAsync(_viewModel);
        await DataService.EnsureEventMonthsForVisibleDaysAsync(_viewModel);
        CalculateTimeRange();
        UpdateNavCenterText();
        await InvokeAsync(StateHasChanged);
    }

    private void ToggleCompactView() => _viewModel.ToggleCompactView();
    private void ToggleMiniCalendar() => _viewModel.ToggleMiniCalendar();

    private void ToggleThreeDayView()
    {
        _viewModel.ToggleThreeDayView();
        CalculateTimeRange();
    }

    private async Task OpenEventDialogAsync(TimeSpan? timeSlot = null, CalendarEvent? eventToEdit = null, bool isAllDay = false, DateTime? targetDate = null)
    {
        var date = targetDate ?? _viewModel.GetCurrentDisplayDate();
        if (await DialogService.OpenEventDialogAsync(date, timeSlot, eventToEdit, isAllDay))
        {
            await DataService.RefreshAfterEventChangeAsync(_viewModel, date);
            CalculateTimeRange();
            UpdateNavCenterText();
            await InvokeAsync(StateHasChanged);
        }
    }

    private async Task ConfirmDeleteEventAsync(CalendarEvent ev)
    {
        if (await DialogService.ConfirmDeleteEventAsync(ev))
        {
            var date = ev.StartsAtUtc.ToLocalTime();
            await DataService.RefreshAfterEventChangeAsync(_viewModel, date);
            CalculateTimeRange();
            UpdateNavCenterText();
            await InvokeAsync(StateHasChanged);
        }
    }

    private void UpdateNavCenterText()
    {
        var culture = AppLabels.Culture;
        var displayDate = _viewModel.GetCurrentDisplayDate();
        var totalEvents = GetThreeDayDates().Sum(d => GetEventsForDate(d).Count);

        if (_viewModel.IsThreeDayView)
        {
            var prev = displayDate.AddDays(-1);
            var next = displayDate.AddDays(1);
            NavCenterTextService.CenterText = $"{prev:dd} - {next:dd MMMM yyyy}";
        }
        else
        {
            NavCenterTextService.CenterText = displayDate.ToString("dddd dd MMMM yyyy", culture);
        }

        NavCenterTextService.ChipText = CalendarFormattingService.GetRelativeDayLabel(displayDate, AppLabels.CalendarToday);
        NavCenterTextService.TaskCount = totalEvents;
    }

    private string? GetRelativeDayLabel(DateTime date) => CalendarFormattingService.GetRelativeDayLabel(date, AppLabels.CalendarToday);
    private string? WeekendBackgroundColor => CalendarFormattingService.GetWeekendBackgroundColor(_viewModel.SelectedDate, DarkModeService.IsDarkMode);

    private void OnTouchStart(TouchEventArgs e) => _viewModel.TouchStartX = e.Touches[0].ClientX;

    private async Task OnTouchEnd(TouchEventArgs e)
    {
        var diff = e.ChangedTouches[0].ClientX - _viewModel.TouchStartX;
        if (Math.Abs(diff) > DailyPlanPageViewModel.SwipeThreshold)
        {
            if (diff > 0)
                await PreviousDay();
            else
                await NextDay();
        }
    }
}
