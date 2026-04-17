using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Reminders;

/// <summary>
/// Service for suggesting and formatting reminder configurations.
/// </summary>
public sealed class ReminderSuggestionService
{
    private static readonly int[] SuggestedOffsets =
    [
        0,
        1,
        3,
        7,
        14,
        30,
        90,
        180,
        365
    ];

    public ReminderConfiguration CreateNext(
        IReadOnlyList<ReminderConfiguration> existing,
        TimeSpan? defaultNotificationTime = null,
        TimeSpan? eventStartTime = null,
        TimeSpan? advanceNotificationTime = null)
    {
        var morningTime = ClampTimeOfDay(defaultNotificationTime ?? TimeSpan.FromHours(6));
        var eveningTime = ClampTimeOfDay(advanceNotificationTime ?? TimeSpan.FromHours(18));

        // Timed event: first = 15 minutes before start; next same-day = default notification time
        if (eventStartTime is { } startTime)
        {
            if (existing.Count == 0)
            {
                var fifteenBefore = startTime - TimeSpan.FromMinutes(15);
                return new ReminderConfiguration
                {
                    OffsetDays = 0,
                    TimeOfDay = fifteenBefore >= TimeSpan.Zero ? fifteenBefore : TimeSpan.Zero
                };
            }

            var hasSameDayDefault = existing.Any(r =>
                r.OffsetDays == 0 && r.TimeOfDay == morningTime);

            if (!hasSameDayDefault)
            {
                return new ReminderConfiguration
                {
                    OffsetDays = 0,
                    TimeOfDay = morningTime
                };
            }
        }
        else if (existing.Count == 0)
        {
            return new ReminderConfiguration
            {
                OffsetDays = 0,
                TimeOfDay = morningTime
            };
        }

        var existingOffsets = existing
            .Select(r => r.OffsetDays)
            .OrderBy(x => x)
            .ToList();

        var nextOffset = GetNextSuggestedOffset(existingOffsets);

        // Advance time for reminders 3+ days before event; default notification time for 0-2 days
        var timeOfDay = nextOffset >= 3
            ? eveningTime
            : morningTime;

        return new ReminderConfiguration
        {
            OffsetDays = nextOffset,
            TimeOfDay = timeOfDay
        };
    }

    private static TimeSpan ClampTimeOfDay(TimeSpan value)
    {
        var totalMinutes = (int)Math.Clamp(Math.Floor(value.TotalMinutes), 0, 23 * 60 + 59);
        return TimeSpan.FromMinutes(totalMinutes);
    }

    private static int GetNextSuggestedOffset(IReadOnlyList<int> existingOffsets)
    {
        if (existingOffsets.Count == 0)
            return 0;

        var existingSet = new HashSet<int>(existingOffsets);

        foreach (var suggested in SuggestedOffsets)
        {
            if (!existingSet.Contains(suggested))
                return suggested;
        }

        return SuggestedOffsets[^1];
    }

    /// <summary>
    /// Gets the next suggested offset for adding a reminder.
    /// </summary>
    public int GetNextSuggestedOffsetValue(
        IReadOnlyList<ReminderConfiguration> existing,
        TimeSpan? defaultNotificationTime = null,
        TimeSpan? eventStartTime = null,
        TimeSpan? advanceNotificationTime = null)
    {
        return CreateNext(existing, defaultNotificationTime, eventStartTime, advanceNotificationTime).OffsetDays;
    }

    /// <summary>
    /// Formats offset days as a human-readable description (e.g. "7 days earlier").
    /// </summary>
    public static string FormatOffsetDescription(int offsetDays)
    {
        return offsetDays switch
        {
            0 => AppLabels.ReminderOffsetSameDay,
            1 => AppLabels.ReminderOffsetOneDayEarlier,
            _ when offsetDays < 0 => string.Format(AppLabels.ReminderOffsetDaysLater, -offsetDays),
            _ => string.Format(AppLabels.ReminderOffsetDaysEarlier, offsetDays)
        };
    }
}
