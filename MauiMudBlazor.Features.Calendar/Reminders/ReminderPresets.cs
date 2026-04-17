using MauiMudBlazor.Shared.Common;

namespace MauiMudBlazor.Features.Calendar.Reminders;

/// <summary>
/// Registry of all available reminder preset options.
/// Each preset can be selected by users when creating or editing calendar events.
/// </summary>
public static class ReminderPresets
{
    /// <summary>
    /// All available reminder preset options. Display labels follow the current UI language.
    /// </summary>
    public static IReadOnlyList<ReminderPresetDefinition> All { get; } =
    [
        new ReminderPresetDefinition(
            "same_day_6am",
            new ReminderRule
            {
                OffsetDays = 0,
                OffsetMonths = 0,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "day_before_6am",
            new ReminderRule
            {
                OffsetDays = 1,
                OffsetMonths = 0,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "3_days_before_6am",
            new ReminderRule
            {
                OffsetDays = 3,
                OffsetMonths = 0,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "1_week_before_6am",
            new ReminderRule
            {
                OffsetDays = 7,
                OffsetMonths = 0,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "2_weeks_before_6am",
            new ReminderRule
            {
                OffsetDays = 14,
                OffsetMonths = 0,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "1_month_before_6am",
            new ReminderRule
            {
                OffsetDays = 0,
                OffsetMonths = -1,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            }),
        new ReminderPresetDefinition(
            "3_months_before_6am",
            new ReminderRule
            {
                OffsetDays = 0,
                OffsetMonths = -3,
                FixedTimeOfDay = TimeSpan.FromHours(6)
            })
    ];

    /// <summary>
    /// Finds a preset definition by its key.
    /// </summary>
    public static ReminderPresetDefinition? GetByKey(string key) =>
        All.FirstOrDefault(p => p.Key == key);

    /// <summary>
    /// Checks if a key is valid.
    /// </summary>
    public static bool IsValidKey(string key) =>
        All.Any(p => p.Key == key);

    /// <summary>
    /// Localized display label for a preset key.
    /// </summary>
    public static string GetDisplayLabel(string key) => key switch
    {
        "same_day_6am" => AppLabels.ReminderPresetSameDay6,
        "day_before_6am" => AppLabels.ReminderPreset1Day6,
        "3_days_before_6am" => AppLabels.ReminderPreset3Days6,
        "1_week_before_6am" => AppLabels.ReminderPreset1Week6,
        "2_weeks_before_6am" => AppLabels.ReminderPreset2Weeks6,
        "1_month_before_6am" => AppLabels.ReminderPreset1Month6,
        "3_months_before_6am" => AppLabels.ReminderPreset3Months6,
        _ => key
    };
}
