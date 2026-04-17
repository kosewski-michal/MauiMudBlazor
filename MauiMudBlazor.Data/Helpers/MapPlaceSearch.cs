namespace MauiMudBlazor.Data.Helpers;

public static class MapPlaceSearch
{
    public static IReadOnlyList<string> GetTokens(string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return [];

        var st = searchText.Trim().ToLowerInvariant();
        var tokens = new List<string> { st };
        if (st.Contains("majork", StringComparison.Ordinal))
            tokens.Add("mallorca");
        else if (st.Contains("mallorc", StringComparison.Ordinal))
            tokens.Add("majorka");

        return tokens;
    }

    public static bool Matches(string name, string country, string region, string? searchText)
    {
        var tokens = GetTokens(searchText);
        if (tokens.Count == 0)
            return true;

        return tokens.Any(t =>
            Contains(name, t) || Contains(country, t) || Contains(region, t));
    }

    private static bool Contains(string value, string token) =>
        !string.IsNullOrEmpty(value) && value.Contains(token, StringComparison.OrdinalIgnoreCase);
}
