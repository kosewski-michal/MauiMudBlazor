using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class TodoRepository(IDbContextFactory<AppDbContext> dbContextFactory) : ITodoRepository
{
    #region Delete Operations

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.TodoTasks
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    #endregion

    #region Private Helper Methods

    private static IQueryable<TodoTask> BaseQuery(AppDbContext db)
    {
        return db.TodoTasks.Include(t => t.TodoTaskTags).AsNoTracking();
    }

    #endregion

    #region Add Operations

    public async Task<TodoTask> AddAsync(TodoTask todo, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        db.TodoTasks.Add(todo);
        await db.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task AddRangeWithIdAsync(IEnumerable<TodoTask> todos, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        db.TodoTasks.AddRange(todos);
        await db.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Update Operations

    public async Task UpdateAsync(TodoTask todo, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await db.TodoTasks
            .Include(x => x.TodoTaskTags)
            .FirstOrDefaultAsync(x => x.Id == todo.Id, cancellationToken);

        if (item is null)
            return;

        item.TaskName = todo.TaskName;
        item.Priority = todo.Priority;
        item.IsDone = todo.IsDone;
        item.DeadlineUtc = todo.DeadlineUtc;
        item.UpdatedAtUtc = DateTime.UtcNow;

        // Update tags
        MauiMudBlazor.Data.Services.TagSyncHelper.SyncTags(
            todo,
            item.TodoTaskTags,
            todo.TodoTaskTags.Select(t => t.Tag),
            tagName => new TodoTaskTag { Tag = tagName },
            tag => tag.Tag,
            tag => db.TodoTaskTags.Remove(tag));

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.TodoTasks
            .Where(x => x.Id == id && x.IsDone != isDone)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.IsDone, isDone)
                    .SetProperty(x => x.UpdatedAtUtc, DateTime.UtcNow),
                cancellationToken);
    }

    #endregion

    #region Get Operations

    public async Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await BaseQuery(db)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var ids = await BaseQuery(db)
            .Select(t => t.Id)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public async Task<List<TodoTask>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await BaseQuery(db)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetPendingWithDeadlineInLocalMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var (utcStart, utcEnd) = DateTimeHelper.GetUtcRangeForLocalMonth(year, month);

        return await BaseQuery(db)
            .Where(x => !x.IsDone &&
                        x.DeadlineUtc != null &&
                        x.DeadlineUtc >= utcStart &&
                        x.DeadlineUtc < utcEnd)
            .OrderBy(x => x.DeadlineUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TodoTask>> GetDoneUpdatedInLocalDayAsync(
        DateTime localDay,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var (utcStart, utcEnd) = DateTimeHelper.GetUtcRangeForLocalDay(localDay);

        return await BaseQuery(db)
            .Where(x => x.IsDone &&
                        x.UpdatedAtUtc != null &&
                        x.UpdatedAtUtc >= utcStart &&
                        x.UpdatedAtUtc < utcEnd)
            .OrderByDescending(x => x.UpdatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.TodoTasks
            .CountAsync(x => x.CreatedAtUtc >= fromUtc && x.CreatedAtUtc < toUtc, cancellationToken);
    }

    public async Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        await db.TodoTasks.ExecuteDeleteAsync(cancellationToken);
    }

    #endregion
}
