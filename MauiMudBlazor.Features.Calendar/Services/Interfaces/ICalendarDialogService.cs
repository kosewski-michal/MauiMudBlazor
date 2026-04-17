using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Features.Calendar.Services.Interfaces;

public interface ICalendarDialogService
{
    Task<bool> OpenNewEventAsync(DateTime dayLocal);

    Task<bool> OpenNewEventAsync(DateTime dayLocal, TimeSpan? startTime);

    Task<bool> OpenEventEditorAsync(CalendarEvent eventToEdit);
}
