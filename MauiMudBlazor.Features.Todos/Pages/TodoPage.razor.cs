using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Services;

namespace MauiMudBlazor.Features.Todos.Pages;

public partial class TodoPage(
    ITodoRepository todoRepository,
    ITodoDialogService todoDialogService,
    ITodoFilteringService filteringService,
    IAudioService audioService)
{
    private List<TodoRowViewModel> _todos = [];
    private string _searchString = string.Empty;
    private readonly HashSet<string> _filterTags = new(StringComparer.OrdinalIgnoreCase);
    private TodoSortField _sortField = TodoSortField.Priority;
    private bool _sortDescending = true;
    private bool _showArchived;

    protected override async Task OnInitializedAsync() => await ReloadAsync();

    #region Computed Properties

    private IEnumerable<TodoRowViewModel> OrderedPending =>
        filteringService.FilterAndSort(
            _todos.Where(x => !x.IsDone && !_showArchived),
            _sortField,
            _sortDescending,
            _filterTags);

    private IEnumerable<TodoRowViewModel> OrderedCompleted =>
        filteringService.FilterAndSort(
            _todos.Where(x => x.IsDone && (_showArchived || !TodoViewModelMapper.IsArchived(x))),
            _sortField,
            _sortDescending,
            _filterTags);

    #endregion

    #region Data Operations

    private async Task ReloadAsync()
    {
        var items = await todoRepository.GetAllAsync();
        _todos = items.Select(TodoViewModelMapper.MapToViewModel).ToList();
    }

    #endregion

    #region Dialogs

    private async Task OpenTodoDialog(TodoRowViewModel? row)
    {
        if (await todoDialogService.OpenTodoEditorAsync(row?.Id))
            await ReloadAsync();
    }

    private async Task ConfirmDeleteTaskAsync(TodoRowViewModel item)
    {
        if (await todoDialogService.ConfirmDeleteTodoAsync(item.Id, item.TaskName))
        {
            _todos.RemoveAll(x => x.Id == item.Id);
            await InvokeAsync(StateHasChanged);
        }
    }

    #endregion

    #region Event Handlers

    private async Task HandleTodoDoneChanged(TodoRowViewModel row)
    {
        var newValue = !row.IsDone;
        await audioService.PlaySoftClickSoundAsync();
        await todoRepository.SetDoneAsync(row.Id, newValue);
        row.IsDone = newValue;
        StateHasChanged();
    }

    private Task HandleTodoEdit(TodoRowViewModel row) => OpenTodoDialog(row);

    private Task HandleTodoDelete(TodoRowViewModel row) => ConfirmDeleteTaskAsync(row);

    #endregion

    #region Filtering & Sorting

    private void OnSortFieldChanged(TodoSortField value)
    {
        _sortField = value;
        StateHasChanged();
    }

    private void OnSortDescendingChanged(bool value) => _sortDescending = value;

    private void OnFilterTagsChanged(List<string> tags)
    {
        _filterTags.Clear();
        foreach (var tag in tags) _filterTags.Add(tag);
        StateHasChanged();
    }

    private void ClearTagFilter()
    {
        _filterTags.Clear();
        StateHasChanged();
    }

    private bool RowFilter(TodoRowViewModel item) =>
        string.IsNullOrWhiteSpace(_searchString) ||
        item.TaskName.Contains(_searchString, StringComparison.OrdinalIgnoreCase);

    private void ShowArchivedTasks()
    {
        _showArchived = true;
        StateHasChanged();
    }

    private void ShowCurrentTasks()
    {
        _showArchived = false;
        StateHasChanged();
    }

    #endregion
}
