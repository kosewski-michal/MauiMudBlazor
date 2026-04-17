using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Calendar.Models.Presentation;
using MauiMudBlazor.Features.Calendar.Reminders;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Services.Notifications;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;
using System.Text.Json;
using TagListNormalizer = MauiMudBlazor.Data.TagListNormalizer;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Calendar.Services.Implementations;

public class CalendarEventService(
        ICalendarEventRepository repo,
        ISnackbar snackBar,
        ITagColorService tagColorService,
        IDbContextFactory<AppDbContext> dbContextFactory,
        NotificationScheduler notificationScheduler)
    : EntitySaveServiceBase<CalendarEvent, CalendarEventDialogViewModel, ICalendarEventRepository>(
        snackBar, tagColorService),
    ICalendarEventService
    {
    private Guid? _lastCreatedEventId;

    public async Task DeleteEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        await notificationScheduler.CancelRemindersForEventAsync(eventId);
        await repo.DeleteAsync(eventId, cancellationToken);
    }

    public async Task<bool> SaveEventAsync(CalendarEventDialogViewModel vm)
    {
        // Save the base event
        var success = await SaveEntityAsync(vm);
        
        if (!success)
            return false;

        // Get the event ID (either from editing or from the just-created event)
        var eventId = vm.EditingEventId ?? _lastCreatedEventId;
        if (!eventId.HasValue)
        {
            System.Diagnostics.Debug.WriteLine("Warning: Unable to get ID for newly created event, skipping reminders save");
            return success;
        }

        await SaveRemindersForEventAsync(eventId.Value, vm.Reminders, vm);

        // Schedule or reschedule notifications for the event
        if (vm.EditingEventId.HasValue)
        {
            // Editing existing event - reschedule notifications
            await notificationScheduler.RescheduleRemindersForEventAsync(eventId.Value);
        }
        else
        {
            // New event - schedule notifications
            await notificationScheduler.ScheduleRemindersForEventAsync(eventId.Value);
        }

        if (vm.WeeklyRepeatCount <= 0)
            return success;

        // Create weekly repeat copies if requested
        success = await CreateWeeklyRepeatCopiesAsync(vm);
        return success;
    }

    private async Task SaveRemindersForEventAsync(Guid eventId, List<ReminderConfiguration> reminders, CalendarEventDialogViewModel vm)
    {
        try
        {
            await using var db = await dbContextFactory.CreateDbContextAsync();
            
            // Delete existing reminders for this event
            var existingReminders = db.EventReminders.Where(r => r.EventId == eventId).ToList();
            foreach (var reminder in existingReminders)
            {
                db.EventReminders.Remove(reminder);
            }
            await db.SaveChangesAsync();

            // Create new reminders based on configuration
            if (reminders.Any())
            {
                var eventDate = vm.SelectedDate!.Value.Date;
                var eventStartTime = vm.IsAllDay ? null : vm.StartTime;
                var eventStartsAtUtc = ResolveEventStartsAtUtc(eventDate, eventStartTime);
                var utcNow = DateTime.UtcNow;

                var remindersToAdd = new List<EventReminder>();
                var missedLocalTimes = new List<TimeSpan>();

                foreach (var config in reminders)
                {
                    var rule = new ReminderRule
                    {
                        OffsetDays = config.OffsetDays,
                        OffsetMonths = 0,
                        FixedTimeOfDay = config.TimeOfDay
                    };

                    var computedTrigger = rule.CalculateTriggerDateTimeUtc(eventDate, eventStartTime);
                    var schedulable = NotificationTriggerClamp.ResolveNotifyAtUtc(
                        computedTrigger,
                        eventStartsAtUtc,
                        utcNow);
                    var ruleJson = JsonSerializer.Serialize(rule);

                    // Keep computed TriggerAtUtc; past triggers are stored as already triggered (missed).
                    var isMissed = schedulable is null;
                    var reminder = new EventReminder
                    {
                        Id = Guid.NewGuid(),
                        EventId = eventId,
                        OptionKey = string.Empty,
                        RuleJson = ruleJson,
                        TriggerAtUtc = computedTrigger,
                        IsTriggered = isMissed
                    };

                    remindersToAdd.Add(reminder);
                    if (isMissed)
                        missedLocalTimes.Add(config.TimeOfDay);
                }

                if (remindersToAdd.Any())
                {
                    await db.EventReminders.AddRangeAsync(remindersToAdd);
                    await db.SaveChangesAsync();
                }

                NotifyMissedReminders(missedLocalTimes);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving reminders: {ex.Message}");
        }
    }

    private void NotifyMissedReminders(IReadOnlyList<TimeSpan> missedLocalTimes)
    {
        if (missedLocalTimes.Count == 0)
            return;

        if (missedLocalTimes.Count == 1)
        {
            var timeText = missedLocalTimes[0].ToString(@"hh\:mm");
            _snackBar.Add(
                string.Format(AppLabels.ReminderMissedPastTriggerSingular, timeText),
                Severity.Warning);
            return;
        }

        _snackBar.Add(
            string.Format(AppLabels.ReminderMissedPastTriggerPlural, missedLocalTimes.Count),
            Severity.Warning);
    }

    private static DateTime ResolveEventStartsAtUtc(DateTime eventDate, TimeSpan? eventStartTime)
    {
        var localStart = eventDate.Date.Add(eventStartTime ?? TimeSpan.Zero);
        return DateTime.SpecifyKind(localStart, DateTimeKind.Local).ToUniversalTime();
    }

    private async Task<bool> CreateWeeklyRepeatCopiesAsync(CalendarEventDialogViewModel vm)
    {
        if (vm.WeeklyRepeatCount <= 0 || vm.WeeklyRepeatCount > 10)
            return false;

        try
        {
            var originalDate = vm.SelectedDate!.Value;
            var tags = NormalizeTags(vm).ToList();
            var repository = GetRepository();

            for (int weekOffset = 1; weekOffset <= vm.WeeklyRepeatCount; weekOffset++)
            {
                var copyDate = originalDate.AddDays(weekOffset * 7);
                
                // Create a copy of the view model with the new date
                var copyVm = new CalendarEventDialogViewModel
                {
                    Title = vm.Title,
                    Description = vm.Description,
                    IsAllDay = vm.IsAllDay,
                    IsRecurringAnnual = false,
                    WeeklyRepeatCount = 0,
                    IsWeeklyRepeatExpanded = false,
                    SelectedDate = copyDate,
                    StartTime = vm.StartTime,
                    EndTime = vm.EndTime,
                    Tags = vm.Tags.ToList(),
                    Reminders = vm.Reminders.ToList()
                };

                var copy = CreateNew(copyVm, tags);
                await AddAsync(repository, copy);

                // Save reminders for this copy
                if (_lastCreatedEventId.HasValue)
                {
                    await SaveRemindersForEventAsync(_lastCreatedEventId.Value, copyVm.Reminders, copyVm);
                    
                    // Schedule notifications for this weekly repeat copy
                    await notificationScheduler.ScheduleRemindersForEventAsync(_lastCreatedEventId.Value);
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating weekly repeat copies: {ex.Message}");
            return false;
        }
    }

    protected override bool IsValid(CalendarEventDialogViewModel vm)
    {
        return !string.IsNullOrWhiteSpace(vm.Title) 
            && vm.SelectedDate.HasValue
            && vm.WeeklyRepeatCount >= 0 
            && vm.WeeklyRepeatCount <= 10;
    }

    protected override IEnumerable<string> NormalizeTags(CalendarEventDialogViewModel vm)
    {
        return TagListNormalizer.Normalize(vm.Tags);
    }

    protected override CalendarEvent CreateNew(CalendarEventDialogViewModel vm, IEnumerable<string> tags)
    {
        var trimmedTitle = ValidationHelper.ValidateAndTrim(vm.Title, nameof(vm.Title));
        var trimmedDescription = ValidationHelper.ValidateAndTrimNullable(vm.Description, nameof(vm.Description));
        var (startsUtc, endsUtc) = GetUtcSchedule(vm);

        return new CalendarEvent
        {
            Title = trimmedTitle,
            Description = trimmedDescription,
            StartsAtUtc = startsUtc,
            EndsAtUtc = endsUtc,
            IsAllDay = vm.IsAllDay,
            IsRecurringAnnual = vm.IsRecurringAnnual,
            CalendarEventTags = tags.Select(t => new CalendarEventTag { Tag = t }).ToList()
        };
    }

    protected override void ApplyToExisting(CalendarEvent entity, CalendarEventDialogViewModel vm, IEnumerable<string> tags)
    {
        var trimmedTitle = ValidationHelper.ValidateAndTrim(vm.Title, nameof(vm.Title));
        var trimmedDescription = ValidationHelper.ValidateAndTrimNullable(vm.Description, nameof(vm.Description));
        var (startsUtc, endsUtc) = GetUtcSchedule(vm);

        entity.Title = trimmedTitle;
        entity.Description = trimmedDescription;
        entity.StartsAtUtc = startsUtc;
        entity.EndsAtUtc = endsUtc;
        entity.IsAllDay = vm.IsAllDay;
        entity.IsRecurringAnnual = vm.IsRecurringAnnual;
        entity.CalendarEventTags = tags.Select(t => new CalendarEventTag { Tag = t }).ToList();
    }

    protected override ICalendarEventRepository GetRepository()
    {
        return repo;
    }

    protected override Guid? GetEditingId(CalendarEventDialogViewModel vm)
    {
        return vm.EditingEventId;
    }

    protected override async Task<CalendarEvent?> GetByIdAsync(ICalendarEventRepository repo, Guid id)
    {
        return await repo.GetByIdAsync(id);
    }

    protected override async Task AddAsync(ICalendarEventRepository repo, CalendarEvent entity)
    {
        entity.Order = await repo.GetNextOrderAsync();
        await repo.AddAsync(entity);
        _lastCreatedEventId = entity.Id;
    }

    protected override async Task UpdateAsync(ICalendarEventRepository repo, CalendarEvent entity)
    {
        await repo.UpdateAsync(entity);
        _lastCreatedEventId = entity.Id;
    }

    private (DateTime startsUtc, DateTime? endsUtc) GetUtcSchedule(CalendarEventDialogViewModel vm)
    {
        var date = vm.SelectedDate!.Value.Date;

        if (vm.IsAllDay)
            return (DateTime.SpecifyKind(date, DateTimeKind.Utc), null);

        var start = vm.StartTime ?? TimeSpan.FromHours(9);
        var startUtc = DateTimeHelper.ToUtc(date.Add(start));

        DateTime? endUtc = null;
        if (vm.EndTime is not { } end) return (startUtc, endUtc);
        var e = DateTimeHelper.ToUtc(date.Add(end));
        endUtc = e > startUtc ? e : null;

        return (startUtc, endUtc);
    }
}
