using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Shared.Common;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class DayOfWeekDistributionCalculator(IDbContextFactory<AppDbContext> dbContextFactory)
{
    private static string[] DayNames =>
    [
        AbbreviatedDay(DayOfWeek.Sunday),
        AbbreviatedDay(DayOfWeek.Monday),
        AbbreviatedDay(DayOfWeek.Tuesday),
        AbbreviatedDay(DayOfWeek.Wednesday),
        AbbreviatedDay(DayOfWeek.Thursday),
        AbbreviatedDay(DayOfWeek.Friday),
        AbbreviatedDay(DayOfWeek.Saturday)
    ];

    private static string AbbreviatedDay(DayOfWeek day) =>
        AppLabels.Culture.DateTimeFormat.GetAbbreviatedDayName(day);

    public async Task<Dictionary<string, int>> CalculateAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var distribution = new Dictionary<string, int>();

        var todos = await db.TodoTasks
            .Where(t => t.CreatedAtUtc >= fromUtc && t.CreatedAtUtc < toUtc)
            .Select(t => t.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        foreach (var dt in todos)
        {
            var key = $"todo_{DayNames[(int)dt.DayOfWeek]}";
            distribution[key] = distribution.GetValueOrDefault(key) + 1;
        }

        var events = await db.CalendarEvents
            .Where(e => e.StartsAtUtc >= fromUtc && e.StartsAtUtc < toUtc)
            .Select(e => e.StartsAtUtc)
            .ToListAsync(cancellationToken);
        foreach (var dt in events)
        {
            var key = $"event_{DayNames[(int)dt.DayOfWeek]}";
            distribution[key] = distribution.GetValueOrDefault(key) + 1;
        }

        var notes = await db.Notes
            .Where(n => n.CreatedAtUtc >= fromUtc && n.CreatedAtUtc < toUtc && !n.IsRemoved)
            .Select(n => n.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        foreach (var dt in notes)
        {
            var key = $"note_{DayNames[(int)dt.DayOfWeek]}";
            distribution[key] = distribution.GetValueOrDefault(key) + 1;
        }

        return distribution;
    }
}
