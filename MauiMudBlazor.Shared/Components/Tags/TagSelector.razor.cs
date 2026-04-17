using MauiMudBlazor.Shared.Models;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace MauiMudBlazor.Shared.Components.Tags;

public partial class TagSelector
{
    public enum TagSelectorMode
    {
        Filter,
        Edit
    }

    private readonly List<string> _customTags = [];

    private readonly HashSet<string> _filterTags = new(StringComparer.OrdinalIgnoreCase);

    private readonly List<string> _selectedTags = [];

    private string? _lastTagsFingerprint;
    private string _tagInput = string.Empty;

    [Inject] private ITagColorService TagColors { get; set; } = null!;

    [Parameter] public TagSelectorMode Mode { get; set; } = TagSelectorMode.Edit;

    [Parameter] public bool ShowCaption { get; set; } = true;

    [Parameter] public string Caption { get; set; } = "Tagi";

    [Parameter] public List<string> Tags { get; set; } = [];

    [Parameter] public EventCallback<List<string>> TagsChanged { get; set; }

    [Parameter] public string? CategoryFilter { get; set; }

    [Parameter] public int? MaxSelection { get; set; }

    [Parameter] public bool AllowCustomTags { get; set; } = true;

    protected override void OnParametersSet()
    {
        if (Mode == TagSelectorMode.Filter)
        {
            _filterTags.Clear();
            foreach (var tag in Tags)
                _filterTags.Add(tag);
        }
        else
        {
            var fingerprint = TagListSyncHelper.Fingerprint(Tags);
            if (fingerprint == _lastTagsFingerprint) return;
            _lastTagsFingerprint = fingerprint;
            SyncFromTags(Tags);
        }
    }

    private Task HandleFilterTagToggle(TagFilterToggle e)
    {
        ToggleFilterTag(e.Label, e.IsSelected);
        return Task.CompletedTask;
    }

    private void OnTagInputChangedHandler(string v)
    {
        _tagInput = v;
    }

    private void ToggleFilterTag(string label, bool selected)
    {
        if (selected)
            _filterTags.Add(label);
        else
            _filterTags.Remove(label);

        NotifyFilterTagsChanged();
    }

    private void NotifyFilterTagsChanged()
    {
        var list = _filterTags.ToList();
        TagsChanged.InvokeAsync(list);
    }

    private IEnumerable<string> GetCustomTags()
    {
        if (Mode == TagSelectorMode.Filter)
        {
            var allTags = TagColors.GetOrderedTags(CategoryFilter);
            return Tags.Where(t => !allTags.Contains(t, StringComparer.OrdinalIgnoreCase));
        }

        return _customTags;
    }

    private async Task ToggleTag(string tagName, bool selected)
    {
        if (MaxSelection == 1)
        {
            _selectedTags.Clear();
            if (selected)
                _selectedTags.Add(tagName);
            await NotifyTagsChangedAsync();
            return;
        }

        if (selected)
            _selectedTags.Add(tagName);
        else
            _selectedTags.Remove(tagName);

        await NotifyTagsChangedAsync();
    }

    private Task HandleToggleTag(string tagName)
    {
        var isSelected = _selectedTags.Contains(tagName, StringComparer.OrdinalIgnoreCase);
        return ToggleTag(tagName, !isSelected);
    }

    private async Task NotifyTagsChangedAsync()
    {
        var list = TagListSyncHelper.BuildMergedLabels(_selectedTags, _customTags);
        _lastTagsFingerprint = TagListSyncHelper.Fingerprint(list);
        var outList = list.ToList();
        await TagsChanged.InvokeAsync(outList);
    }

    private void SyncFromTags(IReadOnlyList<string> tags)
    {
        _selectedTags.Clear();
        _customTags.Clear();

        if (tags is null) return;

        var allTags = TagColors.GetOrderedTags(CategoryFilter);
        foreach (var t in tags)
            if (allTags.Contains(t, StringComparer.OrdinalIgnoreCase))
                _selectedTags.Add(t);
            else
                _customTags.Add(t);

        _tagInput = string.Empty;

        StateHasChanged();
    }

    private void CommitPendingTagInput()
    {
        TagListSyncHelper.CommitPendingCustomInput(_tagInput, _customTags, v => _tagInput = v);
    }

    private async Task TryAddTagAsync()
    {
        CommitPendingTagInput();
        await NotifyTagsChangedAsync();
    }

    private async Task RemoveCustomTagAsync(string tag)
    {
        _customTags.RemoveAll(x => string.Equals(x, tag, StringComparison.OrdinalIgnoreCase));
        await NotifyTagsChangedAsync();
    }

    private async Task OnTagKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            await TryAddTagAsync();
    }
}
