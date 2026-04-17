namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public sealed class DailyPlanPageViewModel
{
    // Constants
    public const int DefaultStartHour = 6;
    public const int DefaultEndHour = 24;
    public const double SwipeThreshold = 100;

    // View Configuration
    public int GridStartHour { get; set; } = DefaultStartHour;
    public int GridEndHour { get; set; } = DefaultEndHour;
    public bool IsCompactView { get; set; } = true;
    public bool IsThreeDayView { get; set; } = false;
    public bool IsMiniCalendarCollapsed { get; set; } = true;

    // Date State
    public DateTime CenterDate { get; set; } = DateTime.Today;
    public DateTime SelectedDate { get; set; } = DateTime.Today;

    // Mini Calendar Data
    public DateTime MonthAnchor { get; set; } = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    public IEnumerable<DateTime> CalendarCells { get; set; } = new List<DateTime>();
    public string[] WeekdayAbbreviations { get; set; } = Array.Empty<string>();

    // Animation State
    public string SlideAnimationClass { get; set; } = string.Empty;

    // Calendar Data
    public CalendarDataModel CalendarData { get; set; } = new();

    // Touch Gesture State
    public double TouchStartX { get; set; }

    public IEnumerable<DateTime> GetThreeDayDates()
    {
        if (!IsThreeDayView)
        {
            return new[] { SelectedDate };
        }

        var previousDay = CenterDate.AddDays(-1);
        var nextDay = CenterDate.AddDays(1);
        return new[] { previousDay, CenterDate, nextDay };
    }

    public void ToggleThreeDayView()
    {
        IsThreeDayView = !IsThreeDayView;
        if (IsThreeDayView)
        {
            CenterDate = SelectedDate;
        }
        else
        {
            SelectedDate = CenterDate;
        }
    }

    public void ToggleCompactView()
    {
        IsCompactView = !IsCompactView;
    }

    public void ToggleMiniCalendar()
    {
        IsMiniCalendarCollapsed = !IsMiniCalendarCollapsed;
    }

    public void ResetAnimation()
    {
        SlideAnimationClass = string.Empty;
    }

    public void ActivateAnimation()
    {
        SlideAnimationClass = "fade-animation";
    }

    public DateTime GetCurrentDisplayDate()
    {
        return IsThreeDayView ? CenterDate : SelectedDate;
    }

    public void SetDisplayDate(DateTime date)
    {
        if (IsThreeDayView)
        {
            CenterDate = date;
        }
        else
        {
            SelectedDate = date;
        }
    }

    public void UpdateMonthAnchor(DateTime newMonth)
    {
        MonthAnchor = new DateTime(newMonth.Year, newMonth.Month, 1);

        // Keep selected date within the new month
        var maxDayInMonth = DateTime.DaysInMonth(MonthAnchor.Year, MonthAnchor.Month);
        var newDay = Math.Min(SelectedDate.Day, maxDayInMonth);
        SelectedDate = new DateTime(MonthAnchor.Year, MonthAnchor.Month, newDay);
    }
}
