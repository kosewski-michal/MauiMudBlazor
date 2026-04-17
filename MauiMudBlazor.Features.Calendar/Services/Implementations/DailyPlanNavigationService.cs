using MauiMudBlazor.Features.Calendar.Models.Presentation;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public sealed class DailyPlanNavigationService
{
    public async Task NavigateToPreviousDayAsync(
        DailyPlanPageViewModel viewModel,
        Func<Task> onStateChanged,
        Func<Task> onLoadData)
    {
        await ExecuteWithAnimationAsync(viewModel, onStateChanged, () =>
        {
            if (viewModel.IsThreeDayView)
            {
                viewModel.CenterDate = viewModel.CenterDate.AddDays(-1);
            }
            else
            {
                viewModel.SelectedDate = viewModel.SelectedDate.AddDays(-1);
            }
            return Task.CompletedTask;
        }, onLoadData);
    }

    public async Task NavigateToNextDayAsync(
        DailyPlanPageViewModel viewModel,
        Func<Task> onStateChanged,
        Func<Task> onLoadData)
    {
        await ExecuteWithAnimationAsync(viewModel, onStateChanged, () =>
        {
            if (viewModel.IsThreeDayView)
            {
                viewModel.CenterDate = viewModel.CenterDate.AddDays(1);
            }
            else
            {
                viewModel.SelectedDate = viewModel.SelectedDate.AddDays(1);
            }
            return Task.CompletedTask;
        }, onLoadData);
    }

    public async Task NavigateToDateAsync(
        DateTime targetDate,
        DailyPlanPageViewModel viewModel,
        Func<Task> onStateChanged,
        Func<Task> onLoadData)
    {
        var currentDate = viewModel.IsThreeDayView ? viewModel.CenterDate.Date : viewModel.SelectedDate.Date;

        if (targetDate.Date == currentDate)
            return;

        await ExecuteWithAnimationAsync(viewModel, onStateChanged, () =>
        {
            if (viewModel.IsThreeDayView)
            {
                viewModel.CenterDate = targetDate;
            }
            else
            {
                viewModel.SelectedDate = targetDate;
            }
            return Task.CompletedTask;
        }, onLoadData);
    }

    public async Task ChangeMonthAsync(
        DateTime newMonthAnchor,
        DailyPlanPageViewModel viewModel,
        Func<Task> onStateChanged,
        Func<Task> onLoadData,
        Func<Task> onLoadMonthData)
    {
        await ExecuteWithAnimationAsync(viewModel, onStateChanged, () =>
        {
            viewModel.UpdateMonthAnchor(newMonthAnchor);
            return Task.CompletedTask;
        }, async () =>
        {
            await onLoadData();
            await onLoadMonthData();
        });
    }

    private static async Task ExecuteWithAnimationAsync(
        DailyPlanPageViewModel viewModel,
        Func<Task> onStateChanged,
        Func<Task> changeState,
        Func<Task> onLoadData)
    {
        viewModel.ResetAnimation();
        await onStateChanged();
        await Task.Delay(10);

        await changeState();
        await onLoadData();

        viewModel.ActivateAnimation();
        await onStateChanged();
    }
}
