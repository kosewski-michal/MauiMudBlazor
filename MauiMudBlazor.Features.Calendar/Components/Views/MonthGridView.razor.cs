using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MauiMudBlazor.Features.Calendar.Components.Views;

public partial class MonthGridView
{
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;


    [Parameter] public IEnumerable<DateTime> CalendarCells { get; set; } = new List<DateTime>();

    [Parameter] public string[] WeekdayAbbreviations { get; set; } = [];

    [Parameter] public DateTime MonthAnchor { get; set; }

    [Parameter] public CalendarDataModel CalendarData { get; set; } = new();

    [Parameter] public DateTime? SelectedDay { get; set; }

    [Parameter] public DayDetailsCallbacksModel Callbacks { get; set; } = new();
    [Parameter] public EventCallback OnItemsChanged { get; set; }
    [Parameter] public EventCallback<DateTime?> OnDaySelected { get; set; }
    [Parameter] public EventCallback<DateTime> OnMonthChanged { get; set; }

    // Animation support
    private string _fadeAnimationClass = string.Empty;

    private CellData GetCellData(DateTime cell) =>
        CalendarCellHelper.GetCellData(cell, MonthAnchor, SelectedDay, CalendarData);

    protected override void OnInitialized()
    {
        DarkModeService.DarkModeChanged += OnDarkModeChanged;
    }

    private void OnDarkModeChanged(object? sender, EventArgs e)
    {
        StateHasChanged();
    }

    private async Task SelectDay(DateTime selectedDay)
    {
        if (OnDaySelected.HasDelegate) await OnDaySelected.InvokeAsync(selectedDay);
    }


    private string GetCellStyle(DateTime cell, bool inMonth, bool isSelected, bool isToday)
    {
        var baseStyle = CalendarCellHelper.GetBaseCellStyle(cell, inMonth, isSelected, isToday, DarkModeService.IsDarkMode);
        var additionalStyles = new List<string>();

        if (isToday)
        {
            additionalStyles.Add("box-shadow: 0 0 8px rgba(189, 147, 249, 0.5);");
        }
        else if (!isSelected)
        {
            if (DarkModeService.IsDarkMode) additionalStyles.Add("box-shadow: 0 0 6px rgba(255, 255, 255, 0.3);");
        }

        additionalStyles.Add("padding: 2px;");
        additionalStyles.Add("min-height: 60px;");
        additionalStyles.Add("cursor: pointer;");
        additionalStyles.Add("transition: all 0.2s;");
        additionalStyles.Add("border-radius: 8px;");

        return $"{baseStyle} {string.Join(" ", additionalStyles)}";
    }

    private string GetDayNumberStyle(bool isSelected, bool isToday, bool inMonth) =>
        CalendarCellHelper.GetDayNumberStyle(isSelected, isToday, inMonth, DarkModeService.IsDarkMode);

    #region Swipe Gesture Handlers

    private async Task HandleCalendarSwipeEnd(SwipeEventArgs args)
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
