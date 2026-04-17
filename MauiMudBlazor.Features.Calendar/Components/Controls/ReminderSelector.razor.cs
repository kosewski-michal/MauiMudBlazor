using MauiMudBlazor.Features.Calendar.Reminders;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace MauiMudBlazor.Features.Calendar.Components.Controls;

public partial class ReminderSelector
{
    private bool _expanded;
    private string? _lastFingerprint;
    private List<ReminderConfiguration> _reminders = [];
    private readonly ReminderSuggestionService _suggestionService = new();

    [Inject] private IAppSettingsService AppSettings { get; set; } = null!;

    [Parameter] public List<ReminderConfiguration> Reminders { get; set; } = [];
    [Parameter] public EventCallback<List<ReminderConfiguration>> RemindersChanged { get; set; }
    [Parameter] public string Caption { get; set; } = AppLabels.RemindersSection;
    [Parameter] public DateTime? EventDate { get; set; }
    [Parameter] public TimeSpan? EventStartTime { get; set; }
    [Parameter] public bool Expanded { get; set; } = true;

    protected override void OnInitialized()
    {
        _expanded = Expanded;
    }

    protected override void OnParametersSet()
    {
        var fingerprint = TagListSyncHelper.Fingerprint(
            Reminders.Select(r => $"{r.OffsetDays}:{r.TimeOfDay.TotalMinutes}").ToList()
        );
        if (fingerprint == _lastFingerprint)
            return;

        _lastFingerprint = fingerprint;
        _reminders = new List<ReminderConfiguration>(Reminders);
        
        if (_expanded != Expanded)
            _expanded = Expanded;
    }

    private async Task AddReminderAsync()
    {
        var newReminder = _suggestionService.CreateNext(
            _reminders,
            AppSettings.DefaultNotificationTime,
            EventStartTime,
            AppSettings.AdvanceNotificationTime);
        _reminders.Add(newReminder);
        await NotifyRemindersChangedAsync();
    }

    private async Task RemoveReminderAsync(int index)
    {
        if (index >= 0 && index < _reminders.Count)
        {
            _reminders.RemoveAt(index);
            await NotifyRemindersChangedAsync();
        }
    }

    private async Task OnReminderTimeChangedAsync(int index, TimeSpan? time)
    {
        if (index < 0 || index >= _reminders.Count || time is null)
            return;

        var clampedMinutes = (int)Math.Clamp(Math.Floor(time.Value.TotalMinutes), 0, 23 * 60 + 59);
        await UpdateReminderAsync(index, _reminders[index] with { TimeOfDay = TimeSpan.FromMinutes(clampedMinutes) });
    }

    private async Task UpdateReminderAsync(int index, ReminderConfiguration updated)
    {
        if (index >= 0 && index < _reminders.Count)
        {
            _reminders[index] = updated;
            await NotifyRemindersChangedAsync();
        }
    }

    private async Task NotifyRemindersChangedAsync()
    {
        _lastFingerprint = TagListSyncHelper.Fingerprint(
            _reminders.Select(r => $"{r.OffsetDays}:{r.TimeOfDay.TotalMinutes}").ToList()
        );
        await RemindersChanged.InvokeAsync(_reminders);
    }

    private IReadOnlyList<(string Description, string DateTime)> GetPreviewItems()
    {
        if (!EventDate.HasValue || !_reminders.Any())
            return [];

        return _reminders
            .Select(r =>
            {
                var rule = new ReminderRule
                {
                    OffsetDays = r.OffsetDays,
                    OffsetMonths = 0,
                    FixedTimeOfDay = r.TimeOfDay
                };
                var trigger = rule.CalculateTriggerDateTimeUtc(EventDate.Value.Date, EventStartTime);
                var description = ReminderSuggestionService.FormatOffsetDescription(r.OffsetDays);
                var dateTime = trigger.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
                return (Trigger: trigger, Description: description, DateTime: dateTime);
            })
            .OrderBy(x => x.Trigger)
            .Select(x => (x.Description, x.DateTime))
            .ToList();
    }

    private bool HasPastReminders()
    {
        if (!EventDate.HasValue)
            return false;

        return _reminders.Any(r =>
        {
            var rule = new ReminderRule
            {
                OffsetDays = r.OffsetDays,
                OffsetMonths = 0,
                FixedTimeOfDay = r.TimeOfDay
            };
            var trigger = rule.CalculateTriggerDateTimeUtc(EventDate.Value.Date, EventStartTime);
            return trigger < DateTime.UtcNow;
        });
    }
}
