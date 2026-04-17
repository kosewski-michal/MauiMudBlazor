using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Shared.Components.Inputs;

public partial class SearchFilter
{
    // ReSharper disable once NotAccessedField.Local
    private string _localSearchString = string.Empty;
    [Parameter] public string SearchText { get; set; } = string.Empty;
    [Parameter] public EventCallback<string> SearchStringChanged { get; set; }
    [Parameter] public string Label { get; set; } = AppLabels.ActionSearch;

    protected override void OnParametersSet()
    {
        _localSearchString = SearchText;
    }

    private void OnSearchTextChanged(string value)
    {
        _localSearchString = value;
        SearchStringChanged.InvokeAsync(value);
    }
}
