namespace MauiMudBlazor.Data;

public static class TagListNormalizer
{
    public static List<string> Normalize(IReadOnlyList<string> tags)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in tags)
        {
            var s = t.Trim();
            if (s.Length > 0)
                set.Add(s);
        }

        return set.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    }
}
