using Microsoft.AspNetCore.Components.Web;

namespace MauiMudBlazor.Shared.Services;

/// <summary>
/// Handles swipe gesture detection for collapsible sections.
/// </summary>
public sealed class SwipeGestureHandler
{
    private double _touchStartY;
    private readonly double _swipeThreshold;

    public SwipeGestureHandler(double swipeThreshold = 100)
    {
        _swipeThreshold = swipeThreshold;
    }

    public void OnTouchStart(TouchEventArgs e)
    {
        _touchStartY = e.Touches[0].ClientY;
    }

    /// <summary>
    /// Processes touch end and returns swipe direction result.
    /// </summary>
    /// <returns>1 for swipe down (expand), -1 for swipe up (collapse), 0 for no swipe</returns>
    public int OnTouchEnd(TouchEventArgs e)
    {
        var touchEndY = e.ChangedTouches[0].ClientY;
        var diff = touchEndY - _touchStartY;

        if (Math.Abs(diff) <= _swipeThreshold)
            return 0;

        // Swipe up (negative diff) - collapse
        // Swipe down (positive diff) - expand
        return diff < 0 ? -1 : 1;
    }
}
