using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public sealed class DailyPlanDialogService
{
    private readonly ICalendarDialogService _calendarDialogService;
    private readonly IDialogService _dialogService;
    private readonly ICalendarEventService _calendarEventService;

    public DailyPlanDialogService(
        ICalendarDialogService calendarDialogService,
        IDialogService dialogService,
        ICalendarEventService calendarEventService)
    {
        _calendarDialogService = calendarDialogService;
        _dialogService = dialogService;
        _calendarEventService = calendarEventService;
    }

    public async Task<bool> OpenEventDialogAsync(
        DateTime selectedDate,
        TimeSpan? timeSlot = null,
        CalendarEvent? eventToEdit = null,
        bool isAllDay = false)
    {
        var ok = eventToEdit is not null
            ? await _calendarDialogService.OpenEventEditorAsync(eventToEdit)
            : isAllDay
                ? await _calendarDialogService.OpenNewEventAsync(selectedDate)
                : await _calendarDialogService.OpenNewEventAsync(selectedDate, timeSlot);

        return ok;
    }

    public async Task<bool> ConfirmDeleteEventAsync(CalendarEvent ev)
    {
        var confirm = await _dialogService.ShowMessageBox(
            AppLabels.ActionDelete,
            AppLabels.MessageConfirmDeleteEvent,
            AppLabels.ActionDelete,
            cancelText: AppLabels.ActionCancel);

        if (confirm == true)
        {
            await _calendarEventService.DeleteEventAsync(ev.Id);
            return true;
        }

        return false;
    }
}
