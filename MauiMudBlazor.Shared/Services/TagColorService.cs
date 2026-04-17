using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;

namespace MauiMudBlazor.Shared.Services;

public sealed class TagColorService(ITagRepository tagRepository) : ITagColorService
{
    private static readonly string[] DefaultPastelHex =
    [
        "#FFB3BA", "#FFDFBA", "#FFFFBA", "#BAFFC9",
        "#BAE1FF", "#E0BBE4", "#FEC8D8", "#D4C4E8"
    ];

    private readonly Dictionary<string, string> _hexByTag = new();
    private readonly Dictionary<string, string> _iconByTag = new();
    private readonly Dictionary<string, string?> _categoryByTag = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _tagOrder = new();

    private bool _loaded;

    public async Task<string> GetHexForTagAsync(string tagLabel)
    {
        await EnsureLoadedAsync();

        if (string.IsNullOrWhiteSpace(tagLabel))
            return DefaultPastelHex[0];

        var key = tagLabel.Trim();

        lock (_hexByTag)
        {
            if (_hexByTag.TryGetValue(key, out var hex))
                return NormalizeHex(hex);
        }

        return PastelHexForUnknownCustom(key);
    }

    /// <summary>
    /// Gets the hex color for a tag synchronously. Assumes data is already loaded.
    /// Use GetHexForTagAsync for async access that ensures loading.
    /// </summary>
    public string GetHexForTag(string tagLabel)
    {
        EnsureLoaded();

        if (string.IsNullOrWhiteSpace(tagLabel))
            return DefaultPastelHex[0];

        var key = tagLabel.Trim();

        lock (_hexByTag)
        {
            if (_hexByTag.TryGetValue(key, out var hex))
                return NormalizeHex(hex);
        }

        return PastelHexForUnknownCustom(key);
    }

    public async Task SetHexForTagAsync(string tagLabel, string hex)
    {
        if (string.IsNullOrWhiteSpace(tagLabel))
            return;

        await EnsureLoadedAsync();

        var key = tagLabel.Trim();
        var normalized = NormalizeHex(hex);

        var tag = await tagRepository.GetByNameAsync(key);
        if (tag != null)
        {
            tag.Color = normalized;
            await tagRepository.UpdateAsync(tag);
        }

        lock (_hexByTag)
        {
            _hexByTag[key] = normalized;
        }
    }

    public void SetHexForTag(string tagLabel, string hex)
    {
        SetHexForTagAsync(tagLabel, hex).GetAwaiter().GetResult();
    }

    public async Task SetIconForTagAsync(string tagLabel, string icon)
    {
        if (string.IsNullOrWhiteSpace(tagLabel))
            return;

        await EnsureLoadedAsync();

        var key = tagLabel.Trim();

        var tag = await tagRepository.GetByNameAsync(key);
        if (tag != null)
        {
            tag.Icon = icon;
            await tagRepository.UpdateAsync(tag);
        }

        lock (_iconByTag)
        {
            _iconByTag[key] = IconHelper.GetIcon(icon);
        }
    }

    public void SetIconForTag(string tagLabel, string icon)
    {
        SetIconForTagAsync(tagLabel, icon).GetAwaiter().GetResult();
    }

    public string GetColor(string tag)
    {
        return GetHexForTagAsync(tag).GetAwaiter().GetResult();
    }

    public async Task<string> GetIconAsync(string tag)
    {
        await EnsureLoadedAsync();

        if (string.IsNullOrWhiteSpace(tag))
            return string.Empty;

        var key = tag.Trim();

        lock (_iconByTag)
        {
            if (_iconByTag.TryGetValue(key, out var icon))
                return icon;
        }

        return string.Empty;
    }

    /// <summary>
    /// Gets the icon for a tag synchronously. Assumes data is already loaded.
    /// Use GetIconAsync for async access that ensures loading.
    /// </summary>
    public string GetIcon(string tag)
    {
        EnsureLoaded();

        if (string.IsNullOrWhiteSpace(tag))
            return string.Empty;

        var key = tag.Trim();

        lock (_iconByTag)
        {
            if (_iconByTag.TryGetValue(key, out var icon))
                return icon;
        }

        return string.Empty;
    }

    //public string GetEmoji(string tag)
    //{
    //    return string.Empty;
    //}

    //public string GetLabel(string tag)
    //{
    //    return tag;
    //}

    public string GetChipStyle(string tagLabel)
    {
        var bg = GetHexForTag(tagLabel);
        var fg = ContrastingTextHex(bg);
        return $"background-color:{bg};color:{fg};";
    }

    public async Task<List<string>> GetTagOrderAsync()
    {
        await EnsureLoadedAsync();

        lock (_tagOrder)
        {
            return [.. _tagOrder];
        }
    }

    /// <summary>
    /// Gets the tag order synchronously. Assumes data is already loaded.
    /// Use GetTagOrderAsync for async access that ensures loading.
    /// </summary>
    public List<string> GetTagOrder()
    {
        EnsureLoaded();

        lock (_tagOrder)
        {
            return [.. _tagOrder];
        }
    }

