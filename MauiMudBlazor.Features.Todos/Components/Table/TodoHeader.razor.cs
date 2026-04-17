using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Todos.Components.Table;

public partial class TodoHeader
{
    [Parameter] public bool ShowArchived { get; set; }
    [Parameter] public EventCallback OnShowArchivedTasks { get; set; }
    [Parameter] public EventCallback OnShowCurrentTasks { get; set; }
    [Parameter] public EventCallback OnAddTask { get; set; }
}
