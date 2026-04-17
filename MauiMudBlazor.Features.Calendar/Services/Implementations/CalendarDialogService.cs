using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Dialogs;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Shared.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public class CalendarDialogService(IDialogService dialogService)
    : ICalendarDialogService
{
    private static readonly DialogOptions DialogOptions = new()
    {
        CloseOnEscapeKey = false,
        FullScreen = true,
        CloseButton = false,
        BackdropClick = false
    };


    public Task<bool> OpenNewEventAsync(DateTime dayLocal)
    {
        var date = dayLocal.ToLocalTime().Date;
        return ShowAsync<CalendarEventDialog>(
            AppLabels.EventDialogTitle,
            new DialogParameters { [nameof(CalendarEventDialog.InitialDate)] = date });
    }

    public Task<bool> OpenNewEventAsync(DateTime dayLocal, TimeSpan? startTime)
    {
        var date = dayLocal.ToLocalTime().Date;
        return ShowAsync<CalendarEventDialog>(
            AppLabels.EventDialogTitle,
            new DialogParameters
            {
                [nameof(CalendarEventDialog.InitialDate)] = date,
                [nameof(CalendarEventDialog.InitialTime)] = startTime
            });
    }

    public Task<bool> OpenEventEditorAsync(CalendarEvent eventToEdit)
    {
        var parameters = new DialogParameters
        {
            [nameof(CalendarEventDialog.EditingEvent)] = eventToEdit,
            [nameof(CalendarEventDialog.InitialDate)] = eventToEdit.StartsAtUtc.ToLocalTime().Date
        };
        return ShowAsync<CalendarEventDialog>(AppLabels.EventDialogEditTitle, parameters);
    }

    private async Task<bool> ShowAsync<T>(string title, DialogParameters parameters) where T : IComponent
    {
        var dialog = await dialogService.ShowAsync<T>(title, parameters, DialogOptions);
        var result = await dialog.Result;
        return result is { Canceled: false };
    }
}
