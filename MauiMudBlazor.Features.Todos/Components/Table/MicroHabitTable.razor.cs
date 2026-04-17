using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Todos.Components.Table;

public partial class MicroHabitTable
{
    [Parameter] public IEnumerable<MicroHabitRowViewModel> Items { get; set; } = [];
    [Parameter] public string NoRecordsMessage { get; set; } = AppLabels.TodoNoRecords;
    [Parameter] public bool ShowReorder { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnDoneChanged { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnEdit { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnDelete { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnMoveUp { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnMoveDown { get; set; }
    [Parameter] public Func<MicroHabitRowViewModel, bool>? RowFilter { get; set; }

    private List<MicroHabitRowViewModel> VisibleItemsList =>
        RowFilter is { } predicate ? Items.Where(predicate).ToList() : Items.ToList();

    private Task HandleDoneChanged(MicroHabitRowViewModel row) => OnDoneChanged.InvokeAsync(row);
    private Task HandleEdit(MicroHabitRowViewModel row) => OnEdit.InvokeAsync(row);
    private Task HandleDelete(MicroHabitRowViewModel row) => OnDelete.InvokeAsync(row);
    private Task HandleMoveUp(MicroHabitRowViewModel row) => OnMoveUp.InvokeAsync(row);
    private Task HandleMoveDown(MicroHabitRowViewModel row) => OnMoveDown.InvokeAsync(row);
}
