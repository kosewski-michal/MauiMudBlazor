using System.Globalization;

namespace MauiMudBlazor.Features.Astronomy.Helpers;

internal static class NameDaysCatalog
{
    private const string ResourceRelativePath = "Resources/imieniny.csv";
    private static readonly object LoadLock = new();
    private static IReadOnlyDictionary<(int Day, int Month), string>? _byDate;

    public static string? GetNameDays(int day, int month)
    {
        EnsureLoaded();
        return _byDate!.TryGetValue((day, month), out var names) ? names : null;
    }

    private static void EnsureLoaded()
    {
        if (_byDate is not null)
            return;

        lock (LoadLock)
        {
            if (_byDate is not null)
                return;

            _byDate = TryLoadFromEmbeddedResource()
                      ?? TryLoadFromFile()
                      ?? new Dictionary<(int Day, int Month), string>();
        }
    }

    private static Dictionary<(int Day, int Month), string>? TryLoadFromEmbeddedResource()
    {
        var assembly = typeof(NameDaysCatalog).Assembly;
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(name => name.EndsWith("imieniny.csv", StringComparison.OrdinalIgnoreCase));
        if (resourceName is null)
            return null;

        using var stream = assembly.GetManifestResourceStream(resourceName);
        return stream is null ? null : ParseCsv(stream);
    }

    private static Dictionary<(int Day, int Month), string>? TryLoadFromFile()
    {
        var path = Path.Combine(AppContext.BaseDirectory, ResourceRelativePath);
        if (!File.Exists(path))
            return null;

        using var stream = File.OpenRead(path);
        return ParseCsv(stream);
    }

    private static Dictionary<(int Day, int Month), string> ParseCsv(Stream stream)
    {
        using var reader = new StreamReader(stream);
        var entries = new Dictionary<(int Day, int Month), string>();
        var isHeader = true;

        while (reader.ReadLine() is { } line)
        {
            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var parts = line.Split(',', 3);
            if (parts.Length < 3)
                continue;

            var day = int.Parse(parts[0], CultureInfo.InvariantCulture);
            var month = int.Parse(parts[1], CultureInfo.InvariantCulture);
            entries[(day, month)] = parts[2].Trim();
        }

        return entries;
    }
}
