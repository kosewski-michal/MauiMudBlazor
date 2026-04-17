namespace MauiMudBlazor.Features.Calendar.Reminders;

/// <summary>
/// Defines a preset reminder option available to the user.
/// </summary>
public class ReminderPresetDefinition
{
    /// <summary>
    /// Unique key identifying this preset (used for storing in database).
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// User-friendly display label for this preset (follows current UI language).
    /// </summary>
    public string DisplayLabel => ReminderPresets.GetDisplayLabel(Key);

    /// <summary>
    /// The rule defining when this reminder should trigger.
    /// </summary>
    public ReminderRule Rule { get; set; } = null!;

    public ReminderPresetDefinition()
    {
    }

    public ReminderPresetDefinition(string key, ReminderRule rule)
    {
        Key = key;
        Rule = rule;
    }
}
