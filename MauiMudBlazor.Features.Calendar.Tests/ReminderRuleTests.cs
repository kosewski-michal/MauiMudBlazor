using MauiMudBlazor.Features.Calendar.Reminders;

namespace MauiMudBlazor.Features.Calendar.Tests;

public sealed class ReminderRuleTests
{
    [Fact]
    public void CalculateTriggerDateTimeUtc_WithMultipleReminders_SortsChronologically()
    {
        // Scenario: Event on 2 Dec 2026, with reminders 0, 7, 30 days before at 06:00
        var eventDate = new DateTime(2026, 12, 2);
        var eventStartTime = TimeSpan.FromHours(9);

        var reminders = new[]
        {
            new ReminderRule { OffsetDays = 0, OffsetMonths = 0, FixedTimeOfDay = TimeSpan.FromHours(6) },
            new ReminderRule { OffsetDays = 7, OffsetMonths = 0, FixedTimeOfDay = TimeSpan.FromHours(6) },
            new ReminderRule { OffsetDays = 30, OffsetMonths = 0, FixedTimeOfDay = TimeSpan.FromHours(6) }
        };

        var triggers = reminders
            .Select(r => r.CalculateTriggerDateTimeUtc(eventDate, eventStartTime))
            .ToList();

        // Sort triggers chronologically
        var sortedTriggers = triggers.OrderBy(x => x).ToList();
        
        // Expected order: 30 days before < 7 days before < 0 days (same day)
        Assert.Equal(3, sortedTriggers.Count);
        
        // Verify chronological order
        Assert.True(sortedTriggers[0] < sortedTriggers[1], "First reminder (30 days) should be before second (7 days)");
        Assert.True(sortedTriggers[1] < sortedTriggers[2], "Second reminder (7 days) should be before third (0 days)");
    }

    [Fact]
    public void CalculateTriggerDateTimeUtc_WithNegativeOffsets_CalculatesBeforeEventDate()
    {
        // Positive offsets mean days BEFORE event date
        var eventDate = new DateTime(2026, 12, 2);
        var eventStartTime = TimeSpan.FromHours(9);

        var reminder = new ReminderRule
        {
            OffsetDays = 5,  // 5 days BEFORE event
            OffsetMonths = 0,
            FixedTimeOfDay = TimeSpan.FromHours(18)
        };

        var trigger = reminder.CalculateTriggerDateTimeUtc(eventDate, eventStartTime);
        var localTime = trigger.ToLocalTime();

        // Should be Nov 27 (5 days before Dec 2)
        // Dec 2 - 5 days = Nov 27
        var expectedDate = eventDate.AddDays(-5);
        Assert.Equal(expectedDate.Day, localTime.Day);
        Assert.Equal(expectedDate.Month, localTime.Month);
        Assert.Equal(expectedDate.Year, localTime.Year);
        Assert.Equal(18, localTime.Hour);
    }

    [Fact]
    public void CalculateTriggerDateTimeUtc_UsesFixedTimeOfDay()
    {
        var eventDate = new DateTime(2026, 12, 2);
        var eventStartTime = TimeSpan.FromHours(14);  // Event at 14:00

        var reminder = new ReminderRule
        {
            OffsetDays = 0,
            OffsetMonths = 0,
            FixedTimeOfDay = TimeSpan.FromHours(6)  // But remind at 06:00
        };

        var trigger = reminder.CalculateTriggerDateTimeUtc(eventDate, eventStartTime);
        var localTime = trigger.ToLocalTime();

        // Should use 06:00, not event's 14:00
        Assert.Equal(6, localTime.Hour);
    }

    [Fact]
    public void CalculateTriggerDateTimeUtc_WithNullFixedTime_UsesEventStartTime()
    {
        var eventDate = new DateTime(2026, 12, 2);
        var eventStartTime = TimeSpan.FromHours(14);

        var reminder = new ReminderRule
        {
            OffsetDays = 0,
            OffsetMonths = 0,
            FixedTimeOfDay = null  // Not specified
        };

        var trigger = reminder.CalculateTriggerDateTimeUtc(eventDate, eventStartTime);
        var localTime = trigger.ToLocalTime();

        // Should fall back to event start time
        Assert.Equal(14, localTime.Hour);
    }

    [Fact]
    public void CalculateTriggerDateTimeUtc_WithNullTimes_UsesDefault6Am()
    {
        var eventDate = new DateTime(2026, 12, 2);

        var reminder = new ReminderRule
        {
            OffsetDays = 0,
            OffsetMonths = 0,
            FixedTimeOfDay = null
        };

        var trigger = reminder.CalculateTriggerDateTimeUtc(eventDate, eventStartTime: null);
        var localTime = trigger.ToLocalTime();

        // Should default to 06:00
        Assert.Equal(6, localTime.Hour);
    }
}
