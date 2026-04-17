using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface INoteRepository
{
    /// <summary>Notes whose local creation date falls in the given calendar month.</summary>
    Task<List<Note>> GetCreatedInLocalMonthAsync(int year, int month, CancellationToken cancellationToken = default);

    Task<Note> AddAsync(Note note, CancellationToken cancellationToken = default);

    Task UpdateAsync(Note note, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task PermanentlyDeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<Note>> GetDeletedAsync(CancellationToken cancellationToken = default);

    Task RestoreAsync(Guid id, CancellationToken cancellationToken = default);

    Task SetPinnedAsync(Guid id, bool isPinned, CancellationToken cancellationToken = default);

    Task<(IEnumerable<Note> entities, int totalCount)> GetPagedByOffsetAsync(int startIndex, int count,
        string? searchText = null, HashSet<string>? filterTags = null, DateTime? createdDateFrom = null,
        DateTime? createdDateTo = null, CancellationToken cancellationToken = default);

    Task<Note?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task AddRangeWithIdAsync(IEnumerable<Note> notes, CancellationToken cancellationToken = default);

    Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);

    Task ClearAllAsync(CancellationToken cancellationToken = default);
}
