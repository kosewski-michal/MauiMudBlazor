using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Settings.Dialogs;

public partial class AddTagDialog
{
    private string _newTagName = string.Empty;
    private string? _newTagCategory;

    [Parameter] public IReadOnlyList<string> UsedCategories { get; set; } = [];

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    private void Cancel()
    {
        MudDialog.Cancel();
    }

    private void Submit()
    {
        if (string.IsNullOrWhiteSpace(_newTagName)) return;

        var category = string.IsNullOrWhiteSpace(_newTagCategory) ? null : _newTagCategory.Trim();

        MudDialog.Close(DialogResult.Ok(new AddTagDialogResult
        {
            Name = _newTagName.Trim(),
            Category = category
        }));
    }

    private Task<IEnumerable<string>> SearchCategories(string value, CancellationToken token)
    {
        if (string.IsNullOrEmpty(value))
            return Task.FromResult(UsedCategories.AsEnumerable());

        return Task.FromResult(UsedCategories
            .Where(x => x.Contains(value, StringComparison.OrdinalIgnoreCase))
            .AsEnumerable());
    }
}
