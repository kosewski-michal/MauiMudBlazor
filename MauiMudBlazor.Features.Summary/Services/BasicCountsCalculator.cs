using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class BasicCountsCalculator(
    ITodoRepository todoRepository,
    ICalendarEventRepository calendarEventRepository,
    INoteRepository noteRepository,
    IDbContextFactory<AppDbContext> dbContextFactory)
{
    public async Task<(int totalTodos, int completedTodos, int pendingTodos, int overdueTodos,
        int totalEvents, int allDayEvents, int timedEvents, int totalNotes, double avgEntries)> CalculateAsync(
        DateTime fromUtc, DateTime toUtc, int dayCount, CancellationToken cancellationToken = default)
    {
        var totalTodos = await todoRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
        var completedTodos = await GetCompletedTodosCountAsync(fromUtc, toUtc, cancellationToken);
        var pendingTodos = totalTodos - completedTodos;
        var overdueTodos = await GetOverdueTodosCountAsync(fromUtc, toUtc, cancellationToken);
        var totalEvents = await calendarEventRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);
        var allDayEvents = await GetAllDayEventsCountAsync(fromUtc, toUtc, cancellationToken);
        var timedEvents = totalEvents - allDayEvents;
        var totalNotes = await noteRepository.GetCountInRangeAsync(fromUtc, toUtc, cancellationToken);

        var totalEntries = totalTodos + totalEvents + totalNotes;
        var avgEntries = (double)totalEntries / dayCount;

        return (totalTodos, completedTodos, pendingTodos, overdueTodos,
            totalEvents, allDayEvents, timedEvents, totalNotes, avgEntries);
    }

    private async Task<int> GetCompletedTodosCountAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.TodoTasks
            .Where(t => t.CreatedAtUtc >= fromUtc && t.CreatedAtUtc < toUtc && t.IsDone)
            .CountAsync(cancellationToken);
    }

    private async Task<int> GetOverdueTodosCountAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        var nowUtc = DateTimeHelper.ToUtc(DateTime.Now);
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.TodoTasks
            .Where(t => t.CreatedAtUtc >= fromUtc && t.CreatedAtUtc < toUtc
                        && !t.IsDone && t.DeadlineUtc.HasValue && t.DeadlineUtc.Value < nowUtc)
            .CountAsync(cancellationToken);
    }

    private async Task<int> GetAllDayEventsCountAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.CalendarEvents
            .Where(e => e.StartsAtUtc >= fromUtc && e.StartsAtUtc < toUtc && e.IsAllDay)
            .CountAsync(cancellationToken);
    }
}
