namespace MauiMudBlazor.Features.Settings.Dialogs;

public sealed class AddTagDialogResult
{
    public string Name { get; init; } = string.Empty;

    public string? Category { get; init; }
}
