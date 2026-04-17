using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Todos.Components.Table;

public partial class TodoRow
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;
    [Inject] private IAudioService AudioService { get; set; } = null!;
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;

    [Parameter] public TodoRowViewModel Item { get; set; } = null!;
    [Parameter] public EventCallback<TodoRowViewModel> OnDoneChanged { get; set; }
    [Parameter] public EventCallback<TodoRowViewModel> OnEdit { get; set; }
    [Parameter] public EventCallback<TodoRowViewModel> OnDelete { get; set; }

    private string TaskClass => Item.IsDone ? "todo-task-name todo-task-completed" : "todo-task-name";

    private async Task HandleStatusChanged(bool newValue)
    {
        await AudioService.PlaySoftClickSoundAsync();
        await OnDoneChanged.InvokeAsync(Item);
    }

    private async Task HandleEdit()
    {
        await OnEdit.InvokeAsync(Item);
    }

    private async Task HandleDelete()
    {
        await OnDelete.InvokeAsync(Item);
    }

    private string GetRowStyle()
    {
        return TodoTableHelper.GetRowStyle(Item, DarkModeService);
    }

    private Color GetPriorityColor()
    {
        return TodoTableHelper.GetPriorityColor(Item);
    }

    private string GetPriorityLabel()
    {
        return TodoTableHelper.GetPriorityLabel(Item);
    }

    private string GetDeadlineDisplay()
    {
        return TodoTableHelper.GetDeadlineDisplay(Item);
    }
}
