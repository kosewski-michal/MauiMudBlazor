using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Todos.Models;
using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Todos.Services;

public static class MicroHabitViewModelMapper
{
    public static MicroHabitRowViewModel MapToViewModel(MicroHabit entity)
    {
        return new MicroHabitRowViewModel
        {
            Id = entity.Id,
            TaskName = entity.TaskName,
            Priority = entity.Priority,
            IsDone = entity.IsDone,
            Order = entity.Order,
            CreatedAtUtc = entity.CreatedAtUtc,
            UpdatedAtUtc = entity.UpdatedAtUtc,
            RenewalIntervalDays = entity.RenewalIntervalDays,
            LastCompletedAtUtc = entity.LastCompletedAtUtc,
            TimeWindowStart = entity.TimeWindowStart,
            TimeWindowEnd = entity.TimeWindowEnd,
            Tags = entity.MicroHabitTags.OrderBy(t => t.Tag).Select(t => t.Tag).ToList()
        };
    }

    public static string GetRenewalIntervalLabel(int days) =>
        days == 1 ? AppLabels.MicroHabitRenewalDaily : string.Format(AppLabels.MicroHabitRenewalEveryNDays, days);

    public static string GetRenewalStatusLabel(MicroHabitRowViewModel item)
    {
        if (!item.IsDone || !item.LastCompletedAtUtc.HasValue)
            return string.Empty;

        if (item.IsRenewalDue)
            return AppLabels.MicroHabitRenewalReady;

        var nextDue = item.NextDueUtc!.Value.ToLocalTime();
        var daysLeft = (int)Math.Ceiling((nextDue - DateTime.Now).TotalDays);
        if (daysLeft <= 0)
            return AppLabels.MicroHabitRenewalReady;

        return daysLeft == 1
            ? AppLabels.MicroHabitRenewalInOneDay
            : string.Format(AppLabels.MicroHabitRenewalInNDays, daysLeft);
    }

    public static string GetTimeWindowDisplay(MicroHabitRowViewModel item)
    {
        if (!item.TimeWindowStart.HasValue)
            return string.Empty;

        var start = item.TimeWindowStart.Value.ToString(@"hh\:mm");
        if (!item.TimeWindowEnd.HasValue)
            return start;

        return $"{start}\u2013{item.TimeWindowEnd.Value:hh\\:mm}";
    }
}
