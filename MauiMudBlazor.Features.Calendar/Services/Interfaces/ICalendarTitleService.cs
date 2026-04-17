namespace MauiMudBlazor.Features.Calendar.Services.Interfaces;

public interface ICalendarTitleService
{
    string GetMonthTitle(DateTime monthAnchor);
    string GetWeekTitle(DateTime weekAnchor);
    DateTime GetInitialMonthAnchor();
    DateTime GetInitialWeekAnchor();
}
