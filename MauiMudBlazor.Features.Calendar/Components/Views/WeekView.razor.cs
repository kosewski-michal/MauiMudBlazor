using MauiMudBlazor.Features.Calendar.Models.Presentation;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class WeekView
{
    [Parameter] public IEnumerable<DateTime> WeekDays { get; set; } = new List<DateTime>();
    [Parameter] public CalendarDataModel CalendarData { get; set; } = new();

    [Parameter] public DayDetailsCallbacksModel Callbacks { get; set; } = new();
    [Parameter] public EventCallback OnItemsChanged { get; set; }
    [Parameter] public EventCallback<DateTime> OnWeekChanged { get; set; }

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

    private async Task HandleWeekSwipeEnd(SwipeEventArgs args)
    {
        _fadeAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (args.SwipeDirection == SwipeDirection.LeftToRight)
        {
            // Swipe right - go to previous week
            var previousWeek = WeekDays.First().AddDays(-7);
            if (OnWeekChanged.HasDelegate)
                await OnWeekChanged.InvokeAsync(previousWeek);
        }
        else if (args.SwipeDirection == SwipeDirection.RightToLeft)
        {
            // Swipe left - go to next week
            var nextWeek = WeekDays.First().AddDays(7);
            if (OnWeekChanged.HasDelegate)
                await OnWeekChanged.InvokeAsync(nextWeek);
        }

        _fadeAnimationClass = "fade-animation";
        StateHasChanged();
    }

    #endregion
}
