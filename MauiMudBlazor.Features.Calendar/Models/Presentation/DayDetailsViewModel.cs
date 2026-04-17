namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public class DayDetailsViewModel
{
    // TODO: shrink this model and refactor
    public DateTime SelectedDay { get; set; }
    public bool ShowCloseButton { get; set; } = true;
    public bool ShowEventsLabel { get; set; } = true;
    public bool EnableSwipeNavigation { get; set; } = true;
    public bool Compact { get; set; }
    public CalendarDataModel CalendarData { get; set; } = new();
}
