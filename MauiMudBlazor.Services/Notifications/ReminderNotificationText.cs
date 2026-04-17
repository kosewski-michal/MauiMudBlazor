using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Services.Notifications;

/// <summary>
/// Builds localized title/body for calendar reminder local notifications,
/// including relative time until the event and concrete start clock time when timed.
/// </summary>
public static class ReminderNotificationText
{
    public static (string Title, string Description) Build(
        string eventTitle,
        string? eventDescription,
        DateTime eventStartsAtUtc,
        DateTime triggerAtUtc,
        bool isAllDay)
    {
        var title = string.Format(AppLabels.ReminderNotificationTitle, eventTitle);

        var eventUtc = DateTime.SpecifyKind(eventStartsAtUtc, DateTimeKind.Utc);
        var triggerUtc = DateTime.SpecifyKind(triggerAtUtc, DateTimeKind.Utc);
        var eventLocal = eventUtc.ToLocalTime();
        var triggerLocal = triggerUtc.ToLocalTime();

        var leading = FormatLeadingSentence(
            eventLocal,
            triggerLocal,
            eventUtc - triggerUtc,
            isAllDay);

        if (string.IsNullOrWhiteSpace(eventDescription))
            return (title, leading);

        return (title, $"{leading}\n{eventDescription.Trim()}");
    }

    /// <summary>
    /// Formats the leading relative sentence. Exposed for unit tests with fixed local clocks.
    /// </summary>
    public static string FormatLeadingSentence(
        DateTime eventStartsLocal,
        DateTime triggerLocal,
        TimeSpan delayUtc,
        bool isAllDay)
    {
        var timeSuffix = isAllDay
            ? string.Empty
            : string.Format(AppLabels.ReminderAtTimeSuffix, eventStartsLocal.ToString("HH\\:mm"));

        if (delayUtc <= TimeSpan.Zero)
            return isAllDay
                ? AppLabels.ReminderSoonAllDay
                : string.Format(AppLabels.ReminderSoonTimed, timeSuffix);

        var calendarDays = (eventStartsLocal.Date - triggerLocal.Date).Days;

        if (calendarDays <= 0)
        {
            var totalMinutes = Math.Max(1, (int)Math.Round(delayUtc.TotalMinutes));
            if (totalMinutes < 60)
            {
                return string.Format(
                    AppLabels.ReminderInMinutes,
                    totalMinutes,
                    LocalPlural(totalMinutes, AppLabels.PluralMinuteOne, AppLabels.PluralMinuteFew, AppLabels.PluralMinuteMany),
                    timeSuffix);
            }

            return string.Format(AppLabels.ReminderTodayIn, FormatHoursAndMinutes(delayUtc), timeSuffix);
        }

        if (calendarDays == 1)
        {
            return isAllDay
                ? AppLabels.ReminderTomorrowAllDay
                : string.Format(AppLabels.ReminderTomorrowTimed, timeSuffix);
        }

        if (calendarDays is >= 2 and <= 6)
        {
            var dayWord = LocalPlural(calendarDays, AppLabels.PluralDayOne, AppLabels.PluralDayFew, AppLabels.PluralDayMany);
            return isAllDay
                ? string.Format(AppLabels.ReminderInDaysAllDay, calendarDays, dayWord)
                : string.Format(AppLabels.ReminderInDaysTimed, calendarDays, dayWord, timeSuffix);
        }

        var dateText = eventStartsLocal.ToString("dd.MM.yyyy");
        return isAllDay
            ? string.Format(AppLabels.ReminderOnDateAllDay, dateText)
            : string.Format(AppLabels.ReminderOnDateTimed, dateText, timeSuffix);
    }

    private static string FormatHoursAndMinutes(TimeSpan delay)
    {
        var hours = (int)delay.TotalHours;
        var minutes = delay.Minutes;
        if (delay.Seconds >= 30)
            minutes++;
        if (minutes == 60)
        {
            hours++;
            minutes = 0;
        }

        if (hours <= 0)
            return $"{Math.Max(1, minutes)} {LocalPlural(Math.Max(1, minutes), AppLabels.PluralMinuteOne, AppLabels.PluralMinuteFew, AppLabels.PluralMinuteMany)}";

        if (minutes <= 0)
            return $"{hours} {LocalPlural(hours, AppLabels.PluralHourOne, AppLabels.PluralHourFew, AppLabels.PluralHourMany)}";

        return string.Format(AppLabels.ReminderHoursMinutesShort, hours, minutes);
    }

    private static string LocalPlural(int n, string one, string few, string many) =>
        AppLabels.Language == AppUiLanguage.English
            ? EnglishPlural(n, one, many)
            : PolishPlural(n, one, few, many);

    private static string EnglishPlural(int n, string one, string many) =>
        Math.Abs(n) == 1 ? one : many;

    /// <summary>
    /// Polish plural: 1 → one; 2–4 (except 12–14) → few; otherwise many.
    /// </summary>
    public static string PolishPlural(int n, string one, string few, string many)
    {
        var abs = Math.Abs(n);
        if (abs == 1)
            return one;

        var mod10 = abs % 10;
        var mod100 = abs % 100;
        if (mod10 is >= 2 and <= 4 && mod100 is < 12 or > 14)
            return few;

        return many;
    }
}
