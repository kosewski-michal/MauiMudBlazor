namespace MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

public sealed record AddEntryDialogAction(
    string Route,
    string ScreenshotFileName,
    string EntryText,
    string RequiredFieldLabel,
    string SaveButtonLabel,
    string? ButtonLabel = null,
    string? ButtonSelector = null,
    string? DeleteAriaLabel = null,
    string? DeleteTestId = null,
    string? SaveButtonTestId = null,
    bool SupportsCleanup = true);

public static class AddEntryDialogActions
{
    public static AddEntryDialogAction Calendar => new(
        "/calendar",
        "kalendarz-po-dodaniu.png",
        "PW wydarzenie kalendarz",
        AppLabels.EventTitle,
        AppLabels.DialogSave,
        ButtonSelector: "[data-testid='calendar-add-event']",
        DeleteAriaLabel: AppLabels.AriaDeleteEvent,
        DeleteTestId: "calendar-event-delete",
        SaveButtonTestId: "calendar-event-save");

    public static AddEntryDialogAction UpcomingEvents => new(
        "/upcoming-events",
        "nadchodzace-wydarzenia-po-dodaniu.png",
        "PW wydarzenie nadchodzace",
        AppLabels.EventTitle,
        AppLabels.DialogSave,
        ButtonSelector: "[data-testid='upcoming-events-add-event']",
        DeleteAriaLabel: AppLabels.AriaDeleteEvent,
        DeleteTestId: "calendar-event-delete",
        SaveButtonTestId: "calendar-event-save");

    public static AddEntryDialogAction DailyPlan => new(
        "/daily-plan",
        "plan-dnia-po-dodaniu.png",
        "PW wydarzenie plan dnia",
        AppLabels.EventTitle,
        AppLabels.DialogSave,
        SaveButtonTestId: "calendar-event-save");

    public static AddEntryDialogAction Todo => new(
        "/todo",
        "lista-zadan-po-dodaniu.png",
        "PW zadanie testowe",
        AppLabels.TodoTaskName,
        AppLabels.DialogSave,
        ButtonSelector: "[data-testid='todo-add-task']",
        SaveButtonTestId: "todo-dialog-save");

    public static AddEntryDialogAction MicroHabit => new(
        "/micro-habits",
        "mikronawyki-po-dodaniu.png",
        "PW mikronawyk testowy",
        AppLabels.MicroHabitName,
        AppLabels.DialogSave,
        ButtonSelector: "[data-testid='micro-habit-add']",
        SaveButtonTestId: "micro-habit-dialog-save");

    public static AddEntryDialogAction Notes => new(
        "/notes",
        "notatki-po-dodaniu.png",
        "PW tresc notatki testowej",
        AppLabels.NoteContent,
        AppLabels.DialogSave,
        ButtonSelector: "[data-testid='notes-add-note']",
        SaveButtonTestId: "note-dialog-save");

    public static AddEntryDialogAction TagColors => new(
        "/notes/tag-colors",
        "kolory-tagow-po-dodaniu.png",
        "pw-tag-test",
        AppLabels.TagNameLabel,
        AppLabels.ActionAdd,
        ButtonSelector: "[data-testid='tag-colors-add-tag']",
        SaveButtonTestId: "add-tag-submit",
        SupportsCleanup: false);

    public static IReadOnlyList<AddEntryDialogAction> All { get; } = [];
}
