using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public sealed class CalendarItemCardPresentation
{
    public required CalendarItemDisplayModel Display { get; init; }

    public string Title { get; init; } = string.Empty;

    public string? Body { get; init; }

    public bool HasContent { get; init; }

    public bool ShowFullBody { get; init; }

    public Typo TitleTypo { get; init; }

    public bool ShowTagsRow { get; init; }

    public bool ShowContentStack { get; init; }
}
