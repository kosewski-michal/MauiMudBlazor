namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardTodayAccomplishments
{
    public IReadOnlyList<DashboardAccomplishmentItem> Todos { get; init; } = [];
    public IReadOnlyList<DashboardAccomplishmentItem> MicroHabits { get; init; } = [];
    public IReadOnlyList<DashboardAccomplishmentItem> Events { get; init; } = [];

    public int TotalCount => Todos.Count + MicroHabits.Count + Events.Count;
    public bool IsEmpty => TotalCount == 0;
}
