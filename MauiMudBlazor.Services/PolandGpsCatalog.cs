using System.Globalization;
using MauiMudBlazor.Shared.Models;

namespace MauiMudBlazor.Services;

public sealed record PolandCityEntry(string City, double Latitude, double Longitude);

public static class PolandGpsCatalog
{
    private const string EmbeddedResourceName = "MauiMudBlazor.Services.Resources.poland-gps.csv";
    private static readonly object LoadLock = new();
    private static IReadOnlyList<PolandCityEntry>? _cities;

    public static IReadOnlyList<PolandCityEntry> Cities
    {
        get
        {
            EnsureLoaded();
            return _cities!;
        }
    }

    public static Task<IEnumerable<PolandCityEntry>> SearchCitiesAsync(string value, CancellationToken _)
    {
        EnsureLoaded();
        if (string.IsNullOrWhiteSpace(value))
            return Task.FromResult(Cities.Take(25).AsEnumerable());

        var query = value.Trim();
        var results = Cities
            .Where(c => c.City.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(25);
        return Task.FromResult(results);
    }

    public static PolandCityEntry? FindByCityName(string? cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            return null;

        EnsureLoaded();
        return Cities.FirstOrDefault(c =>
            string.Equals(c.City, cityName.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    private static void EnsureLoaded()
    {
        if (_cities is not null)
            return;

        lock (LoadLock)
        {
            if (_cities is not null)
                return;

            using var stream = typeof(PolandGpsCatalog).Assembly.GetManifestResourceStream(EmbeddedResourceName)
                ?? throw new FileNotFoundException($"Poland GPS data resource not found: {EmbeddedResourceName}");
            using var reader = new StreamReader(stream);

            var entries = new List<PolandCityEntry>();
            var skipHeader = true;
            while (reader.ReadLine() is { } line)
            {
                if (skipHeader)
                {
                    skipHeader = false;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');
                if (parts.Length < 3)
                    continue;

                var city = parts[0].Trim();
                var lat = double.Parse(parts[1], CultureInfo.InvariantCulture);
                var lng = double.Parse(parts[2], CultureInfo.InvariantCulture);
                entries.Add(new PolandCityEntry(city, lat, lng));
            }

            _cities = entries;
        }
    }
}
