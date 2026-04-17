using MauiMudBlazor.Features.Calendar.Models.Presentation;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class DayDetailsView
{
    [Parameter] public DayDetailsViewModel Model { get; set; } = new();
    [Parameter] public DayDetailsCallbacksModel Callbacks { get; set; } = new();

    private string _fadeAnimationClass = string.Empty;

    private async Task HandleSwipeEnd(SwipeEventArgs args)
    {
        _fadeAnimationClass = string.Empty;
        StateHasChanged();
        await Task.Delay(10);

        if (args.SwipeDirection == SwipeDirection.LeftToRight)
        {
            var previousDay = Model.SelectedDay.AddDays(-1);
            if (Callbacks.OnDayChanged.HasDelegate)
                await Callbacks.OnDayChanged.InvokeAsync(previousDay);
        }
        else if (args.SwipeDirection == SwipeDirection.RightToLeft)
        {
            var nextDay = Model.SelectedDay.AddDays(1);
            if (Callbacks.OnDayChanged.HasDelegate)
                await Callbacks.OnDayChanged.InvokeAsync(nextDay);
        }

        _fadeAnimationClass = "fade-animation";
        StateHasChanged();
    }
}
