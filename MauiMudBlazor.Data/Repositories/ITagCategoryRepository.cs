using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface ITagCategoryRepository
{
    Task<List<TagCategory>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TagCategory?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task<TagCategory?> CreateAsync(TagCategory category, CancellationToken cancellationToken = default);

    Task UpdateAsync(TagCategory category, CancellationToken cancellationToken = default);

    Task<TagCategory> EnsureExistsAsync(string name, string defaultColor = "#808080",
        CancellationToken cancellationToken = default);

    Task<HashSet<int>> GetAllIdsAsync(CancellationToken cancellationToken = default);
}
