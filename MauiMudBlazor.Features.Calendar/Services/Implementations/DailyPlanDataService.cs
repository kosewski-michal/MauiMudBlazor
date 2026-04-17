using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Calendar.Models.Presentation;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public sealed class DailyPlanDataService
{
    private readonly ICalendarEventRepository _calendarEventRepository;
    private readonly INoteRepository _noteRepository;
    private readonly ITodoRepository _todoRepository;
    private readonly HashSet<(int Year, int Month)> _loadedEventMonths = new();

    public DailyPlanDataService(
        ICalendarEventRepository calendarEventRepository,
        INoteRepository noteRepository,
        ITodoRepository todoRepository)
    {
        _calendarEventRepository = calendarEventRepository;
        _noteRepository = noteRepository;
        _todoRepository = todoRepository;
    }

    public async Task InitializeAsync(DailyPlanPageViewModel viewModel)
    {
        SyncMonthAnchorToDisplayDate(viewModel);
        _loadedEventMonths.Clear();
        await LoadMonthAnchorDataAsync(viewModel);
        await EnsureEventMonthsForVisibleDaysAsync(viewModel);
    }

    public async Task OnDayNavigationAsync(DailyPlanPageViewModel viewModel)
    {
        var displayMonth = GetMonthStart(viewModel.GetCurrentDisplayDate());
        if (displayMonth != viewModel.MonthAnchor)
        {
            viewModel.MonthAnchor = displayMonth;
            _loadedEventMonths.Clear();
            await LoadMonthAnchorDataAsync(viewModel);
        }

        await EnsureEventMonthsForVisibleDaysAsync(viewModel);
    }

    public async Task RefreshAfterEventChangeAsync(DailyPlanPageViewModel viewModel, DateTime affectedLocalDate)
    {
        _ = affectedLocalDate;
        _loadedEventMonths.Clear();
        await LoadMonthAnchorDataAsync(viewModel);
        await EnsureEventMonthsForVisibleDaysAsync(viewModel);
    }

    public async Task LoadMonthAnchorDataAsync(DailyPlanPageViewModel viewModel)
    {
        viewModel.CalendarCells = CalendarCalculationService.GetCalendarCells(viewModel.MonthAnchor);
        viewModel.WeekdayAbbreviations = CalendarCalculationService.GetWeekdayAbbreviations();

        var (y, m) = (viewModel.MonthAnchor.Year, viewModel.MonthAnchor.Month);
        var events = await _calendarEventRepository.GetInLocalMonthAsync(y, m);
        var notes = await _noteRepository.GetCreatedInLocalMonthAsync(y, m);
        var todos = await _todoRepository.GetPendingWithDeadlineInLocalMonthAsync(y, m);

        viewModel.CalendarData.EventsByDay = GroupByLocalDay(events, e => e.StartsAtUtc);
        viewModel.CalendarData.NotesByDay = GroupByLocalDay(notes, n => n.CreatedAtUtc);
        viewModel.CalendarData.TodosByDay = GroupByLocalDay(todos, t => t.DeadlineUtc ?? DateTime.MinValue);

        _loadedEventMonths.Clear();
        _loadedEventMonths.Add((y, m));
    }

    public async Task EnsureEventMonthsForVisibleDaysAsync(DailyPlanPageViewModel viewModel)
    {
        var monthsToLoad = viewModel.GetThreeDayDates()
            .Select(d => (d.Year, d.Month))
            .Distinct()
            .Where(ym => !_loadedEventMonths.Contains(ym))
            .ToList();

        foreach (var (year, month) in monthsToLoad)
        {
            var events = await _calendarEventRepository.GetInLocalMonthAsync(year, month);
            var grouped = GroupByLocalDay(events, e => e.StartsAtUtc);

            foreach (var (day, dayEvents) in grouped)
            {
                viewModel.CalendarData.EventsByDay[day] = dayEvents;
            }

            _loadedEventMonths.Add((year, month));
        }
    }

    private static void SyncMonthAnchorToDisplayDate(DailyPlanPageViewModel viewModel)
    {
        var displayDate = viewModel.GetCurrentDisplayDate();
        viewModel.MonthAnchor = GetMonthStart(displayDate);
    }

    private static DateTime GetMonthStart(DateTime date) =>
        new(date.Year, date.Month, 1);

    private static Dictionary<DateOnly, List<T>> GroupByLocalDay<T>(
        IEnumerable<T> items,
        Func<T, DateTime> dateSelector) =>
        items.GroupBy(item => DateOnly.FromDateTime(dateSelector(item).ToLocalTime().Date))
             .ToDictionary(g => g.Key, g => g.ToList());
}
