using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Notes.Models;

namespace MauiMudBlazor.Features.Notes.Services;

/// <summary>
/// Maps Note entities to NoteItem presentation models.
/// </summary>
public static class NoteItemMapper
{
    public static NoteItem MapFrom(Note entity)
    {
        return new NoteItem
        {
            Id = entity.Id,
            Title = entity.Title,
            Text = entity.Body,
            Tags = entity.NoteTags
                .OrderBy(t => t.Tag, StringComparer.OrdinalIgnoreCase)
                .Select(t => t.Tag)
                .ToList(),
            CreatedAt = entity.CreatedAtUtc.ToLocalTime(),
            ModifiedAt = entity.ModifiedAtUtc.ToLocalTime(),
            WasEdited = entity.ModifiedAtUtc != entity.CreatedAtUtc,
            IsPinned = entity.IsPinned
        };
    }
}
