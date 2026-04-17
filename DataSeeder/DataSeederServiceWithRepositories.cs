using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataSeeder;

public class DataSeederServiceWithRepositories(SeedConfiguration config, IServiceProvider serviceProvider)
{
    internal static readonly List<Tag> DefaultTags =
    [
        new() { Id = 1, Name = "Praca", Color = "#1976D2", Icon = "Work", Order = 0 },
        new() { Id = 2, Name = "Dom", Color = "#E64A19", Icon = "Home", Order = 1 },
        new() { Id = 3, Name = "Nauka", Color = "#8E24AA", Icon = "School", Order = 2 },
        new() { Id = 4, Name = "Zakupy", Color = "#FBC02D", Icon = "ShoppingCart", Order = 3 },
        new() { Id = 5, Name = "Wydatki", Color = "#2E7D32", Icon = "AttachMoney", Order = 4 },
        new() { Id = 6, Name = "Czas wolny", Color = "#D81B60", Icon = "FreeBreakfast", Order = 5 },
        new() { Id = 7, Name = "Spotkania", Color = "#5D4037", Icon = "Groups", Order = 6 },
        new() { Id = 8, Name = "Polecajki", Color = "#F57C00", Icon = "ThumbUp", Order = 7 },
        new() { Id = 9, Name = "Pomysły na zajęcia", Color = "#FDD835", Icon = "Lightbulb", Order = 8 },
        new() { Id = 10, Name = "Książki", Color = "#3949AB", Icon = "MenuBook", Order = 9 },
        new() { Id = 11, Name = "Filmy", Color = "#D32F2F", Icon = "Movie", Order = 10 },
        new() { Id = 12, Name = "Zapamiętać", Color = "#0288D1", Icon = "Bookmark", Order = 11 },
        new() { Id = 13, Name = "Słówka", Color = "#1976D2", Icon = "Translate", Order = 12 },
        new() { Id = 14, Name = "Dziennik Wdzięczności", Color = "#AFB42B", Icon = "SentimentSatisfied", Order = 13 },
        new() { Id = 15, Name = "HighFive", Color = "#E64A19", Icon = "WavingHand", Order = 14 },
        new() { Id = 16, Name = "Czas wolny w pracy", Color = "#00796B", Icon = "Coffee", Order = 15 },
        new() { Id = 17, Name = "Sen", Color = "#6A1B9A", Icon = "Bedtime", Order = 16 },
        new() { Id = 18, Name = "Sport", Color = "#388E3C", Icon = "SportsSoccer", Order = 17 },
        new() { Id = 19, Name = "Jedzenie", Color = "#C62828", Icon = "Restaurant", Order = 18 },
        new() { Id = 20, Name = "SelfCare", Color = "#AD1457", Icon = "Spa", Order = 19 }
    ];

    private readonly Random _random = new();

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        // Get repositories from service provider
        var calendarRepo = serviceProvider.GetRequiredService<ICalendarEventRepository>();
        var noteRepo = serviceProvider.GetRequiredService<INoteRepository>();
        var todoRepo = serviceProvider.GetRequiredService<ITodoRepository>();

        // Ensure database is created
        var dbContextFactory = serviceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        await db.Database.EnsureCreatedAsync(cancellationToken);

