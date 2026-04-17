namespace MauiMudBlazor.Shared.Services;

public interface ITagColorService
{
    string GetColor(string tag);
    string GetIcon(string tag);

    /// <summary>Inline CSS for MudChip background + contrasting text.</summary>
    string GetChipStyle(string tagLabel);

    /// <summary>Get the user-defined order of tags.</summary>
    List<string> GetTagOrder();

    /// <summary>Set the user-defined order of tags.</summary>
    void SetTagOrder(List<string>? tagOrder);

    /// <summary>Get tags ordered according to user preference, optionally filtered by category.</summary>
    List<string> GetOrderedTags(string? category = null);

    /// <summary>Get hex color for a tag.</summary>
    string GetHexForTag(string tagLabel);

    /// <summary>Set hex color for a tag.</summary>
    void SetHexForTag(string tagLabel, string hex);

    /// <summary>Set icon for a tag.</summary>
    void SetIconForTag(string tagLabel, string icon);

    /// <summary>Get icon for a tag.</summary>
    Task<string> GetIconAsync(string tag);

    /// <summary>Get hex color for a tag.</summary>
    Task<string> GetHexForTagAsync(string tagLabel);

    /// <summary>Set hex color for a tag.</summary>
    Task SetHexForTagAsync(string tagLabel, string hex);

    /// <summary>Set icon for a tag.</summary>
    Task SetIconForTagAsync(string tagLabel, string icon);

    /// <summary>Get the user-defined order of tags.</summary>
    Task<List<string>> GetTagOrderAsync();

    /// <summary>Set the user-defined order of tags.</summary>
    Task SetTagOrderAsync(List<string>? tagOrder);

    /// <summary>Get tags ordered according to user preference, optionally filtered by category.</summary>
    Task<List<string>> GetOrderedTagsAsync(string? category = null);

    /// <summary>Ensure custom tags exist in database with default gray color and no icon.</summary>
    Task EnsureCustomTagsExistAsync(IEnumerable<string> tagNames);

    /// <summary>Reload tag colors, icons and order from the database.</summary>
    Task ReloadFromDatabaseAsync();
}
