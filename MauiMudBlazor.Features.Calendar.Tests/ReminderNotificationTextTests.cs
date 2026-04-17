using MauiMudBlazor.Services.Notifications;

namespace MauiMudBlazor.Features.Calendar.Tests;

public sealed class ReminderNotificationTextTests
{
    [Fact]
    public void Build_UsesTitleAndAppendsDescription()
    {
        var trigger = new DateTime(2026, 11, 22, 10, 0, 0, DateTimeKind.Utc);
        var starts = trigger.AddMinutes(15);

        var (title, description) = ReminderNotificationText.Build(
            "Spotkanie",
            "Sala A",
            starts,
            trigger,
            isAllDay: false);

        Assert.Equal("Przypomnienie: Spotkanie", title);
        Assert.Contains("Sala A", description);
        Assert.StartsWith("Wydarzenie będzie za", description);
    }

    [Fact]
    public void FormatLeading_FifteenMinutes_TimedIncludesClock()
    {
        var trigger = new DateTime(2026, 11, 22, 18, 15, 0, DateTimeKind.Local);
        var starts = new DateTime(2026, 11, 22, 18, 30, 0, DateTimeKind.Local);

        var text = ReminderNotificationText.FormatLeadingSentence(
            starts, trigger, TimeSpan.FromMinutes(15), isAllDay: false);

        Assert.Equal("Wydarzenie będzie za 15 minut o 18:30.", text);
    }

    [Fact]
    public void FormatLeading_SameDayThreeHours_TimedIncludesClock()
    {
        var trigger = new DateTime(2026, 11, 22, 15, 0, 0, DateTimeKind.Local);
        var starts = new DateTime(2026, 11, 22, 18, 0, 0, DateTimeKind.Local);

        var text = ReminderNotificationText.FormatLeadingSentence(
            starts, trigger, TimeSpan.FromHours(3), isAllDay: false);

        Assert.Equal("Wydarzenie będzie dziś za 3 godziny o 18:00.", text);
    }

    [Fact]
    public void FormatLeading_Tomorrow_Timed()
    {
        var trigger = new DateTime(2026, 11, 22, 8, 0, 0, DateTimeKind.Local);
        var starts = new DateTime(2026, 11, 23, 9, 30, 0, DateTimeKind.Local);

        var text = ReminderNotificationText.FormatLeadingSentence(
            starts, trigger, starts - trigger, isAllDay: false);

        Assert.Equal("Wydarzenie będzie jutro o 09:30.", text);
    }

    [Fact]
    public void FormatLeading_ThreeDays_Timed()
    {
        var trigger = new DateTime(2026, 11, 22, 8, 0, 0, DateTimeKind.Local);
        var starts = new DateTime(2026, 11, 25, 14, 0, 0, DateTimeKind.Local);

        var text = ReminderNotificationText.FormatLeadingSentence(
            starts, trigger, starts - trigger, isAllDay: false);

        Assert.Equal("Wydarzenie będzie za 3 dni o 14:00.", text);
    }

    [Fact]
    public void FormatLeading_TenDays_AllDay_NoClock()
    {
        var trigger = new DateTime(2026, 11, 22, 8, 0, 0, DateTimeKind.Local);
        var starts = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Local);

        var text = ReminderNotificationText.FormatLeadingSentence(
            starts, trigger, starts - trigger, isAllDay: true);

        Assert.Equal("Wydarzenie będzie 02.12.2026.", text);
    }

    [Theory]
    [InlineData(1, "minutę")]
    [InlineData(2, "minuty")]
    [InlineData(5, "minut")]
    [InlineData(22, "minuty")]
    [InlineData(25, "minut")]
    public void PolishPlural_Minutes(int n, string expected)
    {
        Assert.Equal(expected, ReminderNotificationText.PolishPlural(n, "minutę", "minuty", "minut"));
    }
}
