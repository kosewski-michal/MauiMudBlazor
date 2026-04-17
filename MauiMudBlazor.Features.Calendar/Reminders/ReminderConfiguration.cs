namespace MauiMudBlazor.Features.Calendar.Reminders;

public sealed record ReminderConfiguration
{
    public int OffsetDays { get; set; }

    public TimeSpan TimeOfDay { get; set; }
}
