namespace MauiMudBlazor.PlaywrightTests.Support.Features.Shared;

public sealed record MainPageRoute(
    string Route,
    string NavLabel,
    string ScreenshotFileName,
    string PageHeadingText,
    bool WaitForWeatherLoad = false);

public static class MainPageRoutes
{
    public static IReadOnlyList<MainPageRoute> All =>
    [
        new("/dashboard", AppLabels.DashboardTitle, "pulpit.png", AppLabels.DashboardTitle),
        new("/", AppLabels.Calendar, "kalendarz.png", AppLabels.Calendar),
        new("/upcoming-events", AppLabels.UpcomingEventsTitle, "nadchodzace-wydarzenia.png", AppLabels.UpcomingEventsTitle),
        new("/daily-plan", AppLabels.DashboardLinkDailyPlan, "plan-dnia.png", AppLabels.DashboardLinkDailyPlan),
        new("/todo", AppLabels.Todo, "lista-zadan.png", AppLabels.TodoTitle),
        new("/micro-habits", AppLabels.MicroHabitTitle, "mikronawyki.png", AppLabels.MicroHabitTitle),
        new("/notes", AppLabels.Notes, "notatki.png", AppLabels.NotesTitle),
        new("/notes/tag-colors", AppLabels.TagColorsTitle, "lista-tagow.png", AppLabels.TagColorsTitle),
        new("/summary", AppLabels.SummaryTitle, "podsumowanie.png", AppLabels.SummaryTitle),
        new("/sun-moon", AppLabels.SunMoonTitle, "informacje-o-dniu.png", AppLabels.SunMoonTitle, WaitForWeatherLoad: true),
        new("/settings", AppLabels.Settings, "ustawienia.png", AppLabels.SettingsTitle),
        new("/map", AppLabels.MapTitle, "mapa.png", AppLabels.MapTitle),
    ];
}
