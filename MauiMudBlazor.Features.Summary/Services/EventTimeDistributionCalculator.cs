using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Shared.Common;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class EventTimeDistributionCalculator(IDbContextFactory<AppDbContext> dbContextFactory)
{
    public async Task<Dictionary<string, TimeSpan>> CalculateAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var events = await db.CalendarEvents
            .Where(e => e.StartsAtUtc >= fromUtc && e.StartsAtUtc < toUtc && !e.IsAllDay && e.EndsAtUtc.HasValue)
            .Include(e => e.CalendarEventTags)
            .ToListAsync(cancellationToken);

        var timeDistribution = new Dictionary<string, TimeSpan>();

        foreach (var eventItem in events)
        {
            if (!eventItem.EndsAtUtc.HasValue) continue;

            var duration = eventItem.EndsAtUtc.Value - eventItem.StartsAtUtc;
            if (duration <= TimeSpan.Zero) continue;

            var tagSet = eventItem.CalendarEventTags.Any()
                ? string.Join(" + ", eventItem.CalendarEventTags.Select(t => t.Tag).OrderBy(t => t))
                : AppLabels.NoTags;

            timeDistribution[tagSet] = timeDistribution.GetValueOrDefault(tagSet) + duration;
        }

        return timeDistribution;
    }
}
