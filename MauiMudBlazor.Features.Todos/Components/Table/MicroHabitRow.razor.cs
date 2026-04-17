using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Services;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Todos.Components.Table;

public partial class MicroHabitRow
{
    [Inject] private ITagColorService TagColors { get; set; } = null!;
    [Inject] private IAudioService AudioService { get; set; } = null!;
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;

    [Parameter] public MicroHabitRowViewModel Item { get; set; } = null!;
    [Parameter] public bool ShowReorder { get; set; }
    [Parameter] public bool IsFirst { get; set; }
    [Parameter] public bool IsLast { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnDoneChanged { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnEdit { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnDelete { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnMoveUp { get; set; }
    [Parameter] public EventCallback<MicroHabitRowViewModel> OnMoveDown { get; set; }

    private string TaskClass => Item.IsDone ? "todo-task-name todo-task-completed" : "todo-task-name";
    private string RenewalIntervalLabel => MicroHabitViewModelMapper.GetRenewalIntervalLabel(Item.RenewalIntervalDays);
    private string RenewalStatusLabel => MicroHabitViewModelMapper.GetRenewalStatusLabel(Item);
    private string TimeWindowDisplay => MicroHabitViewModelMapper.GetTimeWindowDisplay(Item);

    private async Task HandleStatusChanged(bool newValue)
    {
        await AudioService.PlaySoftClickSoundAsync();
        await OnDoneChanged.InvokeAsync(Item);
    }

    private Task HandleEdit() => OnEdit.InvokeAsync(Item);
    private Task HandleDelete() => OnDelete.InvokeAsync(Item);
    private Task HandleMoveUp() => OnMoveUp.InvokeAsync(Item);
    private Task HandleMoveDown() => OnMoveDown.InvokeAsync(Item);

    private string GetRowStyle() => MicroHabitTableHelper.GetRowStyle(Item, DarkModeService);
    private MudBlazor.Color GetPriorityColor() => MicroHabitTableHelper.GetPriorityColor(Item);
    private string GetPriorityLabel() => MicroHabitTableHelper.GetPriorityLabel(Item);
}
