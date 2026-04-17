using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MauiMudBlazor.Shared.Services;
using MudBlazor;

namespace MauiMudBlazor.Dialogs;

public partial class QuickSearchDialog : IDisposable
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = null!;

    [Inject] private IQuickSearchService QuickSearchService { get; set; } = null!;

    private string _query = string.Empty;
    private bool _loading;
    private bool _searched;
    private int _activeIndex = -1;
    private QuickSearchGroups _groups = new();
    private CancellationTokenSource? _searchCts;

    private bool ShowHint => _query.Trim().Length < 2;

    private bool ShowEmpty =>
        _searched && !_loading && FlatHits.Count == 0 && _groups.Failed.Count == 0;

    private IReadOnlyList<QuickSearchHit> FlatHits =>
        [.._groups.Events, .._groups.Notes, .._groups.Todos];

    public void Dispose()
    {
        _searchCts?.Cancel();
        _searchCts?.Dispose();
    }

    private async Task OnQueryChangedAsync(string value)
    {
        _query = value;
        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();
        var token = _searchCts.Token;

        if (value.Trim().Length < 2)
        {
            _loading = false;
            _searched = false;
            ApplyGroups(new QuickSearchGroups());
            return;
        }

        _loading = true;
        _searched = false;
        ApplyGroups(new QuickSearchGroups());

        try
        {
            await Task.Delay(250, token);
            var groups = await QuickSearchService.SearchAsync(value, token);
            if (token.IsCancellationRequested)
                return;

            _searched = true;
            ApplyGroups(groups);
        }
        catch (OperationCanceledException)
        {
            // Ignore debounce cancellation.
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                _loading = false;
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "ArrowDown")
        {
            MoveActive(1);
            await InvokeAsync(StateHasChanged);
            return;
        }

        if (e.Key == "ArrowUp")
        {
            MoveActive(-1);
            await InvokeAsync(StateHasChanged);
            return;
        }

        if (e.Key == "Enter" && _activeIndex >= 0 && _activeIndex < FlatHits.Count)
            SelectHit(FlatHits[_activeIndex]);
    }

    private void MoveActive(int delta)
    {
        var count = FlatHits.Count;
        if (count == 0)
            return;

        if (_activeIndex < 0)
            _activeIndex = 0;
        else
            _activeIndex = Math.Clamp(_activeIndex + delta, 0, count - 1);
    }

    private void SelectHit(QuickSearchHit hit) => MudDialog.Close(DialogResult.Ok(hit));

    private void ApplyGroups(QuickSearchGroups groups)
    {
        _groups = groups;
        var count = groups.Events.Count + groups.Notes.Count + groups.Todos.Count;
        _activeIndex = count > 0 ? 0 : -1;
    }

    private bool ShowGroup(QuickSearchKind kind) =>
        !ShowHint && !_loading && (kind switch
        {
            QuickSearchKind.Event => _groups.Events.Count > 0 || HasFailed(QuickSearchKind.Event),
            QuickSearchKind.Note => _groups.Notes.Count > 0 || HasFailed(QuickSearchKind.Note),
            QuickSearchKind.Todo => _groups.Todos.Count > 0 || HasFailed(QuickSearchKind.Todo),
            _ => false
        });

    private bool HasFailed(QuickSearchKind kind) => _groups.Failed.Contains(kind);

    private string GetResultClass(QuickSearchKind kind, int indexInGroup) =>
        FlatIndex(kind, indexInGroup) == _activeIndex
            ? "quick-search-result quick-search-result--active justify-start text-left"
            : "quick-search-result justify-start text-left";

    private int FlatIndex(QuickSearchKind kind, int indexInGroup) =>
        kind switch
        {
            QuickSearchKind.Event => indexInGroup,
            QuickSearchKind.Note => _groups.Events.Count + indexInGroup,
            _ => _groups.Events.Count + _groups.Notes.Count + indexInGroup
        };
}
