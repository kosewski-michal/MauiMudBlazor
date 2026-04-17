using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Dashboard.Models;

public sealed class DashboardAgendaItem
{
    public DashboardAgendaItemKind Kind { get; init; }
    public string Title { get; init; } = string.Empty;
    public string TimeLabel { get; init; } = string.Empty;
    public TimeSpan SortKey { get; init; }
    public bool IsAllDay { get; init; }
    public bool IsOverdue { get; init; }
    public TodoPriority? Priority { get; init; }
}
