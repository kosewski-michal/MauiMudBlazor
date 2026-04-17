using MauiMudBlazor.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Db;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoTask> TodoTasks => Set<TodoTask>();

    public DbSet<TodoTaskTag> TodoTaskTags => Set<TodoTaskTag>();

    public DbSet<MicroHabit> MicroHabits => Set<MicroHabit>();

    public DbSet<MicroHabitTag> MicroHabitTags => Set<MicroHabitTag>();

    public DbSet<MicroHabitCompletion> MicroHabitCompletions => Set<MicroHabitCompletion>();

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<NoteTag> NoteTags => Set<NoteTag>();

    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();

    public DbSet<CalendarEventTag> CalendarEventTags => Set<CalendarEventTag>();

    public DbSet<EventReminder> EventReminders => Set<EventReminder>();

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<TagCategory> TagCategories => Set<TagCategory>();

    public DbSet<MapPlace> MapPlaces => Set<MapPlace>();

    public DbSet<MapTrip> MapTrips => Set<MapTrip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureTodoTask(modelBuilder);
        ConfigureTodoTaskTag(modelBuilder);
        ConfigureMicroHabit(modelBuilder);
        ConfigureMicroHabitTag(modelBuilder);
        ConfigureMicroHabitCompletion(modelBuilder);
        ConfigureNote(modelBuilder);
        ConfigureNoteTag(modelBuilder);
        ConfigureCalendarEvent(modelBuilder);
        ConfigureCalendarEventTag(modelBuilder);
        ConfigureEventReminder(modelBuilder);
        ConfigureTag(modelBuilder);
        ConfigureTagCategory(modelBuilder);
        ConfigureMapPlace(modelBuilder);
        ConfigureMapTrip(modelBuilder);
    }

    private static void ConfigureTodoTask(ModelBuilder modelBuilder)
    {
        var todo = modelBuilder.Entity<TodoTask>();

        todo.ToTable("TodoTasks");
        todo.HasKey(x => x.Id);

        todo.Property(x => x.TaskName)
            .IsRequired()
            .HasMaxLength(200);

        todo.Property(x => x.Priority)
            .HasConversion<int>();

        todo.Property(x => x.CreatedAtUtc)
            .IsRequired();

        todo.HasIndex(x => x.CreatedAtUtc);
        todo.HasIndex(x => x.IsDone);
        todo.HasIndex(x => x.DeadlineUtc);
    }

    private static void ConfigureTodoTaskTag(ModelBuilder modelBuilder)
    {
        var todoTaskTag = modelBuilder.Entity<TodoTaskTag>();

        todoTaskTag.ToTable("TodoTaskTags");
        todoTaskTag.HasKey(x => x.Id);

        todoTaskTag.Property(x => x.Tag)
            .IsRequired()
            .HasMaxLength(200);

        todoTaskTag.HasIndex(x => x.TodoTaskId);
        todoTaskTag.HasIndex(x => new { x.TodoTaskId, x.Tag }).IsUnique();

        todoTaskTag.HasOne(x => x.TodoTask)
            .WithMany(x => x.TodoTaskTags)
            .HasForeignKey(x => x.TodoTaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureMicroHabit(ModelBuilder modelBuilder)
    {
        var habit = modelBuilder.Entity<MicroHabit>();

        habit.ToTable("MicroHabits");
        habit.HasKey(x => x.Id);

        habit.Property(x => x.TaskName)
            .IsRequired()
            .HasMaxLength(200);

        habit.Property(x => x.Priority)
            .HasConversion<int>();

        habit.Property(x => x.RenewalIntervalDays)
            .IsRequired()
            .HasDefaultValue(1);

        habit.Property(x => x.CreatedAtUtc)
            .IsRequired();

        habit.HasIndex(x => x.CreatedAtUtc);
        habit.HasIndex(x => x.IsDone);
        habit.HasIndex(x => x.LastCompletedAtUtc);
        habit.HasIndex(x => x.Order);
    }

    private static void ConfigureMicroHabitCompletion(ModelBuilder modelBuilder)
    {
        var completion = modelBuilder.Entity<MicroHabitCompletion>();

        completion.ToTable("MicroHabitCompletions");
        completion.HasKey(x => x.Id);

        completion.Property(x => x.CompletedAtUtc)
            .IsRequired();

        completion.HasIndex(x => new { x.MicroHabitId, x.CompletedAtUtc });

        completion.HasOne(x => x.MicroHabit)
            .WithMany(x => x.Completions)
            .HasForeignKey(x => x.MicroHabitId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureMicroHabitTag(ModelBuilder modelBuilder)
    {
        var tag = modelBuilder.Entity<MicroHabitTag>();

        tag.ToTable("MicroHabitTags");
        tag.HasKey(x => x.Id);

        tag.Property(x => x.Tag)
            .IsRequired()
            .HasMaxLength(200);

        tag.HasIndex(x => x.MicroHabitId);
        tag.HasIndex(x => new { x.MicroHabitId, x.Tag }).IsUnique();

        tag.HasOne(x => x.MicroHabit)
            .WithMany(x => x.MicroHabitTags)
            .HasForeignKey(x => x.MicroHabitId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureNote(ModelBuilder modelBuilder)
    {
        var note = modelBuilder.Entity<Note>();

        note.ToTable("Notes");
        note.HasKey(x => x.Id);

        note.Property(x => x.Body)
            .IsRequired()
            .HasMaxLength(8000);

        note.Property(x => x.CreatedAtUtc).IsRequired();
        note.Property(x => x.ModifiedAtUtc).IsRequired();
        note.Property(x => x.IsRemoved).IsRequired().HasDefaultValue(false);
        note.Property(x => x.IsPinned).IsRequired().HasDefaultValue(false);

        note.HasIndex(x => x.ModifiedAtUtc);
        note.HasIndex(x => x.IsRemoved);
    }

    private static void ConfigureNoteTag(ModelBuilder modelBuilder)
    {
        var noteTag = modelBuilder.Entity<NoteTag>();

        noteTag.ToTable("NoteTags");
        noteTag.HasKey(x => x.Id);

        noteTag.Property(x => x.Tag)
            .IsRequired()
            .HasMaxLength(200);

        noteTag.HasIndex(x => x.NoteId);
        noteTag.HasIndex(x => new { x.NoteId, x.Tag }).IsUnique();

        noteTag.HasOne(x => x.Note)
            .WithMany(x => x.NoteTags)
            .HasForeignKey(x => x.NoteId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureCalendarEvent(ModelBuilder modelBuilder)
    {
        var calendarEvent = modelBuilder.Entity<CalendarEvent>();

        calendarEvent.ToTable("CalendarEvents");
        calendarEvent.HasKey(x => x.Id);

        calendarEvent.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        calendarEvent.Property(x => x.Description)
            .HasMaxLength(4000);

        calendarEvent.Property(x => x.StartsAtUtc).IsRequired();

        calendarEvent.Property(x => x.IsRecurringAnnual)
            .IsRequired()
            .HasDefaultValue(false);

        calendarEvent.Property(x => x.Order)
            .IsRequired()
            .HasDefaultValue(0);

        calendarEvent.HasIndex(x => x.StartsAtUtc);
        calendarEvent.HasIndex(x => x.Order);
    }

    private static void ConfigureCalendarEventTag(ModelBuilder modelBuilder)
    {
        var calendarEventTag = modelBuilder.Entity<CalendarEventTag>();

        calendarEventTag.ToTable("CalendarEventTags");
        calendarEventTag.HasKey(x => x.Id);

        calendarEventTag.Property(x => x.Tag)
            .IsRequired()
            .HasMaxLength(200);

        calendarEventTag.HasIndex(x => x.CalendarEventId);
        calendarEventTag.HasIndex(x => new { x.CalendarEventId, x.Tag }).IsUnique();

        calendarEventTag.HasOne(x => x.CalendarEvent)
            .WithMany(x => x.CalendarEventTags)
            .HasForeignKey(x => x.CalendarEventId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureEventReminder(ModelBuilder modelBuilder)
    {
        var eventReminder = modelBuilder.Entity<EventReminder>();

        eventReminder.ToTable("EventReminders");
        eventReminder.HasKey(x => x.Id);

        eventReminder.Property(x => x.OptionKey)
            .IsRequired()
            .HasMaxLength(50);

        eventReminder.Property(x => x.RuleJson)
            .IsRequired()
            .HasMaxLength(2000);

        eventReminder.Property(x => x.TriggerAtUtc)
            .IsRequired();

        eventReminder.Property(x => x.IsTriggered)
            .IsRequired()
            .HasDefaultValue(false);

        eventReminder.HasIndex(x => x.EventId);
        eventReminder.HasIndex(x => x.TriggerAtUtc);

        eventReminder.HasOne(x => x.CalendarEvent)
            .WithMany(x => x.Reminders)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureTag(ModelBuilder modelBuilder)
    {
        var tag = modelBuilder.Entity<Tag>();

        tag.ToTable("Tags");
        tag.HasKey(x => x.Id);

        tag.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        tag.Property(x => x.Color)
            .IsRequired()
            .HasMaxLength(7);

        tag.Property(x => x.Icon)
            .IsRequired()
            .HasMaxLength(200);

        tag.Property(x => x.Category)
            .HasMaxLength(200);

        tag.HasIndex(x => x.Name).IsUnique();
        tag.HasIndex(x => x.Order);
    }

    private static void ConfigureTagCategory(ModelBuilder modelBuilder)
    {
        var category = modelBuilder.Entity<TagCategory>();

        category.ToTable("TagCategories");
        category.HasKey(x => x.Id);

        category.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        category.Property(x => x.Color)
            .IsRequired()
            .HasMaxLength(7);

        category.HasIndex(x => x.Name).IsUnique();
    }

    private static void ConfigureMapPlace(ModelBuilder modelBuilder)
    {
        var place = modelBuilder.Entity<MapPlace>();

        place.ToTable("MapPlaces");
        place.HasKey(x => x.Id);

        place.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        place.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);

        place.Property(x => x.Region)
            .IsRequired()
            .HasMaxLength(100);

        place.Property(x => x.PlaceType)
            .IsRequired()
            .HasMaxLength(50);

        place.Property(x => x.DetailsJson)
            .IsRequired();

        place.Property(x => x.TagsJson)
            .IsRequired()
            .HasDefaultValue("[]");

        place.Property(x => x.ExternalSlug)
            .HasMaxLength(100);

        place.Property(x => x.CreatedAtUtc).IsRequired();
        place.Property(x => x.ModifiedAtUtc).IsRequired();
        place.Property(x => x.IsRemoved).IsRequired().HasDefaultValue(false);
        place.Property(x => x.IsBase).IsRequired().HasDefaultValue(false);

        place.HasIndex(x => x.Name);
        place.HasIndex(x => x.Country);
        place.HasIndex(x => x.Region);
        place.HasIndex(x => x.PlaceType);
        place.HasIndex(x => x.ExternalSlug).IsUnique();
        place.HasIndex(x => x.IsRemoved);
    }

    private static void ConfigureMapTrip(ModelBuilder modelBuilder)
    {
        var trip = modelBuilder.Entity<MapTrip>();

        trip.ToTable("MapTrips");
        trip.HasKey(x => x.Id);

        trip.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        trip.Property(x => x.Country)
            .IsRequired()
            .HasMaxLength(100);

        trip.Property(x => x.Region)
            .IsRequired()
            .HasMaxLength(100);

        trip.Property(x => x.DetailsJson)
            .IsRequired();

        trip.Property(x => x.ExternalSlug)
            .HasMaxLength(100);

        trip.Property(x => x.CreatedAtUtc).IsRequired();
        trip.Property(x => x.ModifiedAtUtc).IsRequired();
        trip.Property(x => x.IsRemoved).IsRequired().HasDefaultValue(false);
        trip.Property(x => x.IsCustom).IsRequired().HasDefaultValue(false);

        trip.HasIndex(x => x.Name);
        trip.HasIndex(x => x.Country);
        trip.HasIndex(x => x.Region);
        trip.HasIndex(x => x.IsCustom);
        trip.HasIndex(x => x.ExternalSlug).IsUnique();
        trip.HasIndex(x => x.IsRemoved);
    }
}
