using MauiMudBlazor.Features.Calendar.Models.Data;
using MudBlazor;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public class CalendarItemDisplayModel
{
    public CalendarItemType ItemType { get; init; }
    public bool IsMonthGridView { get; init; }
    public bool IconOnly { get; init; }
    public string Title { get; set; } = string.Empty;
    public string Tooltip { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = [];
    public Color ChipColor { get; set; } = Color.Default;
    public Variant ChipVariant { get; set; } = Variant.Filled;
    public string? ChipStyle { get; set; }
    public string? BaseIcon { get; set; }
    public string AriaLabel { get; set; } = string.Empty;

    public bool HasTags => Tags.Count > 0;
    public bool ShowLeadingIcon => !HasTags || (ItemType == CalendarItemType.Note && !IconOnly);
}
