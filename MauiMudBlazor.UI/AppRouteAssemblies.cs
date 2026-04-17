using System.Reflection;
using MauiMudBlazor.Features.Astronomy.Pages;
using MauiMudBlazor.Features.Calendar.Pages;
using MauiMudBlazor.Features.Dashboard.Pages;
using MauiMudBlazor.Features.Map.Pages;
using MauiMudBlazor.Features.Notes.Pages;
using MauiMudBlazor.Features.Settings.Pages;
using MauiMudBlazor.Features.Summary.Pages;
using MauiMudBlazor.Features.Test.Pages;
using MauiMudBlazor.Features.Todos.Pages;

namespace MauiMudBlazor.UI;

public static class AppRouteAssemblies
{
    public static IEnumerable<Assembly> Get() =>
    [
        typeof(DashboardPage).Assembly,
        typeof(CalendarPage).Assembly,
        typeof(NotesPage).Assembly,
        typeof(TodoPage).Assembly,
        typeof(SettingsPage).Assembly,
        typeof(SummaryPage).Assembly,
        typeof(SunMoonPage).Assembly,
        typeof(VirtualizationTestPage).Assembly,
        typeof(MapPage).Assembly
    ];
}
