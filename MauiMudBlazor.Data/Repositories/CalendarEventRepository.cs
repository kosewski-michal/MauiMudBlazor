using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class CalendarEventRepository(IDbContextFactory<AppDbContext> dbContextFactory) : ICalendarEventRepository
{
    #region Update Operations

    public async Task UpdateAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await db.CalendarEvents
            .Include(e => e.CalendarEventTags)
            .Include(e => e.Reminders)
            .FirstOrDefaultAsync(e => e.Id == calendarEvent.Id, cancellationToken);

        if (item is null)
            return;

        item.Title = calendarEvent.Title;
        item.Description = calendarEvent.Description;
        item.StartsAtUtc = calendarEvent.StartsAtUtc;
        item.EndsAtUtc = calendarEvent.EndsAtUtc;
        item.IsAllDay = calendarEvent.IsAllDay;
        item.IsRecurringAnnual = calendarEvent.IsRecurringAnnual;
        item.Order = calendarEvent.Order;

        // Update tags
        MauiMudBlazor.Data.Services.TagSyncHelper.SyncTags(
            calendarEvent,
            item.CalendarEventTags,
            calendarEvent.CalendarEventTags.Select(t => t.Tag),
            tagName => new CalendarEventTag { Tag = tagName },
            tag => tag.Tag,
            tag => db.CalendarEventTags.Remove(tag));

        await db.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Delete Operations

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.CalendarEvents
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    #endregion

    #region Add Operations

    public async Task<CalendarEvent> AddAsync(CalendarEvent calendarEvent,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.CalendarEvents.AddAsync(calendarEvent, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return calendarEvent;
    }

    public async Task AddRangeWithIdAsync(IEnumerable<CalendarEvent> calendarEvents,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.CalendarEvents.AddRangeAsync(calendarEvents, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Get Operations

    public async Task<CalendarEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.CalendarEvents
            .AsNoTracking()
            .Include(e => e.CalendarEventTags)
            .Include(e => e.Reminders)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var ids = await db.CalendarEvents
            .AsNoTracking()
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public async Task<List<CalendarEvent>> GetInLocalMonthAsync(int year, int month,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var (utcStart, utcEnd) = DateTimeHelper.GetUtcRangeForLocalMonth(year, month);
        var utcLow = utcStart.AddDays(-2);
        var utcHigh = utcEnd.AddDays(2);

        // Get non-recurring events in the range
        var nonRecurring = await db.CalendarEvents
            .AsNoTracking()
            .Include(e => e.CalendarEventTags)
            .Include(e => e.Reminders)
            .Where(e => !e.IsRecurringAnnual && e.StartsAtUtc >= utcLow && e.StartsAtUtc < utcHigh)
            .OrderBy(e => e.Order)
            .ThenBy(e => e.StartsAtUtc)
            .ToListAsync(cancellationToken);

        // Get all recurring events (regardless of date) to check if they fall in this month
        var recurring = await db.CalendarEvents
            .AsNoTracking()
            .Include(e => e.CalendarEventTags)
            .Include(e => e.Reminders)
            .Where(e => e.IsRecurringAnnual)
            .OrderBy(e => e.Order)
            .ThenBy(e => e.StartsAtUtc)
            .ToListAsync(cancellationToken);

        var result = new List<CalendarEvent>();

        // Add non-recurring events
        foreach (var e in nonRecurring)
        {
            var localDate = e.StartsAtUtc.ToLocalTime().Date;
            if (localDate.Year == year && localDate.Month == month) result.Add(e);
        }

        // Add recurring events that fall in this month
        foreach (var e in recurring)
        {
            var localDate = e.StartsAtUtc.ToLocalTime().Date;

            if (localDate.Month == month && localDate.Day <= DateTime.DaysInMonth(year, month))
                result.Add(CreateRecurringInstance(e, year, month, localDate.Day));
        }

        return result.OrderBy(e => e.Order).ThenBy(e => e.StartsAtUtc).ToList();
    }

    public async Task<List<CalendarEvent>> GetEventsInRangeAsync(DateTime fromUtc, DateTime toUtc,
        bool onlyRecurring = false, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var fromLocal = fromUtc.ToLocalTime();
        var toLocal = toUtc.ToLocalTime();

        // Get events in the range plus a wider window to catch recurring events
        var searchStart = fromLocal.AddYears(-1);
        var searchEnd = toLocal.AddYears(1);
        var searchStartUtc = searchStart.ToUniversalTime();
        var searchEndUtc = searchEnd.ToUniversalTime();

        var query = db.CalendarEvents
            .AsNoTracking()
            .Include(e => e.CalendarEventTags)
            .Include(e => e.Reminders)
            .Where(e => e.StartsAtUtc >= searchStartUtc && e.StartsAtUtc < searchEndUtc);

        if (onlyRecurring) query = query.Where(e => e.IsRecurringAnnual);

        var candidates = await query
            .OrderBy(e => e.Order)
            .ThenBy(e => e.StartsAtUtc)
            .ToListAsync(cancellationToken);

        var result = new List<CalendarEvent>();

        foreach (var e in candidates)
        {
            var localDate = e.StartsAtUtc.ToLocalTime().Date;

            if (e.StartsAtUtc >= fromUtc && e.StartsAtUtc < toUtc)
            {
                result.Add(e);
            }
            else if (e.IsRecurringAnnual)
            {
                // Check if this recurring event falls within the requested range in any year
                var currentYear = fromLocal.Year;
                var endYear = toLocal.Year;

                for (var year = currentYear; year <= endYear; year++)
                {
                    var dayInYear = localDate.Day;
                    var monthInYear = localDate.Month;

                    if (dayInYear > DateTime.DaysInMonth(year, monthInYear))
                        continue; // Skip if the day doesn't exist in this year (e.g., Feb 29)

                    var eventDate = new DateTime(year, monthInYear, dayInYear, 0, 0, 0, DateTimeKind.Local);
                    var eventUtc = eventDate.ToUniversalTime();

                    if (eventUtc >= fromUtc && eventUtc < toUtc)
                        result.Add(CreateRecurringInstance(e, year, monthInYear, dayInYear));
                }
            }
        }

        return result.OrderBy(e => e.Order).ThenBy(e => e.StartsAtUtc).ToList();
    }

    public async Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.CalendarEvents
            .CountAsync(e => e.StartsAtUtc >= fromUtc && e.StartsAtUtc < toUtc, cancellationToken);
    }

    public async Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        await db.CalendarEvents.ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<int> GetNextOrderAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var hasAny = await db.CalendarEvents.AnyAsync(cancellationToken);
        if (!hasAny)
            return 0;

        var maxOrder = await db.CalendarEvents.MaxAsync(x => x.Order, cancellationToken);
        return maxOrder + 1;
    }

    public async Task SwapOrderAsync(Guid firstId, Guid secondId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var first = await db.CalendarEvents.FirstOrDefaultAsync(x => x.Id == firstId, cancellationToken);
        var second = await db.CalendarEvents.FirstOrDefaultAsync(x => x.Id == secondId, cancellationToken);
        if (first is null || second is null)
            return;

        (first.Order, second.Order) = (second.Order, first.Order);
        if (first.Order == second.Order)
        {
            // Equal Order values would leave UI order unchanged after ThenBy(StartsAtUtc).
            second.Order = first.Order + 1;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ApplyOrderAsync(IReadOnlyList<Guid> orderedIds, CancellationToken cancellationToken = default)
    {
        if (orderedIds.Count == 0)
            return;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var ids = orderedIds.ToHashSet();
        var events = await db.CalendarEvents
            .Where(e => ids.Contains(e.Id))
            .ToListAsync(cancellationToken);

        var byId = events.ToDictionary(e => e.Id);
        for (var i = 0; i < orderedIds.Count; i++)
        {
            if (byId.TryGetValue(orderedIds[i], out var entity))
                entity.Order = i;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    #endregion

    private static CalendarEvent CreateRecurringInstance(CalendarEvent source, int year, int month, int day)
    {
        return new CalendarEvent
        {
            Id = source.Id,
            Title = source.Title,
            Description = source.Description,
            StartsAtUtc = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Local).ToUniversalTime(),
            EndsAtUtc = source.EndsAtUtc.HasValue
                ? new DateTime(year, month, day, source.EndsAtUtc.Value.Hour, source.EndsAtUtc.Value.Minute,
                        source.EndsAtUtc.Value.Second, DateTimeKind.Local)
                    .ToUniversalTime()
                : null,
            IsAllDay = source.IsAllDay,
            IsRecurringAnnual = source.IsRecurringAnnual,
            Order = source.Order,
            CalendarEventTags = source.CalendarEventTags,
            Reminders = source.Reminders
        };
    }
}
