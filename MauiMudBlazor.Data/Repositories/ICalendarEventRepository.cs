using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Data.Repositories;

public interface ICalendarEventRepository
{
    Task<List<CalendarEvent>> GetInLocalMonthAsync(int year, int month, CancellationToken cancellationToken = default);

    Task<List<CalendarEvent>> GetEventsInRangeAsync(DateTime fromUtc, DateTime toUtc,
        bool onlyRecurring = false, CancellationToken cancellationToken = default);

    Task<CalendarEvent> AddAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken = default);

    Task UpdateAsync(CalendarEvent calendarEvent, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> GetNextOrderAsync(CancellationToken cancellationToken = default);

    Task SwapOrderAsync(Guid firstId, Guid secondId, CancellationToken cancellationToken = default);

    /// <summary>Persists display order for the given event ids (index in the list = Order).</summary>
    Task ApplyOrderAsync(IReadOnlyList<Guid> orderedIds, CancellationToken cancellationToken = default);

    Task<CalendarEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task<HashSet<Guid>> GetAllIdsAsync(CancellationToken cancellationToken = default);

    // ReSharper disable once UnusedMemberInSuper.Global
    Task AddRangeWithIdAsync(IEnumerable<CalendarEvent> calendarEvents, CancellationToken cancellationToken = default);

    Task<int> GetCountInRangeAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default);

    Task ClearAllAsync(CancellationToken cancellationToken = default);
}
