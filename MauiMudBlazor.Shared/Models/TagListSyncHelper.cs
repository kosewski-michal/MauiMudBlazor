namespace MauiMudBlazor.Shared.Models;

public static class TagListSyncHelper
{
    public static string Fingerprint(IReadOnlyList<string>? tags)
    {
        if (tags is null || tags.Count == 0)
            return string.Empty;

        return string.Join('\u001f', tags);
    }

    public static List<string> BuildMergedLabels(List<string> selectedTags, List<string> customTags)
    {
        var list = selectedTags.ToList();

        foreach (var c in customTags.Where(c =>
                     !list.Any(x => string.Equals(x, c, StringComparison.OrdinalIgnoreCase)))) list.Add(c);

        return list;
    }

    public static void CommitPendingCustomInput(
        string? rawInput,
        List<string> customTags,
        Action<string> setInputField)
    {
        var t = rawInput?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(t))
            return;

        if (customTags.Contains(t, StringComparer.OrdinalIgnoreCase))
        {
            setInputField(string.Empty);
            return;
        }

        customTags.Add(t);
        setInputField(string.Empty);
    }
}
