using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Components.Controls;

public partial class CalendarFilter
{
    public enum FilterType
    {
        Events,
        Notes,
        Todos
    }

    private bool _showEvents;
    private bool _showNotes;
    private bool _showTodos;


    [Parameter] public bool ShowEvents { get; set; } = true;
    [Parameter] public bool ShowNotes { get; set; } = true;
    [Parameter] public bool ShowTodos { get; set; } = true;
    [Parameter] public EventCallback<FilterType> OnFilterChanged { get; set; }

    protected override void OnParametersSet()
    {
        _showEvents = ShowEvents;
        _showNotes = ShowNotes;
        _showTodos = ShowTodos;
    }

    private void ToggleFilter(FilterType filterType)
    {
        switch (filterType)
        {
            case FilterType.Events:
                _showEvents = !_showEvents;
                break;
            case FilterType.Notes:
                _showNotes = !_showNotes;
                break;
            case FilterType.Todos:
                _showTodos = !_showTodos;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(filterType), filterType, null);
        }

        OnFilterChanged.InvokeAsync(filterType);
    }
}
