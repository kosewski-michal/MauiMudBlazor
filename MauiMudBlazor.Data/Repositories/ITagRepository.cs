using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface ITagRepository
{
    Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Tag?> GetByNameAsync(string name, CancellationToken cancellationToken = default);

    Task UpdateAsync(Tag tag, CancellationToken cancellationToken = default);

    Task<List<string>> GetAllNamesAsync(CancellationToken cancellationToken = default);

    Task<Tag?> CreateAsync(Tag tag, CancellationToken cancellationToken = default);

    Task<HashSet<int>> GetAllIdsAsync(CancellationToken cancellationToken = default);
}
