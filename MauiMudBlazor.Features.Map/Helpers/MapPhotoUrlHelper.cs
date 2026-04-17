namespace MauiMudBlazor.Features.Map.Helpers;

public static class MapPhotoUrlHelper
{
    public static List<string> NormalizePhotoUrls(IEnumerable<string> urls, string dataDirectory)
    {
        return urls
            .Select(u => NormalizePhotoUrl(u, dataDirectory))
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string? NormalizePhotoUrl(string url, string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        var trimmed = url.Trim();
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
            return trimmed;

        var relative = trimmed
            .Replace("./", "", StringComparison.Ordinal)
            .Replace('\\', '/')
            .TrimStart('/');

        if (relative.StartsWith("data/", StringComparison.OrdinalIgnoreCase))
            relative = relative["data/".Length..];

        var absolute = Path.GetFullPath(Path.Combine(dataDirectory, relative));
        if (!File.Exists(absolute))
            return null;

        return new Uri(absolute).AbsoluteUri;
    }

    public static string? ForDisplay(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
            return url;

        return null;
    }
}
