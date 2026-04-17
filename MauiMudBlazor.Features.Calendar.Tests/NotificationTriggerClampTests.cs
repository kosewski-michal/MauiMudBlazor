using MauiMudBlazor.Services.Notifications;

namespace MauiMudBlazor.Features.Calendar.Tests;

public sealed class NotificationTriggerClampTests
{
    [Fact]
    public void ResolveNotifyAtUtc_FutureTrigger_ReturnsTriggerUnchanged()
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
        var trigger = now.AddMinutes(30);
        var eventStart = now.AddHours(1);

        var result = NotificationTriggerClamp.ResolveNotifyAtUtc(trigger, eventStart, now);

        Assert.Equal(trigger, result);
    }

    [Fact]
    public void ResolveNotifyAtUtc_PastTrigger_UpcomingEvent_ReturnsNull()
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
        var trigger = now.AddMinutes(-5);
        var eventStart = now.AddMinutes(10);

        var result = NotificationTriggerClamp.ResolveNotifyAtUtc(trigger, eventStart, now);

        Assert.Null(result);
    }

    [Fact]
    public void ResolveNotifyAtUtc_PastTrigger_PastEvent_ReturnsNull()
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
        var trigger = now.AddMinutes(-30);
        var eventStart = now.AddMinutes(-15);

        var result = NotificationTriggerClamp.ResolveNotifyAtUtc(trigger, eventStart, now);

        Assert.Null(result);
    }

    [Fact]
    public void ResolveNotifyAtUtc_TriggerExactlyNow_UpcomingEvent_ReturnsNull()
    {
        var now = new DateTime(2026, 11, 22, 12, 0, 0, DateTimeKind.Utc);
        var eventStart = now.AddMinutes(5);

        var result = NotificationTriggerClamp.ResolveNotifyAtUtc(now, eventStart, now);

        Assert.Null(result);
    }
}
