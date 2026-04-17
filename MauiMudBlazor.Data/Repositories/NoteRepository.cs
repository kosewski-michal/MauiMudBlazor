using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class NoteRepository(IDbContextFactory<AppDbContext> dbContextFactory) : INoteRepository
{
    #region Delete Operations

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes
            .Where(n => n.Id == id)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(n => n.IsRemoved, true)
                    .SetProperty(n => n.ModifiedAtUtc, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task PermanentlyDeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes
            .Where(n => n.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    #endregion

    #region Private Helper Methods

    private static IQueryable<Note> ApplyFilters(
        IQueryable<Note> query,
        string? searchText,
        HashSet<string>? filterTags,
        DateTime? createdDateFrom,
        DateTime? createdDateTo)
    {
        if (filterTags is { Count: > 0 }) query = query.Where(n => n.NoteTags.Any(nt => filterTags.Contains(nt.Tag)));

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var st = searchText.Trim();
            query = query.Where(n =>
                (n.Title != null && EF.Functions.Like(n.Title, $"%{st}%")) ||
                EF.Functions.Like(n.Body, $"%{st}%"));
        }

        if (createdDateFrom.HasValue)
        {
            var utcFrom = DateTimeHelper.ToUtc(createdDateFrom.Value.Date);
            query = query.Where(n => n.CreatedAtUtc >= utcFrom);
        }

        if (!createdDateTo.HasValue) return query;
        {
            var utcTo = DateTimeHelper.ToUtc(createdDateTo.Value.Date.AddDays(1));
            query = query.Where(n => n.CreatedAtUtc < utcTo);
        }

        return query;
    }

    #endregion

    #region Add Operations

    public async Task<Note> AddAsync(Note note, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes.AddAsync(note, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return note;
    }

    public async Task AddRangeWithIdAsync(IEnumerable<Note> notes, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes.AddRangeAsync(notes, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Update Operations

    public async Task UpdateAsync(Note note, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var item = await db.Notes
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == note.Id, cancellationToken);

        if (item is null)
            return;

        item.Title = note.Title;
        item.Body = note.Body;
        item.ModifiedAtUtc = DateTime.UtcNow;

        // Update tags
        MauiMudBlazor.Data.Services.TagSyncHelper.SyncTags(
            note,
            item.NoteTags,
            note.NoteTags.Select(t => t.Tag),
            tagName => new NoteTag { Tag = tagName },
            tag => tag.Tag,
            tag => db.NoteTags.Remove(tag));

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes
            .Where(n => n.Id == id)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(n => n.IsRemoved, false)
                    .SetProperty(n => n.ModifiedAtUtc, DateTime.UtcNow),
                cancellationToken);
    }

    public async Task SetPinnedAsync(Guid id, bool isPinned, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        await db.Notes
            .Where(n => n.Id == id)
            .ExecuteUpdateAsync(s => s
                    .SetProperty(n => n.IsPinned, isPinned)
                    .SetProperty(n => n.ModifiedAtUtc, DateTime.UtcNow),
                cancellationToken);
    }

    #endregion

    #region Get Operations

    public async Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Notes
            .AsNoTracking()
            .Include(n => n.NoteTags)
            .FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
    }

    public async Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var ids = await db.Notes
            .AsNoTracking()
            .Select(n => n.Id)
            .ToListAsync(cancellationToken);

        return ids.ToHashSet();
    }

    public async Task<List<Note>> GetCreatedInLocalMonthAsync(int year, int month,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var (utcStart, utcEnd) = DateTimeHelper.GetUtcRangeForLocalMonth(year, month);

        var candidates = await db.Notes
            .AsNoTracking()
            .Include(n => n.NoteTags)
            .Where(n => !n.IsRemoved && n.CreatedAtUtc >= utcStart && n.CreatedAtUtc < utcEnd)
            .OrderBy(n => n.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return candidates.Where(n =>
        {
            var localDate = n.CreatedAtUtc.ToLocalTime().Date;
            return localDate.Year == year && localDate.Month == month;
        }).ToList();
    }

    public async Task<List<Note>> GetDeletedAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Notes
            .AsNoTracking()
            .Include(n => n.NoteTags)
            .Where(n => n.IsRemoved)
            .OrderByDescending(n => n.ModifiedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Note> entities, int totalCount)> GetPagedByOffsetAsync(
        int startIndex,
        int count,
        string? searchText = null,
        HashSet<string>? filterTags = null,
        DateTime? createdDateFrom = null,
        DateTime? createdDateTo = null,
        CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        // Use private method to apply filters in one place
        var baseQuery = db.Notes.AsNoTracking().Where(n => !n.IsRemoved);
        var filteredQuery = ApplyFilters(baseQuery, searchText, filterTags, createdDateFrom, createdDateTo);

        var totalCount = await filteredQuery.CountAsync(cancellationToken);

        var items = await filteredQuery
            .Include(n => n.NoteTags)
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.CreatedAtUtc)
            .Skip(startIndex)
            .Take(count)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Notes
            .CountAsync(n => !n.IsRemoved && n.CreatedAtUtc >= fromUtc && n.CreatedAtUtc < toUtc, cancellationToken);
    }

    public async Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        
        await db.Notes.ExecuteDeleteAsync(cancellationToken);
    }

    #endregion
}
