using System.ComponentModel.DataAnnotations;

namespace MauiMudBlazor.Data.Entities;

public sealed class CalendarEventTag
{
    public Guid Id { get; set; }

    public Guid CalendarEventId { get; set; }

    public CalendarEvent CalendarEvent { get; set; } = null!;

    [MaxLength(200)] public string Tag { get; set; } = string.Empty;
}
