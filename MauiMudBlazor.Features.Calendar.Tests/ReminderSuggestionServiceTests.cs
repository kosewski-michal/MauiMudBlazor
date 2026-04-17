using MauiMudBlazor.Features.Calendar.Reminders;

namespace MauiMudBlazor.Features.Calendar.Tests;

public sealed class ReminderSuggestionServiceTests
{
    private readonly ReminderSuggestionService _service = new();

    [Fact]
    public void CreateNext_WithEmpty_Returns0DaysAnd6Am()
    {
        var result = _service.CreateNext([]);

        Assert.Equal(0, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(6), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_WithEventTime_Empty_Returns15MinutesBefore()
    {
        var result = _service.CreateNext([], eventStartTime: TimeSpan.FromHours(11));

        Assert.Equal(0, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(45)), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_WithEventTime_AfterFifteenBefore_ReturnsSameDayDefault()
    {
        var existing = new[]
        {
            new ReminderConfiguration
            {
                OffsetDays = 0,
                TimeOfDay = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(45))
            }
        };

        var result = _service.CreateNext(
            existing,
            defaultNotificationTime: TimeSpan.FromHours(6).Add(TimeSpan.FromMinutes(37)),
            eventStartTime: TimeSpan.FromHours(11));

        Assert.Equal(0, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(6).Add(TimeSpan.FromMinutes(37)), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_WithEventTime_AfterSameDayReminders_ReturnsNextDayOffset()
    {
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(45)) },
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(
            existing,
            defaultNotificationTime: TimeSpan.FromHours(6),
            eventStartTime: TimeSpan.FromHours(11));

        Assert.Equal(1, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(6), result.TimeOfDay);
    }

    [Fact]
    public void FormatOffsetDescription_ReturnsPolishDescriptions()
    {
        Assert.Equal("Tego samego dnia", ReminderSuggestionService.FormatOffsetDescription(0));
        Assert.Equal("1 dzień wcześniej", ReminderSuggestionService.FormatOffsetDescription(1));
        Assert.Equal("3 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(3));
        Assert.Equal("7 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(7));
        Assert.Equal("14 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(14));
        Assert.Equal("30 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(30));
        Assert.Equal("90 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(90));
        Assert.Equal("180 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(180));
        Assert.Equal("365 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(365));
    }

    [Fact]
    public void FormatOffsetDescription_WithCustomOffset_ReturnsGenericDescription()
    {
        Assert.Equal("42 dni wcześniej", ReminderSuggestionService.FormatOffsetDescription(42));
    }

    [Fact]
    public void FormatOffsetDescription_WithPositiveOffset_ReturnsLaterDescription()
    {
        Assert.Equal("5 dni później", ReminderSuggestionService.FormatOffsetDescription(-5));
    }

    [Fact]
    public void GetNextSuggestedOffsetValue_ReturnsNextOffset()
    {
        var existing = new[] { new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) } };
        
        var result = _service.GetNextSuggestedOffsetValue(existing);
        
        Assert.Equal(1, result);
    }

    [Fact]
    public void CreateNext_With0_Returns1DayAnd6Am()
    {
        var existing = new[] { new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) } };

        var result = _service.CreateNext(existing);

        Assert.Equal(1, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(6), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_With0And1_Returns3DaysAnd6Pm()
    {
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 1, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(existing);

        Assert.Equal(3, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(18), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_With0And1_UsesConfiguredAdvanceTime()
    {
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 1, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(
            existing,
            advanceNotificationTime: TimeSpan.FromHours(17).Add(TimeSpan.FromMinutes(30)));

        Assert.Equal(3, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(17).Add(TimeSpan.FromMinutes(30)), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_With0And1And3_Returns7DaysAnd6Pm()
    {
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 1, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 3, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(existing);

        Assert.Equal(7, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(18), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_WithCustomOffsets_ReturnsNextSuggestedWith18Pm()
    {
        // Gdy mamy offsety: 0, 1, 7 (z sekwencji)
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 1, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 7, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(existing);

        // Następny z sekwencji to 3
        Assert.Equal(3, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(18), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_WithCustomOffsetsFollowingSequence_Returns3DaysAnd6Pm()
    {
        // Test z dokumentacji - offsety następują po sobie w sekwencji
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 1, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(existing);

        Assert.Equal(3, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(18), result.TimeOfDay);
    }

    [Fact]
    public void CreateNext_MaxValueOutOfSequence_ReturnsNextSuggestedWith18Pm()
    {
        // Gdy mamy offsety poza sekwencją: 0, 5 (nie w sekwencji), 15 (nie w sekwencji)
        var existing = new[]
        {
            new ReminderConfiguration { OffsetDays = 0, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 5, TimeOfDay = TimeSpan.FromHours(6) },
            new ReminderConfiguration { OffsetDays = 15, TimeOfDay = TimeSpan.FromHours(6) }
        };

        var result = _service.CreateNext(existing);

        // Z sekwencji: pierwszy wolny to 1
        Assert.Equal(1, result.OffsetDays);
        Assert.Equal(TimeSpan.FromHours(6), result.TimeOfDay);
    }
}

