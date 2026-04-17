using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Settings.Dialogs;

public partial class IconSelectDialog
{
    private List<string> _allIcons = [];
    private string _selectedIcon = string.Empty;

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    [Parameter] public string InitialIcon { get; set; } = string.Empty;

    protected override void OnInitialized()
    {
        _allIcons = IconHelper.GetNames().ToList();
        _selectedIcon = InitialIcon;
    }

    private Task<IEnumerable<string>> SearchIcons(string value, CancellationToken token)
    {
        if (string.IsNullOrEmpty(value))
            return Task.FromResult(_allIcons.Take(20).AsEnumerable());

        return Task.FromResult(_allIcons
            .Where(x => x.Contains(value, StringComparison.InvariantCultureIgnoreCase))
            .Take(50));
    }

    private void Submit()
    {
        MudDialog.Close(DialogResult.Ok(_selectedIcon));
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }
}
