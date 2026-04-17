using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;

namespace MauiMudBlazor.Services;

public sealed class QuickSearchService(
    ICalendarEventRepository calendarEventRepository,
    INoteRepository noteRepository,
    ITodoRepository todoRepository) : IQuickSearchService
{
    private const int ResultLimit = 8;

    public async Task<QuickSearchGroups> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var trimmed = query.Trim();
        if (trimmed.Length < 2)
            return new QuickSearchGroups();

        var needle = trimmed.ToLowerInvariant();
        var today = DateTime.Today;
        var fromUtc = today.AddMonths(-6).ToUniversalTime();
        var toUtc = today.AddMonths(12).AddDays(1).ToUniversalTime();

        var eventsTask = SearchEventsAsync(needle, fromUtc, toUtc, cancellationToken);
        var notesTask = SearchNotesAsync(trimmed, cancellationToken);
        var todosTask = SearchTodosAsync(needle, cancellationToken);

        await Task.WhenAll(eventsTask, notesTask, todosTask);

        var failed = new List<QuickSearchKind>();
        if (eventsTask.Result.Failed)
            failed.Add(QuickSearchKind.Event);
        if (notesTask.Result.Failed)
            failed.Add(QuickSearchKind.Note);
        if (todosTask.Result.Failed)
            failed.Add(QuickSearchKind.Todo);

        return new QuickSearchGroups
        {
            Events = eventsTask.Result.Hits,
            Notes = notesTask.Result.Hits,
            Todos = todosTask.Result.Hits,
            Failed = failed
        };
    }

    private async Task<(List<QuickSearchHit> Hits, bool Failed)> SearchEventsAsync(
        string needle,
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken)
    {
        try
        {
            var events = await calendarEventRepository.GetEventsInRangeAsync(fromUtc, toUtc, cancellationToken: cancellationToken);
            var hits = events
                .Where(e => IncludesText($"{e.Title} {e.Description}", needle))
                .Take(ResultLimit)
                .Select(ToEventHit)
                .ToList();
            return (hits, false);
        }
        catch
        {
            return ([], true);
        }
    }

    private async Task<(List<QuickSearchHit> Hits, bool Failed)> SearchNotesAsync(
        string searchText,
        CancellationToken cancellationToken)
    {
        try
        {
            var (entities, _) = await noteRepository.GetPagedByOffsetAsync(0, ResultLimit, searchText,
                cancellationToken: cancellationToken);
            var hits = entities.Take(ResultLimit).Select(ToNoteHit).ToList();
            return (hits, false);
        }
        catch
        {
            return ([], true);
        }
    }

    private async Task<(List<QuickSearchHit> Hits, bool Failed)> SearchTodosAsync(
        string needle,
        CancellationToken cancellationToken)
    {
        try
        {
            var todos = await todoRepository.GetAllAsync(cancellationToken);
            var hits = todos
                .Where(t => IncludesText(t.TaskName, needle))
                .Take(ResultLimit)
                .Select(ToTodoHit)
                .ToList();
            return (hits, false);
        }
        catch
        {
            return ([], true);
        }
    }

    private static bool IncludesText(string value, string needle) =>
        value.ToLowerInvariant().Contains(needle);

    private static QuickSearchHit ToEventHit(CalendarEvent calendarEvent)
    {
        var parts = new List<string>();
        var localStart = calendarEvent.StartsAtUtc.ToLocalTime();
        parts.Add(localStart.ToString("yyyy-MM-dd"));
        if (calendarEvent.IsAllDay)
            parts.Add(AppLabels.QuickSearchAllDay);
        else
            parts.Add(localStart.ToString("HH:mm"));

        return new QuickSearchHit
        {
            Kind = QuickSearchKind.Event,
            Id = calendarEvent.Id,
            Title = string.IsNullOrWhiteSpace(calendarEvent.Title) ? AppLabels.QuickSearchEventFallback : calendarEvent.Title.Trim(),
            Subtitle = string.Join(" · ", parts),
            Event = calendarEvent
        };
    }

    private static QuickSearchHit ToNoteHit(Note note)
    {
        var title = note.Title?.Trim();
        var body = note.Body.Trim();
        var snippet = body.Length > 80 ? $"{body[..80]}…" : body;
        var subtitleParts = new List<string> { note.CreatedAtUtc.ToLocalTime().ToString("yyyy-MM-dd") };
        if (!string.IsNullOrEmpty(title) && !string.IsNullOrEmpty(snippet))
            subtitleParts.Add(snippet);

        return new QuickSearchHit
        {
            Kind = QuickSearchKind.Note,
            Id = note.Id,
            Title = title ?? snippet ?? AppLabels.QuickSearchNoteFallback,
            Subtitle = string.Join(" · ", subtitleParts),
            Note = note
        };
    }

    private static QuickSearchHit ToTodoHit(TodoTask todo)
    {
        var parts = new List<string>();
        if (todo.IsDone)
            parts.Add(AppLabels.QuickSearchCompleted);
        if (todo.DeadlineUtc.HasValue)
            parts.Add(todo.DeadlineUtc.Value.ToLocalTime().ToString("yyyy-MM-dd"));

        return new QuickSearchHit
        {
            Kind = QuickSearchKind.Todo,
            Id = todo.Id,
            Title = string.IsNullOrWhiteSpace(todo.TaskName) ? "Zadanie" : todo.TaskName.Trim(),
            Subtitle = string.Join(" · ", parts),
            Todo = todo
        };
    }
}