        if (config.ClearExisting)
        {
            Console.WriteLine("Clearing existing data...");
            await calendarRepo.ClearAllAsync(cancellationToken);
            await noteRepo.ClearAllAsync(cancellationToken);
            await todoRepo.ClearAllAsync(cancellationToken);
            db.Tags.RemoveRange(db.Tags);
            await db.SaveChangesAsync(cancellationToken);
            Console.WriteLine("Seeding default tags...");
            await db.Tags.AddRangeAsync(DefaultTags, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }
        else if (!await db.Tags.AnyAsync(cancellationToken))
        {
            Console.WriteLine("Seeding default tags...");
            await db.Tags.AddRangeAsync(DefaultTags, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        var startDate = DateTime.SpecifyKind(config.StartDate.Date, DateTimeKind.Local);
        var endDate = DateTime.SpecifyKind(config.EndDate.Date, DateTimeKind.Local);

        Console.WriteLine($"Seeding data from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");
        Console.WriteLine($"Entries per day: {config.EntriesPerDay}");
        Console.WriteLine(
            $"Event ratio: {config.EventRatio}, Note ratio: {config.NoteRatio}, Todo ratio: {config.TodoRatio}");

        var eventsToSeed = new List<CalendarEvent>();
        var notesToSeed = new List<Note>();
        var todosToSeed = new List<TodoTask>();

        int totalEvents = 0, totalNotes = 0, totalTodos = 0;
        var currentMonth = new DateTime(startDate.Year, startDate.Month, 1);
        Console.WriteLine($"\nMonth {currentMonth:yyyy-MM}:");

        for (var dayDate = startDate; dayDate <= endDate; dayDate = dayDate.AddDays(1))
        {
            if (dayDate.Year != currentMonth.Year || dayDate.Month != currentMonth.Month)
            {
                currentMonth = new DateTime(dayDate.Year, dayDate.Month, 1);
                Console.WriteLine($"\nMonth {currentMonth:yyyy-MM}:");
            }

            Console.Write($"  Day {dayDate:yyyy-MM-dd}: ");

            var eventsForDay = new List<CalendarEvent>();

            for (var i = 0; i < config.EntriesPerDay; i++)
            {
                var type = GetRandomType();

                switch (type)
                {
                    case EntityType.Event:
                        var evt = CreateEvent(dayDate, eventsForDay);
                        if (evt != null)
                        {
                            eventsForDay.Add(evt);
                            totalEvents++;
                        }
                        break;
                    case EntityType.Note:
                        notesToSeed.Add(CreateNote(dayDate));
                        totalNotes++;
                        break;
                    case EntityType.Todo:
                        todosToSeed.Add(CreateTodo(dayDate));
                        totalTodos++;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            // Add events for this day to the global list
            eventsToSeed.AddRange(eventsForDay);

            Console.WriteLine($"E:{totalEvents} N:{totalNotes} T:{totalTodos}");
        }

        // Batch insert all data
        Console.WriteLine("\nSaving data to database...");

        if (eventsToSeed.Count > 0)
        {
            await calendarRepo.AddRangeWithIdAsync(eventsToSeed, cancellationToken);
            Console.WriteLine($"Saved {eventsToSeed.Count} events");
        }

        if (notesToSeed.Count > 0)
        {
            await noteRepo.AddRangeWithIdAsync(notesToSeed, cancellationToken);
            Console.WriteLine($"Saved {notesToSeed.Count} notes");
        }

        if (todosToSeed.Count > 0)
        {
            await todoRepo.AddRangeWithIdAsync(todosToSeed, cancellationToken);
            Console.WriteLine($"Saved {todosToSeed.Count} todos");
        }

        Console.WriteLine("\nSeeding complete!");
        Console.WriteLine($"Total: {totalEvents} events, {totalNotes} notes, {totalTodos} todos");
    }

    private EntityType GetRandomType()
    {
        var rand = _random.NextDouble();
        if (rand < config.EventRatio) return EntityType.Event;
        return rand < config.EventRatio + config.NoteRatio ? EntityType.Note : EntityType.Todo;
    }

    private CalendarEvent? CreateEvent(DateTime date, List<CalendarEvent> existingEvents)
    {
        const int maxAttempts = 10; // Maximum attempts to find a non-overlapping time slot

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var isAllDay = _random.NextDouble() < 0.3;
            var hour = isAllDay ? 0 : _random.Next(8, 18);
            var minute = isAllDay ? 0 : _random.Next(0, 60);

            var startsAt = new DateTime(date.Year, date.Month, date.Day, hour, minute, 0, DateTimeKind.Local);
            var startsAtUtc = startsAt.ToUniversalTime();

            DateTime? endsAtUtc = isAllDay ? null : startsAtUtc.AddHours(_random.Next(1, 4));

            // Check for overlaps with existing events
            var hasOverlap = existingEvents.Any(existing =>
            {
                if (existing.IsAllDay || isAllDay)
                {
                    // All-day events overlap with any other all-day event on the same day
                    return existing.IsAllDay && isAllDay;
                }

                // Check time overlap for timed events
                var existingStart = existing.StartsAtUtc;
                var existingEnd = existing.EndsAtUtc ?? existing.StartsAtUtc.AddHours(1); // Default 1 hour if no end time
                var newEnd = endsAtUtc ?? startsAtUtc.AddHours(1);

                return startsAtUtc < existingEnd && newEnd > existingStart;
            });

            if (!hasOverlap)
            {
                return new CalendarEvent
                {
                    Id = Guid.NewGuid(),
                    Title = PolishTexts.GetRandomTitle(),
                    Description = _random.NextDouble() < 0.5 ? PolishTexts.GetRandomDescription() : null,
                    StartsAtUtc = startsAtUtc,
                    EndsAtUtc = endsAtUtc,
                    IsAllDay = isAllDay,
                    IsRecurringAnnual = false,
                    CalendarEventTags = GetRandomTags().Select(t => new CalendarEventTag
                    {
                        Id = Guid.NewGuid(),
                        Tag = t
                    }).ToList()
                };
            }
        }

        // Could not find a non-overlapping time slot after max attempts
        return null;
    }

    private Note CreateNote(DateTime date)
    {
        var hasTitle = _random.NextDouble() < 0.5;
        var title = hasTitle ? PolishTexts.GetRandomTitle() : null;
        var body = _random.NextDouble() < 0.3 ? PolishTexts.GetRandomQuote() : PolishTexts.GetRandomBody(10, 50);

        return new Note
        {
            Id = Guid.NewGuid(),
            Title = title,
            Body = body,
            CreatedAtUtc = date.ToUniversalTime(),
            ModifiedAtUtc = date.ToUniversalTime(),
            NoteTags = GetRandomTags().Select(t => new NoteTag
            {
                Id = Guid.NewGuid(),
                Tag = t
            }).ToList()
        };
    }

    private TodoTask CreateTodo(DateTime date)
    {
        var priority = (TodoPriority)_random.Next(0, 3);
        var hasDeadline = _random.NextDouble() < 0.7;
        DateTime? deadlineUtc = hasDeadline ? date.ToUniversalTime() : null;
        var isDone = _random.NextDouble() < 0.3;

        return new TodoTask
        {
            Id = Guid.NewGuid(),
            TaskName = PolishTexts.GetRandomTitle(),
            Priority = priority,
            IsDone = isDone,
            CreatedAtUtc = date.ToUniversalTime(),
            DeadlineUtc = deadlineUtc,
            TodoTaskTags = GetRandomTags().Select(t => new TodoTaskTag
            {
                Id = Guid.NewGuid(),
                Tag = t
            }).ToList()
        };
    }

    private List<string> GetRandomTags()
    {
        var count = _random.Next(config.MinTags, config.MaxTags + 1);
        var tags = new List<string>();

        for (var i = 0; i < count; i++)
        {
            var tagName = DefaultTags[_random.Next(DefaultTags.Count)].Name;
            if (!tags.Contains(tagName)) tags.Add(tagName);
        }

        return tags;
    }

    private enum EntityType
    {
        Event,
        Note,
        Todo
    }
}
