using MauiMudBlazor.Features.Calendar.Models.Presentation;

namespace MauiMudBlazor.Features.Calendar.Services.Interfaces;

public interface ICalendarEventService
{
    Task<bool> SaveEventAsync(CalendarEventDialogViewModel viewModel);

    /// <summary>
    /// Cancels OS notification alarms for the event, then deletes it from the database.
    /// </summary>
    Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken = default);
}
