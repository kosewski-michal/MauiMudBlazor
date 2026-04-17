using MauiMudBlazor.Features.Calendar.Models.Presentation;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class MonthVerticalView
{
    [Parameter] public IEnumerable<DateTime> MonthDays { get; set; } = new List<DateTime>();
    [Parameter] public DateTime MonthAnchor { get; set; }
    [Parameter] public CalendarDataModel CalendarData { get; set; } = new();

    [Parameter] public DayDetailsCallbacksModel Callbacks { get; set; } = new();
    [Parameter] public EventCallback OnItemsChanged { get; set; }
    [Parameter] public EventCallback<DateTime> OnMonthChanged { get; set; }

    // Animation support
    private string _fadeAnimationClass = string.Empty;

    private DayDetailsViewModel CreateDayModel(DateTime day) => new()
    {
        SelectedDay = day,
        ShowCloseButton = false,
        EnableSwipeNavigation = false,
        Compact = true,
        CalendarData = CalendarData
    };

    #region Swipe Gesture Handlers

    private async Task HandleMonthSwipeEnd(SwipeEventArgs args)
    {
        _fadeAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (args.SwipeDirection == SwipeDirection.LeftToRight)
        {
            // Swipe right - go to previous month
            var previousMonth = MonthAnchor.AddMonths(-1);
            if (OnMonthChanged.HasDelegate)
                await OnMonthChanged.InvokeAsync(previousMonth);
        }
        else if (args.SwipeDirection == SwipeDirection.RightToLeft)
        {
            // Swipe left - go to next month
            var nextMonth = MonthAnchor.AddMonths(1);
            if (OnMonthChanged.HasDelegate)
                await OnMonthChanged.InvokeAsync(nextMonth);
        }

        _fadeAnimationClass = "fade-animation";
        StateHasChanged();
    }

    #endregion
}
