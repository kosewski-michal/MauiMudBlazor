using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using Size = MudBlazor.Size;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagChips
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;

    [Parameter] public IReadOnlyList<string>? Tags { get; set; }

    [Parameter] public Size Size { get; set; } = Size.Small;

    [Parameter] public int Spacing { get; set; } = 1;

    [Parameter] public string? StackClass { get; set; }

    [Parameter] public string? StackStyle { get; set; }

    [Parameter] public bool Closable { get; set; }

    [Parameter] public EventCallback<string> OnChipClose { get; set; }
}
