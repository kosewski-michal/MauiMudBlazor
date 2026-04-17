using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagSelectorFilterPanel
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;

    [Parameter][EditorRequired] public Func<string, bool> IsFilterTagSelected { get; set; } = _ => false;

    [Parameter] public EventCallback<TagFilterToggle> OnFilterTagToggle { get; set; }

    [Parameter] public IReadOnlyList<string> CustomTagLabels { get; set; } = [];

    [Parameter] public string? CategoryFilter { get; set; }

    private IReadOnlyList<string> GetVisibleTags() =>
        TagColors.GetOrderedTags(CategoryFilter);
}
