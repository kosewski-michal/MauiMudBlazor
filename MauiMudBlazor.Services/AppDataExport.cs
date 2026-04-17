using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Services;

public class AppDataExport
{
    public DateTime ExportDate { get; set; }
    public List<NoteData> Notes { get; set; } = [];
    public List<EventData> Events { get; set; } = [];
    public List<TodoData> Todos { get; set; } = [];
    public List<TagData> Tags { get; set; } = [];

    public List<TagCategoryData> TagCategories { get; set; } = [];
}

public class AppSettingsExport
{
    public DateTime ExportDate { get; set; }
    public AppSettingsData? Settings { get; set; }
    public TagColorsData? TagColors { get; set; }
    public List<TagCategoryData> TagCategories { get; set; } = [];
}

public class AppSettingsData
{
    public bool SoundEnabled { get; set; }
    public bool IsDevMode { get; set; }
    /// <summary>UI language code: "pl" or "en". Omitted in older exports.</summary>
    public string? UiLanguage { get; set; }
    /// <summary>Minutes from midnight (0–1439). Preferred over <see cref="DefaultNotificationHour"/>.</summary>
    public int? DefaultNotificationMinutes { get; set; }

    /// <summary>Legacy whole-hour value (0–23); used only when minutes are absent.</summary>
    public int? DefaultNotificationHour { get; set; }

    /// <summary>Minutes from midnight for reminders 3+ days before the event (default 18:00).</summary>
    public int? AdvanceNotificationMinutes { get; set; }

    public string? CityName { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class TagColorsData
{
    public List<string> TagOrder { get; set; } = [];
    public Dictionary<string, string> TagColors { get; set; } = new();
}

public class NoteData
{
    public Guid Id { get; set; }
    public string? Title { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ModifiedAtUtc { get; set; }
    public bool IsRemoved { get; set; }
    public bool IsPinned { get; set; }
    public List<string> Tags { get; set; } = [];

    public static NoteData FromEntity(Note note)
    {
        return new NoteData
        {
            Id = note.Id,
            Title = note.Title,
            Body = note.Body,
            CreatedAtUtc = note.CreatedAtUtc,
            ModifiedAtUtc = note.ModifiedAtUtc,
            IsRemoved = note.IsRemoved,
            IsPinned = note.IsPinned,
            Tags = note.NoteTags.Select(nt => nt.Tag).ToList()
        };
    }

    public Note ToEntity()
    {
        return new Note
        {
            Id = Id,
            Title = Title,
            Body = Body,
            CreatedAtUtc = CreatedAtUtc,
            ModifiedAtUtc = ModifiedAtUtc,
            IsRemoved = IsRemoved,
            IsPinned = IsPinned,
            NoteTags = Tags.Select(t => new NoteTag { Tag = t }).ToList()
        };
    }
}

public class EventData
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime? EndsAtUtc { get; set; }
    public bool IsAllDay { get; set; }
    public int Order { get; set; }
    public List<string> Tags { get; set; } = [];

    public static EventData FromEntity(CalendarEvent calendarEvent)
    {
        return new EventData
        {
            Id = calendarEvent.Id,
            Title = calendarEvent.Title,
            Description = calendarEvent.Description,
            StartsAtUtc = calendarEvent.StartsAtUtc,
            EndsAtUtc = calendarEvent.EndsAtUtc,
            IsAllDay = calendarEvent.IsAllDay,
            Order = calendarEvent.Order,
            Tags = calendarEvent.CalendarEventTags.Select(et => et.Tag).ToList()
        };
    }

    public CalendarEvent ToEntity()
    {
        return new CalendarEvent
        {
            Id = Id,
            Title = Title,
            Description = Description,
            StartsAtUtc = StartsAtUtc,
            EndsAtUtc = EndsAtUtc,
            IsAllDay = IsAllDay,
            Order = Order,
            CalendarEventTags = Tags.Select(t => new CalendarEventTag { Tag = t }).ToList()
        };
    }
}

public class TodoData
{
    public Guid Id { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
    public DateTime? DeadlineUtc { get; set; }
    public bool IsDone { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public List<string> Tags { get; set; } = [];

    public static TodoData FromEntity(TodoTask todo)
    {
        return new TodoData
        {
            Id = todo.Id,
            TaskName = todo.TaskName,
            Priority = todo.Priority.ToString(),
            DeadlineUtc = todo.DeadlineUtc,
            IsDone = todo.IsDone,
            CreatedAtUtc = todo.CreatedAtUtc,
            UpdatedAtUtc = todo.UpdatedAtUtc,
            Tags = todo.TodoTaskTags.Select(tt => tt.Tag).ToList()
        };
    }

    public TodoTask ToEntity()
    {
        return new TodoTask
        {
            Id = Id,
            TaskName = TaskName,
            Priority = Enum.Parse<TodoPriority>(Priority),
            DeadlineUtc = DeadlineUtc,
            IsDone = IsDone,
            CreatedAtUtc = CreatedAtUtc,
            UpdatedAtUtc = UpdatedAtUtc,
            TodoTaskTags = Tags.Select(t => new TodoTaskTag { Tag = t }).ToList()
        };
    }
}

public class TagData
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Order { get; set; }
    public string? Category { get; set; }

    public static TagData FromEntity(Tag tag)
    {
        return new TagData
        {
            Id = tag.Id,
            Name = tag.Name,
            Color = tag.Color,
            Icon = tag.Icon,
            Order = tag.Order,
            Category = tag.Category
        };
    }

    public Tag ToEntity()
    {
        return new Tag
        {
            Id = Id,
            Name = Name,
            Color = Color,
            Icon = Icon,
            Order = Order,
            Category = Category
        };
    }
}

public class TagCategoryData
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;

    public static TagCategoryData FromEntity(TagCategory category)
    {
        return new TagCategoryData
        {
            Id = category.Id,
            Name = category.Name,
            Color = category.Color
        };
    }

    public TagCategory ToEntity()
    {
        return new TagCategory
        {
            Id = Id,
            Name = Name,
            Color = Color
        };
    }
}