    public async Task SetTagOrderAsync(List<string>? tagOrder)
    {
        if (tagOrder == null)
            return;

        await EnsureLoadedAsync();

        var tags = await tagRepository.GetAllAsync();

        for (var i = 0; i < tagOrder.Count; i++)
        {
            var tag = tags.FirstOrDefault(t => t.Name == tagOrder[i]);
            if (tag != null)
            {
                tag.Order = i;
                await tagRepository.UpdateAsync(tag);
            }
        }

        lock (_tagOrder)
        {
            _tagOrder.Clear();
            _tagOrder.AddRange(tagOrder);
        }
    }

    public void SetTagOrder(List<string>? tagOrder)
    {
        SetTagOrderAsync(tagOrder).GetAwaiter().GetResult();
    }

    /// <summary>
    ///     Returns tags in the order saved by the user.
    /// </summary>
    public async Task<List<string>> GetOrderedTagsAsync(string? category = null)
    {
        await EnsureLoadedAsync();
        return FilterOrderedTags(category);
    }

    /// <summary>
    /// Gets ordered tags synchronously. Assumes data is already loaded.
    /// Use GetOrderedTagsAsync for async access that ensures loading.
    /// </summary>
    public List<string> GetOrderedTags(string? category = null)
    {
        EnsureLoaded();
        return FilterOrderedTags(category);
    }

    private List<string> FilterOrderedTags(string? category)
    {
        lock (_tagOrder)
        {
            if (string.IsNullOrWhiteSpace(category))
                return [.. _tagOrder];

            return _tagOrder
                .Where(name => _categoryByTag.TryGetValue(name, out var cat) &&
                               string.Equals(cat, category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }

    private void EnsureLoaded()
    {
        if (_loaded)
            return;

        EnsureLoadedAsync().ConfigureAwait(false).GetAwaiter().GetResult();
    }

    public async Task EnsureCustomTagsExistAsync(IEnumerable<string> tagNames)
    {
        var allTags = await tagRepository.GetAllAsync();
        var maxOrder = allTags.Any() ? allTags.Max(t => t.Order) : -1;
        var existingTagNames = allTags.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var tagName in tagNames)
        {
            var trimmedName = tagName.Trim();
            if (string.IsNullOrEmpty(trimmedName)) continue;

            if (!existingTagNames.Contains(trimmedName))
            {
                var newTag = new Tag
                {
                    Name = trimmedName,
                    Color = "#808080", // Gray
                    Icon = string.Empty, // No icon
                    Order = ++maxOrder
                };

                await tagRepository.CreateAsync(newTag);
                existingTagNames.Add(trimmedName);
            }
        }

        // Reload to include newly created tags
        await ReloadFromDatabaseAsync();
    }

    public async Task ReloadFromDatabaseAsync()
    {
        _loaded = false;
        await EnsureLoadedAsync();
    }

    private async Task EnsureLoadedAsync()
    {
        if (_loaded)
            return;

        var tags = await tagRepository.GetAllAsync();

        lock (_hexByTag)
            lock (_iconByTag)
                lock (_categoryByTag)
                    lock (_tagOrder)
                    {
                        _hexByTag.Clear();
                        _iconByTag.Clear();
                        _categoryByTag.Clear();
                        _tagOrder.Clear();

                        foreach (var tag in tags)
                        {
                            _hexByTag[tag.Name] = tag.Color;
                            _iconByTag[tag.Name] = IconHelper.GetIcon(tag.Icon);
                            _categoryByTag[tag.Name] = tag.Category;
                            _tagOrder.Add(tag.Name);
                        }

                        _loaded = true;
                    }
    }

    private static string PastelHexForUnknownCustom(string tag)
    {
        return DefaultPastelHex[Math.Abs(tag.GetHashCode(StringComparison.Ordinal)) % DefaultPastelHex.Length];
    }

    private static string NormalizeHex(string hex)
    {
        var s = hex.Trim();
        if (string.IsNullOrEmpty(s)) return DefaultPastelHex[0];
        if (!s.StartsWith('#')) s = "#" + s;
        return s.Length is 7 or 9 ? s.ToUpperInvariant() : DefaultPastelHex[0];
    }

    public static string ContrastingTextHex(string backgroundHex)
    {
        if (!TryParseRgb(backgroundHex, out var r, out var g, out var b)) return "#212121";
        var brightness = (r * 299 + g * 587 + b * 114) / 1000.0;
        return brightness > 145 ? "#1a1a1a" : "#fafafa";
    }

    internal static bool TryParseRgb(string hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        var s = hex.Trim();
        if (!s.StartsWith('#') || (s.Length != 7 && s.Length != 9)) return false;
        try
        {
            r = Convert.ToByte(s.Substring(1, 2), 16);
            g = Convert.ToByte(s.Substring(3, 2), 16);
            b = Convert.ToByte(s.Substring(5, 2), 16);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
