using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Services;

namespace MauiMudBlazor.Features.Todos.Pages;

public partial class MicroHabitPage(
    IMicroHabitRepository repository,
    IMicroHabitRenewalService renewalService,
    IMicroHabitDialogService dialogService,
    IMicroHabitFilteringService filteringService,
    IAudioService audioService)
{
    private List<MicroHabitRowViewModel> _habits = [];
    private string _searchString = string.Empty;
    private readonly HashSet<string> _filterTags = new(StringComparer.OrdinalIgnoreCase);
    private TodoSortField _sortField = TodoSortField.Priority;
    private bool _sortDescending;

    private bool ShowReorder => _sortField == TodoSortField.ManualOrder;

    protected override async Task OnInitializedAsync()
    {
        await renewalService.ApplyRenewalsAsync();
        await ReloadAsync();
    }

    private IEnumerable<MicroHabitRowViewModel> OrderedPending =>
        filteringService.FilterAndSort(
            _habits.Where(x => !x.IsDone),
            _sortField,
            _sortDescending,
            _filterTags);

    private IEnumerable<MicroHabitRowViewModel> OrderedCompleted =>
        filteringService.FilterAndSort(
            _habits.Where(x => x.IsDone),
            _sortField,
            _sortDescending,
            _filterTags);

    private async Task ReloadAsync()
    {
        var items = await repository.GetAllAsync();
        _habits = items.Select(MicroHabitViewModelMapper.MapToViewModel).ToList();
    }

    private async Task OpenDialog(MicroHabitRowViewModel? row)
    {
        if (await dialogService.OpenEditorAsync(row?.Id))
            await ReloadAsync();
    }

    private async Task ConfirmDeleteAsync(MicroHabitRowViewModel item)
    {
        if (await dialogService.ConfirmDeleteAsync(item.Id, item.TaskName))
        {
            _habits.RemoveAll(x => x.Id == item.Id);
            await InvokeAsync(StateHasChanged);
        }
    }

    private async Task HandleDoneChanged(MicroHabitRowViewModel row)
    {
        var newValue = !row.IsDone;
        await audioService.PlaySoftClickSoundAsync();
        await repository.SetDoneAsync(row.Id, newValue);
        row.IsDone = newValue;
        row.LastCompletedAtUtc = newValue ? DateTime.UtcNow : null;
        StateHasChanged();
    }

    private Task HandleEdit(MicroHabitRowViewModel row) => OpenDialog(row);
    private Task HandleDelete(MicroHabitRowViewModel row) => ConfirmDeleteAsync(row);

    private async Task MoveHabitUp(MicroHabitRowViewModel item, bool pendingSection)
    {
        var section = (pendingSection ? OrderedPending : OrderedCompleted).ToList();
        var index = section.FindIndex(x => x.Id == item.Id);
        if (index <= 0)
            return;

        var other = section[index - 1];
        await repository.SwapOrderAsync(item.Id, other.Id);
        (item.Order, other.Order) = (other.Order, item.Order);
        StateHasChanged();
    }

    private async Task MoveHabitDown(MicroHabitRowViewModel item, bool pendingSection)
    {
        var section = (pendingSection ? OrderedPending : OrderedCompleted).ToList();
        var index = section.FindIndex(x => x.Id == item.Id);
        if (index < 0 || index >= section.Count - 1)
            return;

        var other = section[index + 1];
        await repository.SwapOrderAsync(item.Id, other.Id);
        (item.Order, other.Order) = (other.Order, item.Order);
        StateHasChanged();
    }

    private Task HandlePendingMoveUp(MicroHabitRowViewModel row) => MoveHabitUp(row, pendingSection: true);
    private Task HandlePendingMoveDown(MicroHabitRowViewModel row) => MoveHabitDown(row, pendingSection: true);
    private Task HandleCompletedMoveUp(MicroHabitRowViewModel row) => MoveHabitUp(row, pendingSection: false);
    private Task HandleCompletedMoveDown(MicroHabitRowViewModel row) => MoveHabitDown(row, pendingSection: false);

    private void OnSortFieldChanged(TodoSortField value)
    {
        _sortField = value;
        StateHasChanged();
    }

    private void OnSortDescendingChanged(bool value) => _sortDescending = value;

    private void OnFilterTagsChanged(List<string> tags)
    {
        _filterTags.Clear();
        foreach (var tag in tags)
            _filterTags.Add(tag);
        StateHasChanged();
    }

    private void ClearTagFilter()
    {
        _filterTags.Clear();
        StateHasChanged();
    }

    private bool RowFilter(MicroHabitRowViewModel item) =>
        string.IsNullOrWhiteSpace(_searchString) ||
        item.TaskName.Contains(_searchString, StringComparison.OrdinalIgnoreCase);
}
