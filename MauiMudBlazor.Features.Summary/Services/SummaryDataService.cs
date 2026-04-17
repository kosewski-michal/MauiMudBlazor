using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Features.Summary.Models;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class SummaryDataService(
    BasicCountsCalculator basicCountsCalculator,
    TagDistributionCalculator tagDistributionCalculator,
    PriorityDistributionCalculator priorityDistributionCalculator,
    DayOfWeekDistributionCalculator dayOfWeekDistributionCalculator,
    EventTimeDistributionCalculator eventTimeDistributionCalculator,
    WeeklyMonthlyCountsCalculator weeklyMonthlyCountsCalculator)
{
    public async Task<SummaryStatisticsModel> GetStatisticsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var fromUtc = DateTimeHelper.ToUtc(from.Date);
        var toUtc = DateTimeHelper.ToUtc(to.Date.AddDays(1));
        var dayCount = Math.Max(1, (to.Date - from.Date).Days);

        var (totalTodos, completedTodos, pendingTodos, overdueTodos,
            totalEvents, allDayEvents, timedEvents, totalNotes, avgEntries) =
            await basicCountsCalculator.CalculateAsync(fromUtc, toUtc, dayCount, cancellationToken);

        var tagDistribution = await tagDistributionCalculator.CalculateAsync(fromUtc, toUtc, cancellationToken);
        var priorityDistribution = await priorityDistributionCalculator.CalculateAsync(fromUtc, toUtc, cancellationToken);
        var dayOfWeekDistribution = await dayOfWeekDistributionCalculator.CalculateAsync(fromUtc, toUtc, cancellationToken);
        var eventTimeDistribution = await eventTimeDistributionCalculator.CalculateAsync(fromUtc, toUtc, cancellationToken);

        var totalEntries = totalTodos + totalEvents + totalNotes;

        return new SummaryStatisticsModel
        {
            TotalTodos = totalTodos,
            CompletedTodos = completedTodos,
            PendingTodos = pendingTodos,
            OverdueTodoCount = overdueTodos,
            TotalEvents = totalEvents,
            AllDayEventCount = allDayEvents,
            TimedEventCount = timedEvents,
            TotalNotes = totalNotes,
            CompletionRate = totalTodos > 0 ? (double)completedTodos / totalTodos * 100 : 0,
            AverageEntriesPerDay = (double)totalEntries / dayCount,
            TagDistribution = tagDistribution,
            PriorityDistribution = priorityDistribution,
            DayOfWeekDistribution = dayOfWeekDistribution,
            EventTimeDistribution = eventTimeDistribution
        };
    }

    public async Task<List<WeeklyCount>> GetWeeklyCountsAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        return await weeklyMonthlyCountsCalculator.GetWeeklyCountsAsync(from, to, cancellationToken);
    }

    public async Task<List<MonthlyCount>> GetMonthlyCountsAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        return await weeklyMonthlyCountsCalculator.GetMonthlyCountsAsync(year, month, cancellationToken);
    }
}
