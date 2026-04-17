using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Summary.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class WeeklyMonthlyCountsCalculator(
    ITodoRepository todoRepository,
    ICalendarEventRepository calendarEventRepository,
    INoteRepository noteRepository)
{
    public async Task<List<WeeklyCount>> GetWeeklyCountsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var weeklyCounts = new List<WeeklyCount>();
        var current = from.Date;
        var weekNumber = 1;

        while (current < to.Date)
        {
            var weekEnd = current.AddDays(7);
            if (weekEnd > to.Date) weekEnd = to.Date;

            var fromUtc = DateTimeHelper.ToUtc(current);
            var toUtc = DateTimeHelper.ToUtc(weekEnd);

            var todoCount = await todoRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
            var eventCount = await calendarEventRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
            var noteCount = await noteRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);

            weeklyCounts.Add(new WeeklyCount
            {
                WeekLabel = string.Format(AppLabels.WeekLabel, weekNumber),
                TodoCount = todoCount,
                EventCount = eventCount,
                NoteCount = noteCount
            });

            current = weekEnd;
            weekNumber++;
        }

        return weeklyCounts;
    }

    public async Task<List<MonthlyCount>> GetMonthlyCountsAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var monthlyCounts = new List<MonthlyCount>();
        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (int week = 0; week < 5; week++)
        {
            var weekStart = new DateTime(year, month, 1).AddDays(week * 7);
            var weekEnd = weekStart.AddDays(7);

            if (weekStart.Day > daysInMonth) break;

            if (weekEnd.Month != month || weekEnd.Day > daysInMonth)
                weekEnd = new DateTime(year, month, daysInMonth).AddDays(1);

            var fromUtc = DateTimeHelper.ToUtc(weekStart);
            var toUtc = DateTimeHelper.ToUtc(weekEnd);

            var todoCount = await todoRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
            var eventCount = await calendarEventRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
            var noteCount = await noteRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);

            monthlyCounts.Add(new MonthlyCount
            {
                MonthLabel = $"{weekStart.Day}-{weekEnd.AddDays(-1).Day}",
                TodoCount = todoCount,
                EventCount = eventCount,
                NoteCount = noteCount
            });
        }

        return monthlyCounts;
    }
}
