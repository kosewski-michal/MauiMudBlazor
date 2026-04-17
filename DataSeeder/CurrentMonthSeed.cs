using MauiMudBlazor.Data.Db;
using MauiMudBlazor.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataSeeder;

/// <summary>
/// Curated sample data for the current calendar month, with tags matched to content.
/// Most entries have a single tag; a few have two when it clearly fits.
/// </summary>
public sealed class CurrentMonthSeed(IServiceProvider serviceProvider)
{
    public async Task SeedAsync(bool clearExisting, CancellationToken cancellationToken = default)
    {
        var dbFactory = serviceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        await db.Database.MigrateAsync(cancellationToken);

        if (clearExisting)
        {
            Console.WriteLine("Clearing existing data...");
            await db.EventReminders.ExecuteDeleteAsync(cancellationToken);
            await db.CalendarEventTags.ExecuteDeleteAsync(cancellationToken);
            await db.CalendarEvents.ExecuteDeleteAsync(cancellationToken);
            await db.NoteTags.ExecuteDeleteAsync(cancellationToken);
            await db.Notes.ExecuteDeleteAsync(cancellationToken);
            await db.TodoTaskTags.ExecuteDeleteAsync(cancellationToken);
            await db.TodoTasks.ExecuteDeleteAsync(cancellationToken);
            await db.MicroHabitCompletions.ExecuteDeleteAsync(cancellationToken);
            await db.MicroHabitTags.ExecuteDeleteAsync(cancellationToken);
            await db.MicroHabits.ExecuteDeleteAsync(cancellationToken);
        }
        else if (await db.CalendarEvents.AnyAsync(cancellationToken)
                 || await db.Notes.AnyAsync(cancellationToken)
                 || await db.TodoTasks.AnyAsync(cancellationToken)
                 || await db.MicroHabits.AnyAsync(cancellationToken))
        {
            Console.WriteLine("Database already has content — skip seed (use ClearExisting=true to replace).");
            return;
        }

        if (!await db.Tags.AnyAsync(cancellationToken))
        {
            Console.WriteLine("Seeding default tags...");
            await db.Tags.AddRangeAsync(DataSeederServiceWithRepositories.DefaultTags, cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
        }

        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        Console.WriteLine($"Seeding current month {monthStart:yyyy-MM} (today {today:yyyy-MM-dd})...");

        var events = BuildEvents(today, monthStart, monthEnd);
        var notes = BuildNotes(today);
        var todos = BuildTodos(today);
        var habits = BuildHabits(today);

        await db.CalendarEvents.AddRangeAsync(events, cancellationToken);
        await db.Notes.AddRangeAsync(notes, cancellationToken);
        await db.TodoTasks.AddRangeAsync(todos, cancellationToken);
        await db.MicroHabits.AddRangeAsync(habits, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);

        Console.WriteLine(
            $"Seed complete: {events.Count} events, {notes.Count} notes, {todos.Count} todos, {habits.Count} micro-habits.");
    }

    private static List<CalendarEvent> BuildEvents(DateTime today, DateTime monthStart, DateTime monthEnd)
    {
        var list = new List<CalendarEvent>();
        var order = 0;

        void Add(DateTime localStart, DateTime? localEnd, string title, string? description, bool allDay,
            params string[] tags)
        {
            list.Add(new CalendarEvent
            {
                Id = Guid.NewGuid(),
                Title = title,
                Description = description,
                StartsAtUtc = localStart.ToUniversalTime(),
                EndsAtUtc = localEnd?.ToUniversalTime(),
                IsAllDay = allDay,
                IsRecurringAnnual = false,
                Order = order++,
                CalendarEventTags = tags.Select(t => new CalendarEventTag { Id = Guid.NewGuid(), Tag = t }).ToList()
            });
        }

        Add(today.AddHours(9), today.AddHours(10),
            "Spotkanie zespołu", null, false, "Praca");
        Add(today.AddHours(12).AddMinutes(30), today.AddHours(13).AddMinutes(15),
            "Obiad", null, false, "Jedzenie");
        Add(today.AddHours(18), today.AddHours(19),
            "Trening", "Siłownia — nogi", false, "Sport");

        var yesterday = today.AddDays(-1);
        if (yesterday.Month == today.Month)
        {
            Add(yesterday.AddHours(19), yesterday.AddHours(21),
                "Wieczór filmowy", null, false, "Filmy");
            Add(yesterday.AddHours(10), yesterday.AddHours(11),
                "Rozmowa z klientem", null, false, "Praca");
        }

        var tomorrow = today.AddDays(1);
        if (tomorrow <= monthEnd)
        {
            Add(tomorrow.AddHours(18), tomorrow.AddHours(20),
                "Kolacja z rodziną", null, false, "Dom", "Jedzenie");
            Add(tomorrow.AddHours(9).AddMinutes(30), tomorrow.AddHours(11),
                "Kurs angielskiego", null, false, "Nauka");
        }

        for (var day = monthStart; day <= monthEnd; day = day.AddDays(1))
        {
            if (day == today || day == yesterday || day == tomorrow)
                continue;

            var dow = day.DayOfWeek;
            if (dow is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                if (day.Day % 2 == 0)
                    Add(day.AddHours(10), day.AddHours(12), "Spacer", null, false, "Czas wolny");
                else
                    Add(day.AddHours(16), day.AddHours(17).AddMinutes(30), "Zakupy spożywcze", null, false, "Zakupy");

                continue;
            }

            switch (day.Day % 5)
            {
                case 0:
                    Add(day.AddHours(9), day.AddHours(10), "1:1 z szefem", null, false, "Praca");
                    break;
                case 1:
                    Add(day.AddHours(14), day.AddHours(15), "Lekcja angielskiego", null, false, "Słówka");
                    break;
                case 2:
                    Add(day.AddHours(18), day.AddHours(19), "Bieganie", "5 km", false, "Sport");
                    break;
                case 3:
                    Add(day.AddHours(20), day.AddHours(21), "Czas na książkę", null, false, "Książki");
                    break;
                default:
                    Add(day.AddHours(12).AddMinutes(15), day.AddHours(13), "Lunch z kolegami", null, false, "Jedzenie");
                    break;
            }

            if (day.Day == 8)
                Add(day.Date, null, "Urodziny Asi", null, true, "Spotkania");

            if (day.Day == 22)
                Add(day.Date, null, "Termin rachunku za media", null, true, "Wydatki");
        }

        return list;
    }

    private static List<Note> BuildNotes(DateTime today) =>
    [
        MakeNote("Pomysły na weekend",
            "Muzeum, kawiarenka, spacer nad rzeką. Sprawdzić godziny otwarcia.",
            today.AddDays(-2).AddHours(15), true, "Pomysły na zajęcia"),
        MakeNote("Filmy do obejrzenia",
            "Dune 2, Oppenheimer (powtórka), dokument o Warszawie.",
            today.AddDays(-1).AddHours(20), true, "Filmy"),
        MakeNote("Słówka EN",
            "resilient · thorough · deadline · habit · groceries · gratitude",
            today.AddDays(-3).AddHours(12), false, "Słówka"),
        MakeNote("Dziennik wdzięczności",
            "Dobra kawa rano. Spokojny trening. Udany wieczór z książką.",
            today.AddDays(-1).AddHours(22), false, "Dziennik Wdzięczności"),
        MakeNote("Przepis na chili",
            "Fasola, pomidory, kumin, kakao. Gotować 40 min. Podawać z ryżem.",
            today.AddDays(-5).AddHours(18), false, "Jedzenie"),
        MakeNote("HighFive tygodnia",
            "Udało się ogarnąć poranne rutyny. Mniej chaosu, więcej spokoju.",
            today.AddDays(-4).AddHours(21), false, "HighFive"),
        MakeNote("Fragment z książki",
            "Małe nawyki, duże efekty — dwie minuty dziennie wystarczą, żeby zacząć.",
            today.AddDays(-6).AddHours(21), false, "Książki", "Zapamiętać"),
    ];

    private static List<TodoTask> BuildTodos(DateTime today) =>
    [
        MakeTodo("Kupić prezent urodzinowy", TodoPriority.High, false, today.AddDays(2), "Zakupy"),
        MakeTodo("Umówić przegląd auta", TodoPriority.Medium, false, today.AddDays(5), "Dom"),
        MakeTodo("Zrobić listę zakupów", TodoPriority.Low, false, today.AddDays(1), "Zakupy"),
        MakeTodo("Powtórzyć słówka z Anki", TodoPriority.Medium, false, today.AddDays(1), "Słówka"),
        MakeTodo("Zaplanować trening na środę", TodoPriority.Low, false, today.AddDays(2), "Sport"),
        MakeTodo("Oddać książki do biblioteki", TodoPriority.Medium, true, today.AddDays(-2), "Książki"),
        MakeTodo("Opłacić abonament", TodoPriority.High, true, today.AddDays(-1), "Wydatki"),
        MakeTodo("Posprzątać biurko", TodoPriority.Low, true, today.AddDays(-3), "Dom"),
        MakeTodo("Wysłać fakturę za listopad", TodoPriority.High, false, today.AddDays(3), "Praca"),
        MakeTodo("Zarezerwować stolik", TodoPriority.Medium, false, today.AddDays(4), "Jedzenie", "Spotkania"),
    ];

    private static List<MicroHabit> BuildHabits(DateTime today)
    {
        var created = today.AddDays(-20).ToUniversalTime();
        return
        [
            MakeHabit("Szklanka wody po przebudzeniu", 0, TodoPriority.Medium, 1, created, true, today,
                TimeSpan.FromHours(6), TimeSpan.FromHours(9), "SelfCare"),
            MakeHabit("10 przysiadów", 1, TodoPriority.Low, 1, created, false, today,
                TimeSpan.FromHours(7), TimeSpan.FromHours(10), "Sport"),
            MakeHabit("2 min medytacji", 2, TodoPriority.Medium, 1, created, false, today,
                TimeSpan.FromHours(21), TimeSpan.FromHours(23), "SelfCare"),
            MakeHabit("Zapisać 1 rzecz wdzięczności", 3, TodoPriority.Low, 1, created, true, today,
                null, null, "Dziennik Wdzięczności"),
            MakeHabit("5 słówek EN", 4, TodoPriority.Medium, 2, created, false, today,
                TimeSpan.FromHours(12), TimeSpan.FromHours(14), "Słówka"),
            MakeHabit("Dłuższy trening", 5, TodoPriority.High, 3, created, false, today,
                TimeSpan.FromHours(17), TimeSpan.FromHours(19), "Sport"),
        ];
    }

    private static Note MakeNote(string title, string body, DateTime localStamp, bool pinned, params string[] tags) =>
        new()
        {
            Id = Guid.NewGuid(),
            Title = title,
            Body = body,
            CreatedAtUtc = localStamp.ToUniversalTime(),
            ModifiedAtUtc = localStamp.ToUniversalTime(),
            IsPinned = pinned,
            NoteTags = tags.Select(t => new NoteTag { Id = Guid.NewGuid(), Tag = t }).ToList()
        };

    private static TodoTask MakeTodo(string name, TodoPriority priority, bool done, DateTime deadlineLocal,
        params string[] tags) =>
        new()
        {
            Id = Guid.NewGuid(),
            TaskName = name,
            Priority = priority,
            IsDone = done,
            CreatedAtUtc = deadlineLocal.AddDays(-5).ToUniversalTime(),
            DeadlineUtc = deadlineLocal.Date.ToUniversalTime(),
            TodoTaskTags = tags.Select(t => new TodoTaskTag { Id = Guid.NewGuid(), Tag = t }).ToList()
        };

    private static MicroHabit MakeHabit(
        string name,
        int order,
        TodoPriority priority,
        int renewalIntervalDays,
        DateTime createdUtc,
        bool completedToday,
        DateTime today,
        TimeSpan? windowStart,
        TimeSpan? windowEnd,
        params string[] tags) =>
        new()
        {
            Id = Guid.NewGuid(),
            TaskName = name,
            Priority = priority,
            Order = order,
            RenewalIntervalDays = renewalIntervalDays,
            TimeWindowStart = windowStart,
            TimeWindowEnd = windowEnd,
            CreatedAtUtc = createdUtc,
            IsDone = completedToday,
            LastCompletedAtUtc = completedToday ? today.AddHours(8).ToUniversalTime() : null,
            MicroHabitTags = tags.Select(t => new MicroHabitTag { Id = Guid.NewGuid(), Tag = t }).ToList()
        };
}
