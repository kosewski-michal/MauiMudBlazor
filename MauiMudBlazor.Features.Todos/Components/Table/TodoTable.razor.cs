using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Todos.Components.Table;

public partial class TodoTable
{
    [Inject] private IAudioService AudioService { get; set; } = null!;

    [Parameter] public IEnumerable<TodoRowViewModel> Items { get; set; } = new List<TodoRowViewModel>();

    [Parameter] public string NoRecordsMessage { get; set; } = AppLabels.TodoNoRecords;

    [Parameter] public bool ShowCreatedDate { get; set; }

    [Parameter] public EventCallback<TodoRowViewModel> OnDoneChanged { get; set; }

    [Parameter] public EventCallback<TodoRowViewModel> OnEdit { get; set; }

    [Parameter] public EventCallback<TodoRowViewModel> OnDelete { get; set; }

    [Parameter] public Func<TodoRowViewModel, bool>? RowFilter { get; set; }

    private IEnumerable<TodoRowViewModel> VisibleItems =>
        RowFilter is { } predicate ? Items.Where(predicate) : Items;

    private async Task HandleDoneChanged(TodoRowViewModel row)
    {
        await OnDoneChanged.InvokeAsync(row);
    }

    private async Task HandleEdit(TodoRowViewModel row)
    {
        await OnEdit.InvokeAsync(row);
    }

    private async Task HandleDelete(TodoRowViewModel row)
    {
        await OnDelete.InvokeAsync(row);
    }
}
