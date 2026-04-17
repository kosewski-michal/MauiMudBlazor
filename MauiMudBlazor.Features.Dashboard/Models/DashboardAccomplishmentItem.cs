namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardAccomplishmentItem
{
    public DashboardAccomplishmentKind Kind { get; init; }
    public string Title { get; init; } = string.Empty;
    public string TimeLabel { get; init; } = string.Empty;
    public TimeSpan SortKey { get; init; }
}
