using System.Globalization;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Astronomy.Models;
using MauiMudBlazor.Features.Astronomy.Services.Interfaces;
using MauiMudBlazor.Features.Dashboard.Helpers;
using MauiMudBlazor.Features.Dashboard.Models;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services.Interfaces;

namespace MauiMudBlazor.Features.Dashboard.Services;

public sealed class DashboardDataService(
    ICalendarEventRepository calendarEventRepository,
    ITodoRepository todoRepository,
    IMicroHabitRepository microHabitRepository,
    IOpenMeteoWeatherService weatherService,
    IAppSettingsService appSettings)
{

    public async Task<DashboardViewModel> LoadAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var rangeEnd = today.AddDays(2);

        var fromUtc = today.ToUniversalTime();
        var toUtc = rangeEnd.ToUniversalTime();

        var geo = appSettings.GeoLocation;
        var lat = geo.Latitude != 0 || geo.Longitude != 0 ? geo.Latitude : GeoDefaults.DefaultLatitude;
        var lng = geo.Latitude != 0 || geo.Longitude != 0 ? geo.Longitude : GeoDefaults.DefaultLongitude;

        await microHabitRepository.ApplyRenewalsAsync(cancellationToken);

        var eventsTask = calendarEventRepository.GetEventsInRangeAsync(fromUtc, toUtc, cancellationToken: cancellationToken);
        var todosTask = todoRepository.GetPendingWithDeadlineInLocalMonthAsync(
            today.Year, today.Month, cancellationToken);
        var doneTodayTask = todoRepository.GetDoneUpdatedInLocalDayAsync(today, cancellationToken);
        var habitsTodayTask = microHabitRepository.GetCompletedOnLocalDayAsync(today, cancellationToken);
        var dayAfterTomorrow = today.AddDays(2);
        var weatherTodayTask = weatherService.GetHourlyForecastAsync(lat, lng, today, cancellationToken);
        var weatherTomorrowTask = weatherService.GetHourlyForecastAsync(lat, lng, tomorrow, cancellationToken);
        var weatherDayAfterTomorrowTask = weatherService.GetHourlyForecastAsync(lat, lng, dayAfterTomorrow, cancellationToken);

        await Task.WhenAll(eventsTask, todosTask, doneTodayTask, habitsTodayTask, weatherTodayTask, weatherTomorrowTask, weatherDayAfterTomorrowTask);

        var eventsByDay = GroupEventsByLocalDay(eventsTask.Result);
        var todos = todosTask.Result;
        var localNow = DateTime.Now;
        var todayKey = DateOnly.FromDateTime(today);
        eventsByDay.TryGetValue(todayKey, out var todayEvents);
        todayEvents ??= [];

        var accomplishments = BuildTodayAccomplishments(
            doneTodayTask.Result,
            habitsTodayTask.Result,
            todayEvents,
            localNow);

        return new DashboardViewModel
        {
            TodayAccomplishments = accomplishments,
            Today = BuildDaySection(
                today,
                AppLabels.CalendarToday,
                eventsByDay,
                todos,
                includeOverdue: true,
                MergeHourlyForecasts(weatherTodayTask.Result, weatherTomorrowTask.Result)),
            Tomorrow = BuildDaySection(
                tomorrow,
                "Jutro",
                eventsByDay,
                todos,
                includeOverdue: false,
                MergeHourlyForecasts(weatherTomorrowTask.Result, weatherDayAfterTomorrowTask.Result))
        };
    }

    private static Dictionary<DateOnly, List<CalendarEvent>> GroupEventsByLocalDay(List<CalendarEvent> events)
    {
        return events
            .GroupBy(e => DateOnly.FromDateTime(e.StartsAtUtc.ToLocalTime().Date))
            .ToDictionary(g => g.Key, g => g.OrderBy(e => e.StartsAtUtc).ToList());
    }

    private static DashboardDaySection BuildDaySection(
        DateTime date,
        string? relativeLabel,
        Dictionary<DateOnly, List<CalendarEvent>> eventsByDay,
        List<TodoTask> todos,
        bool includeOverdue,
        WeatherDayForecast? weather)
    {
        var dayKey = DateOnly.FromDateTime(date);
        eventsByDay.TryGetValue(dayKey, out var dayEvents);
        dayEvents ??= [];

        var agenda = new List<DashboardAgendaItem>();

        if (includeOverdue)
        {
            var overdue = todos
                .Where(t => !t.IsDone && t.DeadlineUtc.HasValue &&
                            t.DeadlineUtc.Value.ToLocalTime().Date < date)
                .Select(t => MapTodo(t, isOverdue: true))
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.Title, StringComparer.OrdinalIgnoreCase);
            agenda.AddRange(overdue);
        }

        agenda.AddRange(dayEvents.Select(MapEvent));
        agenda.AddRange(todos
            .Where(t => !t.IsDone && t.DeadlineUtc.HasValue &&
                        t.DeadlineUtc.Value.ToLocalTime().Date == date)
            .Select(t => MapTodo(t, isOverdue: false))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.Title, StringComparer.OrdinalIgnoreCase));

        var sortedAgenda = agenda
            .OrderBy(a => a.IsOverdue ? 0 : 1)
            .ThenBy(a => a.IsAllDay ? 0 : 1)
            .ThenBy(a => a.SortKey)
            .ThenBy(a => a.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new DashboardDaySection
        {
            Date = date,
            HeaderText = FormatDayHeader(date),
            RelativeLabel = relativeLabel,
            WeatherForecast = weather,
            WeatherWindow = DashboardWeatherWindowHelper.GetWindow(date),
            AgendaItems = sortedAgenda
        };
    }

    private static DashboardAgendaItem MapEvent(CalendarEvent ev)
    {
        var startLocal = ev.StartsAtUtc.ToLocalTime();
        var isAllDay = ev.IsAllDay;
        var timeLabel = isAllDay
            ? AppLabels.DashboardAllDay
            : FormatTime(startLocal.TimeOfDay);

        return new DashboardAgendaItem
        {
            Kind = DashboardAgendaItemKind.Event,
            Title = ev.Title,
            TimeLabel = timeLabel,
            SortKey = isAllDay ? TimeSpan.Zero : startLocal.TimeOfDay,
            IsAllDay = isAllDay
        };
    }

    private static DashboardAgendaItem MapTodo(TodoTask todo, bool isOverdue)
    {
        return new DashboardAgendaItem
        {
            Kind = DashboardAgendaItemKind.Todo,
            Title = todo.TaskName,
            TimeLabel = isOverdue ? AppLabels.DashboardOverdue : AppLabels.DashboardDeadline,
            SortKey = TimeSpan.FromHours(23).Add(TimeSpan.FromMinutes(59)),
            Priority = todo.Priority,
            IsOverdue = isOverdue
        };
    }

    private static string FormatDayHeader(DateTime date)
    {
        var dayName = date.ToString("dddd", AppLabels.Culture);
        var capitalized = char.ToUpper(dayName[0], AppLabels.Culture) + dayName[1..];
        return $"{capitalized}, {date:dd.MM}";
    }

    private static string FormatTime(TimeSpan time) =>
        $"{time.Hours:D2}:{time.Minutes:D2}";

    private static DashboardTodayAccomplishments BuildTodayAccomplishments(
        List<TodoTask> doneTodos,
        List<MicroHabitLocalDayCompletion> completedHabits,
        List<CalendarEvent> todayEvents,
        DateTime localNow)
    {
        var todoItems = doneTodos
            .Select(t =>
            {
                var updatedLocal = t.UpdatedAtUtc!.Value.ToLocalTime();
                return new DashboardAccomplishmentItem
                {
                    Kind = DashboardAccomplishmentKind.CompletedTodo,
                    Title = t.TaskName,
                    TimeLabel = FormatTime(updatedLocal.TimeOfDay),
                    SortKey = updatedLocal.TimeOfDay
                };
            })
            .OrderByDescending(x => x.SortKey)
            .ToList();

        var habitItems = completedHabits
            .Select(entry =>
            {
                var completedLocal = entry.CompletedAtUtc.ToLocalTime();
                return new DashboardAccomplishmentItem
                {
                    Kind = DashboardAccomplishmentKind.MicroHabit,
                    Title = entry.Habit.TaskName,
                    TimeLabel = FormatTime(completedLocal.TimeOfDay),
                    SortKey = completedLocal.TimeOfDay
                };
            })
            .OrderByDescending(x => x.SortKey)
            .ToList();

        var eventItems = todayEvents
            .Where(e => CalendarEventOccurrenceHelper.HasOccurredToday(e, localNow))
            .Select(e =>
            {
                var startLocal = e.StartsAtUtc.ToLocalTime();
                var isAllDay = e.IsAllDay;
                var timeLabel = isAllDay
                    ? AppLabels.DashboardAllDay
                    : FormatTime(startLocal.TimeOfDay);

                return new DashboardAccomplishmentItem
                {
                    Kind = DashboardAccomplishmentKind.PastEvent,
                    Title = e.Title,
                    TimeLabel = timeLabel,
                    SortKey = isAllDay ? TimeSpan.Zero : startLocal.TimeOfDay
                };
            })
            .OrderBy(x => x.SortKey)
            .ThenBy(x => x.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new DashboardTodayAccomplishments
        {
            Todos = todoItems,
            MicroHabits = habitItems,
            Events = eventItems
        };
    }

    private static WeatherDayForecast? MergeHourlyForecasts(WeatherDayForecast? day, WeatherDayForecast? nextDay)
    {
        if (day is null)
            return null;
        if (nextDay is null || nextDay.Hourly.Count == 0)
            return day;

        var hourly = day.Hourly.Concat(nextDay.Hourly)
            .OrderBy(h => h.Time)
            .ToList();

        return new WeatherDayForecast
        {
            Date = day.Date,
            Hourly = hourly,
            MinTemp = day.MinTemp,
            MaxTemp = day.MaxTemp,
            TotalPrecipitationMm = day.TotalPrecipitationMm,
            AverageCloudCoverPercent = day.AverageCloudCoverPercent,
            ModelName = day.ModelName
        };
    }
}
