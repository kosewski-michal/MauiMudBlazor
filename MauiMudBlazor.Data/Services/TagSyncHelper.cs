namespace MauiMudBlazor.Data.Services;

/// <summary>
/// Helper class for synchronizing tags between entities and the database.
/// Eliminates duplicate tag update logic across repositories.
/// </summary>
public static class TagSyncHelper
{
    /// <summary>
    /// Synchronizes tags for an entity by comparing desired tags with current tags
    /// and performing necessary add/remove operations.
    /// </summary>
    /// <typeparam name="TEntity">The entity type</typeparam>
    /// <typeparam name="TTag">The tag type (e.g., NoteTag, TodoTaskTag, CalendarEventTag)</typeparam>
    /// <param name="entity">The entity whose tags are being synchronized</param>
    /// <param name="currentTags">The current collection of tags on the entity</param>
    /// <param name="desiredTagNames">The desired tag names</param>
    /// <param name="createTag">Function to create a new tag instance from a tag name</param>
    /// <param name="getTagName">Function to get the tag name from a tag instance</param>
    /// <param name="removeTag">Action to remove a tag from the database context</param>
    public static void SyncTags<TEntity, TTag>(
        TEntity entity,
        ICollection<TTag> currentTags,
        IEnumerable<string> desiredTagNames,
        Func<string, TTag> createTag,
        Func<TTag, string> getTagName,
        Action<TTag> removeTag)
        where TTag : class
    {
        var desired = new HashSet<string>(desiredTagNames);
        var current = currentTags.ToDictionary(getTagName);

        // Remove tags that are no longer desired
        foreach (var tag in current.Values.Where(t => !desired.Contains(getTagName(t))))
        {
            removeTag(tag);
        }

        // Add new tags that are desired but not present
        foreach (var tagName in desired.Where(t => !current.ContainsKey(t)))
        {
            currentTags.Add(createTag(tagName));
        }
    }
}
