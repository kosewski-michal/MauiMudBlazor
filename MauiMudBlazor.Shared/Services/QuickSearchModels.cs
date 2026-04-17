using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Shared.Services;

public enum QuickSearchKind
{
    Event,
    Note,
    Todo
}

public sealed class QuickSearchHit
{
    public QuickSearchKind Kind { get; init; }
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public CalendarEvent? Event { get; init; }
    public Note? Note { get; init; }
    public TodoTask? Todo { get; init; }
}

public sealed class QuickSearchGroups
{
    public List<QuickSearchHit> Events { get; init; } = [];
    public List<QuickSearchHit> Notes { get; init; } = [];
    public List<QuickSearchHit> Todos { get; init; } = [];
    public List<QuickSearchKind> Failed { get; init; } = [];
}
