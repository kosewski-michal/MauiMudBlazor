using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Settings.Dialogs;

public partial class AllIconsDialog
{
    private List<string> _allIcons = [];
    private string _searchText = string.Empty;

    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    private IEnumerable<string> _filteredIcons =>
        string.IsNullOrEmpty(_searchText)
            ? _allIcons
            : _allIcons.Where(x => x.Contains(_searchText, StringComparison.InvariantCultureIgnoreCase));

    protected override void OnInitialized()
    {
        _allIcons = IconHelper.GetNames().ToList();
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }
}
