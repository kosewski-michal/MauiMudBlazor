namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardViewModel
{
    public DashboardDaySection Today { get; init; } = null!;
    public DashboardDaySection Tomorrow { get; init; } = null!;
    public DashboardTodayAccomplishments TodayAccomplishments { get; init; } = new();
    public int AccomplishmentScore => TodayAccomplishments.TotalCount;
}
