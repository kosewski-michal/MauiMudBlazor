using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface ITodoRepository
{
    Task<TodoTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<TodoTask>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Pending tasks whose deadline falls on a calendar day in the given local month.</summary>
    Task<List<TodoTask>> GetPendingWithDeadlineInLocalMonthAsync(int year, int month,
        CancellationToken cancellationToken = default);

    /// <summary>Done tasks whose <see cref="TodoTask.UpdatedAtUtc"/> falls on the given local calendar day.</summary>
    Task<List<TodoTask>> GetDoneUpdatedInLocalDayAsync(DateTime localDay,
        CancellationToken cancellationToken = default);

    Task<TodoTask> AddAsync(TodoTask todo, CancellationToken cancellationToken = default);

    Task UpdateAsync(TodoTask todo, CancellationToken cancellationToken = default);

    Task SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task AddRangeWithIdAsync(IEnumerable<TodoTask> todos, CancellationToken cancellationToken = default);

    Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);

    Task ClearAllAsync(CancellationToken cancellationToken = default);
}
