using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Components.Controls;

public partial class MiniMonthCalendar : IDisposable
{
    [Inject] private DarkModeService DarkModeService { get; set; } = null!;
    [Inject] private ITagColorService TagColorService { get; set; } = null!;

    [Parameter] public IEnumerable<DateTime> CalendarCells { get; set; } = new List<DateTime>();
    [Parameter] public string[] WeekdayAbbreviations { get; set; } = [];
    [Parameter] public DateTime MonthAnchor { get; set; }
    [Parameter] public CalendarDataModel CalendarData { get; set; } = new();
    [Parameter] public DateTime? SelectedDate { get; set; }
    [Parameter] public EventCallback<DateTime> OnDaySelected { get; set; }

    protected override void OnInitialized()
    {
        DarkModeService.DarkModeChanged += OnDarkModeChanged;
    }

    private void OnDarkModeChanged(object? sender, EventArgs e) => InvokeAsync(StateHasChanged);

    private CellData GetCellData(DateTime cell) =>
        CalendarCellHelper.GetCellData(cell, MonthAnchor, SelectedDate, CalendarData);

    private async Task SelectDay(DateTime selectedDay)
    {
        if (OnDaySelected.HasDelegate) await OnDaySelected.InvokeAsync(selectedDay);
    }

    private string GetCellStyle(DateTime cell, bool inMonth, bool isSelected, bool isToday) =>
        CalendarCellHelper.GetBaseCellStyle(cell, inMonth, isSelected, isToday, DarkModeService.IsDarkMode);

    private string GetDayNumberStyle(bool isSelected, bool isToday, bool inMonth) =>
        CalendarCellHelper.GetDayNumberStyle(isSelected, isToday, inMonth, DarkModeService.IsDarkMode);

    private string GetIndicatorColor(CellData cellData, int index) =>
        CalendarCellHelper.GetIndicatorColor(cellData, index, TagColorService);

    public void Dispose()
    {
        DarkModeService.DarkModeChanged -= OnDarkModeChanged;
    }
}
