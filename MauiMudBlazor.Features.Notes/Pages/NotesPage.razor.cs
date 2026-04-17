using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Notes.Models;
using MauiMudBlazor.Features.Notes.Services;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;

namespace MauiMudBlazor.Features.Notes.Pages;

public partial class NotesPage(
    INoteRepository noteRepository,
    INoteDialogService noteDialogService,
    IJSRuntime jsRuntime)
{
    private readonly SwipeGestureHandler _swipeHandler = new(100);

    private Virtualize<NoteItem>? _virtualizeRef;
    private bool _isTopSectionCollapsed;
    private string _searchText = string.Empty;
    private readonly HashSet<string> _filterTags = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<Guid> _expandedNotes = [];
    private DateTime? _createdDateFrom;
    private DateTime? _createdDateTo;
    private int _totalCount;

    #region Data Loading

    private async ValueTask<ItemsProviderResult<NoteItem>> LoadVirtualizedNotes(ItemsProviderRequest request)
    {
        await InvokeAsync(StateHasChanged);

        try
        {
            var start = Math.Max(0, request.StartIndex);
            const int pageSize = 20;

            var (entities, totalCount) = await noteRepository.GetPagedByOffsetAsync(
                start,
                pageSize,
                _searchText,
                _filterTags,
                _createdDateFrom,
                _createdDateTo,
                request.CancellationToken);

            var items = entities.Select(NoteItemMapper.MapFrom).ToList();

            _totalCount = totalCount;

            return new ItemsProviderResult<NoteItem>(items, totalCount);
        }
        catch (OperationCanceledException) when (request.CancellationToken.IsCancellationRequested)
        {
            return new ItemsProviderResult<NoteItem>([], _totalCount);
        }
        finally
        {
            if (!request.CancellationToken.IsCancellationRequested)
                await InvokeAsync(StateHasChanged);
        }
    }

    #endregion

    #region Dialogs

    private async Task OpenNoteDialog(NoteItem? note)
    {
        if (await noteDialogService.OpenNoteEditorAsync(note))
            await RefreshVirtualize();
    }

    private async Task ConfirmDeleteNoteAsync(NoteItem note)
    {
        if (await noteDialogService.ConfirmDeleteNoteAsync(note))
            await RefreshVirtualize();
    }

    private async Task ToggleNotePinnedAsync(NoteItem note)
    {
        await noteRepository.SetPinnedAsync(note.Id, !note.IsPinned);
        await RefreshVirtualize();
    }

    #endregion

    #region UI State

    private void ToggleTopSection()
    {
        _isTopSectionCollapsed = !_isTopSectionCollapsed;
        StateHasChanged();
    }

    private bool IsNoteExpanded(Guid noteId) => _expandedNotes.Contains(noteId);

    private void ToggleNoteExpanded(Guid noteId)
    {
        if (!_expandedNotes.Add(noteId)) _expandedNotes.Remove(noteId);
        StateHasChanged();
    }

    #endregion

    #region Filtering

    private async Task HandleSearchTextChanged(string text)
    {
        _searchText = text;
        await RefreshVirtualize();
    }

    private async Task HandleFilterTagsChanged(List<string> tags)
    {
        _filterTags.Clear();
        foreach (var tag in tags) _filterTags.Add(tag);
        await RefreshVirtualize();
    }

    private async Task HandleClearFilter()
    {
        _filterTags.Clear();
        _searchText = string.Empty;
        _createdDateFrom = null;
        _createdDateTo = null;
        await RefreshVirtualize();
    }

    private async Task HandleDateFilterChanged() => await RefreshVirtualize();

    private async Task RefreshVirtualize()
    {
        if (_virtualizeRef != null) await _virtualizeRef.RefreshDataAsync();
        await jsRuntime.InvokeVoidAsync("eval", "document.querySelector('[data-scroll-container]').scrollTop = 0");
    }

    #endregion

    #region Swipe Gestures

    private void OnTouchStart(TouchEventArgs e) => _swipeHandler.OnTouchStart(e);

    private void OnTouchEnd(TouchEventArgs e)
    {
        var result = _swipeHandler.OnTouchEnd(e);
        if (result == 0) return;

        var shouldCollapse = result == -1;
        if (shouldCollapse && !_isTopSectionCollapsed)
        {
            _isTopSectionCollapsed = true;
            StateHasChanged();
        }
        else if (!shouldCollapse && _isTopSectionCollapsed)
        {
            _isTopSectionCollapsed = false;
            StateHasChanged();
        }
    }

    #endregion
}
