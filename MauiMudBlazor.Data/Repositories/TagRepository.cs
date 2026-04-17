using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class TagRepository(IDbContextFactory<AppDbContext> dbContextFactory) : ITagRepository
{
    public async Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tags
            .AsNoTracking()
            .OrderBy(t => t.Order)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tag?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tags
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
    }

    public async Task UpdateAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await db.Tags.FindAsync([tag.Id], cancellationToken);
        if (existing is null)
            return;

        existing.Color = tag.Color;
        existing.Icon = tag.Icon;
        existing.Order = tag.Order;
        existing.Category = tag.Category;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<string>> GetAllNamesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tags
            .AsNoTracking()
            .OrderBy(t => t.Order)
            .Select(t => t.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<Tag?> CreateAsync(Tag tag, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await db.Tags
            .FirstOrDefaultAsync(t => t.Name == tag.Name, cancellationToken);

        if (existing is not null)
            return existing;

        db.Tags.Add(tag);
        await db.SaveChangesAsync(cancellationToken);
        return tag;
    }

    public async Task<HashSet<int>> GetAllIdsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Tags
            .AsNoTracking()
            .Select(t => t.Id)
            .ToHashSetAsync(cancellationToken);
    }
}
