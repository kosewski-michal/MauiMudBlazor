using MauiMudBlazor.Data.Db;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class TagDistributionCalculator(IDbContextFactory<AppDbContext> dbContextFactory)
{
    public async Task<Dictionary<string, int>> CalculateAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        var tagCounts = new Dictionary<string, int>();

        var todoTags = await GetTodoTagsAsync(fromUtc, toUtc, cancellationToken);
        foreach (var tag in todoTags)
        {
            tagCounts[tag] = tagCounts.GetValueOrDefault(tag) + 1;
        }

        var eventTags = await GetEventTagsAsync(fromUtc, toUtc, cancellationToken);
        foreach (var tag in eventTags)
        {
            tagCounts[tag] = tagCounts.GetValueOrDefault(tag) + 1;
        }

        var noteTags = await GetNoteTagsAsync(fromUtc, toUtc, cancellationToken);
        foreach (var tag in noteTags)
        {
            tagCounts[tag] = tagCounts.GetValueOrDefault(tag) + 1;
        }

        return tagCounts;
    }

    private async Task<List<string>> GetTodoTagsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.TodoTaskTags
            .Where(t => t.TodoTask.CreatedAtUtc >= fromUtc && t.TodoTask.CreatedAtUtc < toUtc)
            .Select(t => t.Tag)
            .ToListAsync(cancellationToken);
    }

    private async Task<List<string>> GetEventTagsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.CalendarEventTags
            .Where(t => t.CalendarEvent.StartsAtUtc >= fromUtc && t.CalendarEvent.StartsAtUtc < toUtc)
            .Select(t => t.Tag)
            .ToListAsync(cancellationToken);
    }

    private async Task<List<string>> GetNoteTagsAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        return await db.NoteTags
            .Where(t => t.Note.CreatedAtUtc >= fromUtc && t.Note.CreatedAtUtc < toUtc && !t.Note.IsRemoved)
            .Select(t => t.Tag)
            .ToListAsync(cancellationToken);
    }
}
