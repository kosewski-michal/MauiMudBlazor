using MauiMudBlazor.Features.Notes.Models;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using System.Globalization;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Notes.Components;

public partial class NoteCard
{

    [Inject] private DarkModeService DarkModeService { get; set; } = null!;
    [Inject] private ITagColorService TagColorService { get; set; } = null!;

    [Parameter] public NoteItem Note { get; set; } = null!;
    [Parameter] public bool IsExpanded { get; set; }
    [Parameter] public EventCallback OnToggleExpanded { get; set; }
    [Parameter] public EventCallback OnEdit { get; set; }
    [Parameter] public EventCallback OnDelete { get; set; }
    [Parameter] public bool ShowRestoreButton { get; set; }
    [Parameter] public EventCallback OnRestore { get; set; }
    [Parameter] public EventCallback OnTogglePinned { get; set; }

    private static string FormatTimestamp(DateTime value)
    {
        return value.ToString("g", AppLabels.Culture);
    }

    private bool HasDistinctEditTimestamp =>
        FormatTimestamp(Note.CreatedAt) != FormatTimestamp(Note.ModifiedAt);

    private void ToggleExpanded()
    {
        OnToggleExpanded.InvokeAsync();
    }

    private string GetCardStyle()
    {
        var styles = new List<string>();
        var isDarkMode = DarkModeService.IsDarkMode;

        // Background color from first tag (semi-transparent)
        if (Note.Tags.Count > 0)
        {
            var firstTagColor = TagColorService.GetHexForTag(Note.Tags[0]);
            styles.Add($"background-color: {firstTagColor}20;");
        }

        // Border with glow effect
        styles.Add("border: 1px solid #999999;");
        if (isDarkMode) styles.Add("box-shadow: 0 0 6px rgba(255, 255, 255, 0.3);");

        return string.Join(" ", styles);
    }

    private string GetContentStyle()
    {
        var styles = new List<string> { "width: 100%;", "min-width: 0;", "flex: 1 1 auto;" };

        if (Note.Tags.Count > 0)
        {
            //var firstTagColor = TagColorService.GetHexForTag(Note.Tags[0]);
            //var textColor = Shared.Services.TagColorService.ContrastingTextHex(firstTagColor);
            //styles.Add($"color: {textColor};");
        }

        return string.Join(" ", styles);
    }
}
