namespace MauiMudBlazor.Shared.Common;

/// <summary>
/// Short technical screen names for DevMode overlays.
/// Longer paths must be listed before their prefixes (e.g. /notes/deleted before /notes).
/// </summary>
public static class DevScreenNames
{
    private static readonly (string Path, string Name)[] Routes =
    [
        ("/dashboard", "Dashboard"),
        ("/upcoming-events", "UpcomingEvents"),
        ("/daily-plan", "DailyPlan"),
        ("/todo", "Todo"),
        ("/micro-habits", "MicroHabits"),
        ("/notes/deleted", "DeletedNotes"),
        ("/notes/tag-colors", "TagColors"),
        ("/notes", "Notes"),
        ("/summary", "Summary"),
        ("/sun-moon", "SunMoon"),
        ("/map", "Map"),
        ("/settings", "Settings"),
        ("/virtualization-test", "VirtualizationTest"),
        ("/", "Calendar")
    ];

    public static string? Resolve(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return null;

        var path = relativePath.Trim();
        var queryIndex = path.IndexOf('?', StringComparison.Ordinal);
        if (queryIndex >= 0)
            path = path[..queryIndex];

        var hashIndex = path.IndexOf('#', StringComparison.Ordinal);
        if (hashIndex >= 0)
            path = path[..hashIndex];

        if (path.Length > 1 && path.EndsWith('/'))
            path = path.TrimEnd('/');

        if (!path.StartsWith('/'))
            path = "/" + path;

        foreach (var (route, name) in Routes)
        {
            if (string.Equals(path, route, StringComparison.OrdinalIgnoreCase))
                return name;
        }

        return null;
    }
}
