using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagComposer
{
    private readonly List<string> _customTags = [];

    private readonly List<string> _selectedTags = [];
    private bool _expanded;
    private string? _lastTagsFingerprint;
    private string _tagInput = string.Empty;
    private string _tagSearch = string.Empty;
    [Inject] private ITagColorService TagColors { get; set; } = null!;


    [Parameter] public string Caption { get; set; } = "Tagi";
    [Parameter] public List<string> Tags { get; set; } = [];
    [Parameter] public EventCallback<List<string>> TagsChanged { get; set; }
    [Parameter] public bool Expanded { get; set; } = true;

    protected override void OnInitialized()
    {
        _expanded = Expanded;
    }

    protected override void OnParametersSet()
    {
        var fingerprint = TagListSyncHelper.Fingerprint(Tags);
        if (fingerprint == _lastTagsFingerprint) return;
        _lastTagsFingerprint = fingerprint;
        SyncFromTags(Tags);
    }

    private void OnExpandedChanged(bool expanded)
    {
        _expanded = expanded;
    }

    private void SyncFromTags(IReadOnlyList<string> tags)
    {
        _selectedTags.Clear();
        _customTags.Clear();

        if (tags is null) return;

        var allTags = TagColors.GetOrderedTags();
        foreach (var t in tags)
            if (allTags.Contains(t, StringComparer.OrdinalIgnoreCase))
                _selectedTags.Add(t);
            else
                _customTags.Add(t);

        _tagInput = string.Empty;
    }

    private async Task ToggleTag(string tagName, bool selected)
    {
        if (selected) _selectedTags.Add(tagName);
        else _selectedTags.Remove(tagName);
        await NotifyTagsChangedAsync();
    }

    private async Task NotifyTagsChangedAsync()
    {
        var list = TagListSyncHelper.BuildMergedLabels(_selectedTags, _customTags);
        _lastTagsFingerprint = TagListSyncHelper.Fingerprint(list);
        await TagsChanged.InvokeAsync(list);
    }

    public bool HasUncommittedInput => !string.IsNullOrWhiteSpace(_tagInput);

    public async Task CommitPendingCustomTagAsync()
    {
        if (!string.IsNullOrWhiteSpace(_tagInput))
        {
            TagListSyncHelper.CommitPendingCustomInput(_tagInput, _customTags, v => _tagInput = v);
            await NotifyTagsChangedAsync();
        }
    }

    private async Task TryAddTagAsync()
    {
        TagListSyncHelper.CommitPendingCustomInput(_tagInput, _customTags, v => _tagInput = v);
        await NotifyTagsChangedAsync();
    }

    private async Task RemoveCustomTagAsync(string tag)
    {
        _customTags.RemoveAll(x => string.Equals(x, tag, StringComparison.OrdinalIgnoreCase));
        await NotifyTagsChangedAsync();
    }

    private async Task OnTagKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter") await TryAddTagAsync();
    }

    private void OnTagSearchChanged(string? value)
    {
        _tagSearch = value ?? string.Empty;
    }

    private IReadOnlyList<string> GetVisibleCatalogTags()
    {
        var tags = TagColors.GetOrderedTags();
        if (string.IsNullOrWhiteSpace(_tagSearch))
            return tags;

        var query = _tagSearch.Trim();
        return tags
            .Where(tag => tag.Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
