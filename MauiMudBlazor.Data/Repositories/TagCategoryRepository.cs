using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Repositories;

public sealed class TagCategoryRepository(IDbContextFactory<AppDbContext> dbContextFactory) : ITagCategoryRepository
{
    public async Task<List<TagCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.TagCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<TagCategory?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrEmpty(trimmed))
            return null;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.TagCategories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Name == trimmed, cancellationToken);
    }

    public async Task<TagCategory?> CreateAsync(TagCategory category, CancellationToken cancellationToken = default)
    {
        var trimmed = category.Name.Trim();
        if (string.IsNullOrEmpty(trimmed))
            return null;

        category.Name = trimmed;

        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await db.TagCategories
            .FirstOrDefaultAsync(c => c.Name == trimmed, cancellationToken);

        if (existing is not null)
            return existing;

        db.TagCategories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task UpdateAsync(TagCategory category, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await db.TagCategories.FindAsync([category.Id], cancellationToken);
        if (existing is null)
            return;

        existing.Color = category.Color;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<TagCategory> EnsureExistsAsync(string name, string defaultColor = "#808080",
        CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrEmpty(trimmed))
            throw new ArgumentException("Category name cannot be empty.", nameof(name));

        var existing = await GetByNameAsync(trimmed, cancellationToken);
        if (existing is not null)
            return existing;

        var created = await CreateAsync(new TagCategory
        {
            Name = trimmed,
            Color = defaultColor
        }, cancellationToken);

        return created ?? new TagCategory { Name = trimmed, Color = defaultColor };
    }

    public async Task<HashSet<int>> GetAllIdsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.TagCategories
            .AsNoTracking()
            .Select(c => c.Id)
            .ToHashSetAsync(cancellationToken);
    }
}
