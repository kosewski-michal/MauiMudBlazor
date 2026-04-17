using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface IMicroHabitRepository
{
    Task<MicroHabit?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<MicroHabit>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Habits completed on the given local calendar day (from completion history).</summary>
    Task<List<MicroHabitLocalDayCompletion>> GetCompletedOnLocalDayAsync(DateTime localDay,
        CancellationToken cancellationToken = default);

    Task<int> GetNextOrderAsync(CancellationToken cancellationToken = default);

    Task SwapOrderAsync(Guid firstId, Guid secondId, CancellationToken cancellationToken = default);

    Task<MicroHabit> AddAsync(MicroHabit habit, CancellationToken cancellationToken = default);

    Task UpdateAsync(MicroHabit habit, CancellationToken cancellationToken = default);

    Task SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> ApplyRenewalsAsync(CancellationToken cancellationToken = default);
}
