using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagSelectorEditPanel
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;


    [Parameter][EditorRequired] public List<string> PredefinedSelected { get; set; } = null!;

    [Parameter] public EventCallback<string> OnPredefinedToggle { get; set; }

    [Parameter][EditorRequired] public List<string> CustomTags { get; set; } = null!;

    [Parameter] public EventCallback<string> OnCustomTagRemove { get; set; }

    [Parameter] public string TagInput { get; set; } = string.Empty;

    [Parameter] public EventCallback<string> TagInputChanged { get; set; }

    [Parameter] public EventCallback OnAddClick { get; set; }

    [Parameter] public EventCallback<KeyboardEventArgs> OnTagKeyDown { get; set; }

    [Parameter] public string? CategoryFilter { get; set; }

    [Parameter] public bool AllowCustomTags { get; set; } = true;

    private IReadOnlyList<string> GetVisibleTags() =>
        TagColors.GetOrderedTags(CategoryFilter);
}
