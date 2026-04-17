using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class MicroHabitRepository(IDbContextFactory<AppDbContext> dbContextFactory) : IMicroHabitRepository
{
    private static IQueryable<MicroHabit> BaseQuery(AppDbContext db)
    {
        return db.MicroHabits.Include(h => h.MicroHabitTags).AsNoTracking();
    }

    public async Task<MicroHabit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await BaseQuery(db).FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
    }

    public async Task<List<MicroHabit>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await BaseQuery(db)
            .OrderBy(x => x.Order)
            .ThenBy(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<MicroHabitLocalDayCompletion>> GetCompletedOnLocalDayAsync(
        DateTime localDay,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var (utcStart, utcEnd) = DateTimeHelper.GetUtcRangeForLocalDay(localDay);

        var completions = await db.MicroHabitCompletions
            .AsNoTracking()
            .Where(c => c.CompletedAtUtc >= utcStart && c.CompletedAtUtc < utcEnd)
            .OrderByDescending(c => c.CompletedAtUtc)
            .Include(c => c.MicroHabit)
            .ThenInclude(h => h.MicroHabitTags)
            .ToListAsync(cancellationToken);

        return completions
            .Select(c => new MicroHabitLocalDayCompletion
            {
                Habit = c.MicroHabit,
                CompletedAtUtc = c.CompletedAtUtc
            })
            .ToList();
    }

    public async Task<int> GetNextOrderAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var hasAny = await db.MicroHabits.AnyAsync(cancellationToken);
        if (!hasAny)
            return 0;

        var maxOrder = await db.MicroHabits.MaxAsync(x => x.Order, cancellationToken);
        return maxOrder + 1;
    }

    public async Task SwapOrderAsync(Guid firstId, Guid secondId, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var first = await db.MicroHabits.FirstOrDefaultAsync(x => x.Id == firstId, cancellationToken);
        var second = await db.MicroHabits.FirstOrDefaultAsync(x => x.Id == secondId, cancellationToken);
        if (first is null || second is null)
            return;

        (first.Order, second.Order) = (second.Order, first.Order);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<MicroHabit> AddAsync(MicroHabit habit, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.MicroHabits.Add(habit);

        if (habit.IsDone)
        {
            var completedAt = habit.LastCompletedAtUtc ?? DateTime.UtcNow;
            habit.LastCompletedAtUtc = completedAt;
            habit.Completions.Add(new MicroHabitCompletion
            {
                Id = Guid.NewGuid(),
                CompletedAtUtc = completedAt
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return habit;
    }

    public async Task UpdateAsync(MicroHabit habit, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await db.MicroHabits
            .Include(x => x.MicroHabitTags)
            .FirstOrDefaultAsync(x => x.Id == habit.Id, cancellationToken);

        if (item is null)
            return;

        var wasDone = item.IsDone;
        item.TaskName = habit.TaskName;
        item.Priority = habit.Priority;
        item.IsDone = habit.IsDone;
        item.RenewalIntervalDays = habit.RenewalIntervalDays;
        item.TimeWindowStart = habit.TimeWindowStart;
        item.TimeWindowEnd = habit.TimeWindowEnd;
        item.Order = habit.Order;
        item.UpdatedAtUtc = DateTime.UtcNow;

        if (!wasDone && habit.IsDone)
        {
            var completedAt = habit.LastCompletedAtUtc ?? DateTime.UtcNow;
            item.LastCompletedAtUtc = completedAt;
            db.MicroHabitCompletions.Add(new MicroHabitCompletion
            {
                Id = Guid.NewGuid(),
                MicroHabitId = habit.Id,
                CompletedAtUtc = completedAt
            });
        }
        else if (wasDone && !habit.IsDone)
        {
            var lastAt = item.LastCompletedAtUtc;
            item.LastCompletedAtUtc = null;
            if (lastAt.HasValue)
            {
                var completion = await db.MicroHabitCompletions
                    .Where(c => c.MicroHabitId == habit.Id && c.CompletedAtUtc == lastAt.Value)
                    .OrderByDescending(c => c.CompletedAtUtc)
                    .FirstOrDefaultAsync(cancellationToken);

                if (completion is not null)
                    db.MicroHabitCompletions.Remove(completion);
            }
        }
        else
        {
            item.LastCompletedAtUtc = habit.LastCompletedAtUtc;
        }

        TagSyncHelper.SyncTags(
            habit,
            item.MicroHabitTags,
            habit.MicroHabitTags.Select(t => t.Tag),
            tagName => new MicroHabitTag { Tag = tagName },
            tag => tag.Tag,
            tag => db.MicroHabitTags.Remove(tag));

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var habit = await db.MicroHabits.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (habit is null || habit.IsDone == isDone)
            return;

        var now = DateTime.UtcNow;
        habit.IsDone = isDone;
        habit.UpdatedAtUtc = now;

        if (isDone)
        {
            habit.LastCompletedAtUtc = now;
            db.MicroHabitCompletions.Add(new MicroHabitCompletion
            {
                Id = Guid.NewGuid(),
                MicroHabitId = id,
                CompletedAtUtc = now
            });
        }
        else
        {
            var lastAt = habit.LastCompletedAtUtc;
            habit.LastCompletedAtUtc = null;

            if (lastAt.HasValue)
            {
                var completion = await db.MicroHabitCompletions
                    .Where(c => c.MicroHabitId == id && c.CompletedAtUtc == lastAt.Value)
                    .OrderByDescending(c => c.CompletedAtUtc)
                    .FirstOrDefaultAsync(cancellationToken);

                if (completion is not null)
                    db.MicroHabitCompletions.Remove(completion);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.MicroHabits.Where(x => x.Id == id).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<int> ApplyRenewalsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var now = DateTime.UtcNow;

        var dueIds = await db.MicroHabits
            .AsNoTracking()
            .Where(h => h.IsDone &&
                        h.LastCompletedAtUtc != null &&
                        h.LastCompletedAtUtc.Value.AddDays(h.RenewalIntervalDays) <= now)
            .Select(h => h.Id)
            .ToListAsync(cancellationToken);

        if (dueIds.Count == 0)
            return 0;

        var updatedAt = DateTime.UtcNow;
        foreach (var id in dueIds)
        {
            await db.MicroHabits
                .Where(x => x.Id == id)
                .ExecuteUpdateAsync(s => s
                        .SetProperty(x => x.IsDone, false)
                        .SetProperty(x => x.LastCompletedAtUtc, (DateTime?)null)
                        .SetProperty(x => x.UpdatedAtUtc, updatedAt),
                    cancellationToken);
        }

        return dueIds.Count;
    }
}
