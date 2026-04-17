using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Settings.Dialogs;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Utilities;

namespace MauiMudBlazor.Features.Settings.Pages;

public partial class TagColorsPage
{
    private readonly Dictionary<string, MudColor> _pickerColors = [];
    private readonly Dictionary<string, string> _pickerIcons = [];
    private readonly Dictionary<string, string?> _pickerCategories = [];
    private readonly Dictionary<string, MudColor> _categoryPickerColors = [];

    private List<string> _categoryNames = [];
    private List<string> _orderedCategoryNames = [];
    private List<string> _orderedTags = [];

    [Inject] private ITagColorService TagColors { get; set; } = null!;
    [Inject] private ITagRepository TagRepository { get; set; } = null!;
    [Inject] private ITagCategoryRepository TagCategoryRepository { get; set; } = null!;
    [Inject] private ISnackbar Snackbar { get; set; } = null!;
    [Inject] private IDialogService DialogService { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        await LoadOrderedTagsAsync();
        await LoadCategoriesAsync();

        foreach (var tagName in _orderedTags)
        {
            var hex = TagColors.GetHexForTag(tagName);
            _pickerColors[tagName] = SafeMudColor(hex);

            var tag = await TagRepository.GetByNameAsync(tagName);
            _pickerIcons[tagName] = tag?.Icon ?? string.Empty;
            _pickerCategories[tagName] = tag?.Category;
        }
    }

    private async Task LoadOrderedTagsAsync()
    {
        _orderedTags = await TagColors.GetOrderedTagsAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        var categories = await TagCategoryRepository.GetAllAsync();
        _categoryNames = categories.Select(c => c.Name).ToList();
        _orderedCategoryNames = [.. _categoryNames];

        _categoryPickerColors.Clear();
        foreach (var category in categories)
            _categoryPickerColors[category.Name] = SafeMudColor(category.Color);
    }

    private static MudColor SafeMudColor(string hex)
    {
        try
        {
            return new MudColor(hex);
        }
        catch
        {
            return new MudColor("#FFB3BA");
        }
    }

    private static string? NormalizeCategory(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return value.Trim();
    }

    private void OnColorChanged(string tagName, MudColor value)
    {
        _pickerColors[tagName] = value;
        StateHasChanged();
    }

    private void OnCategoryColorChanged(string categoryName, MudColor value)
    {
        _categoryPickerColors[categoryName] = value;
        StateHasChanged();
    }

    private string GetPreviewChipStyle(string tagName)
    {
        var bg = _pickerColors[tagName].ToString(MudColorOutputFormats.Hex);
        var fg = TagColorService.ContrastingTextHex(bg);
        return $"background-color:{bg};color:{fg};";
    }

    private string GetCategoryPreviewChipStyle(string categoryName)
    {
        var bg = _categoryPickerColors[categoryName].ToString(MudColorOutputFormats.Hex);
        var fg = TagColorService.ContrastingTextHex(bg);
        return $"background-color:{bg};color:{fg};";
    }

    private Task<IEnumerable<string>> SearchCategories(string value, CancellationToken token)
    {
        if (string.IsNullOrEmpty(value))
            return Task.FromResult(_categoryNames.AsEnumerable());

        return Task.FromResult(_categoryNames
            .Where(x => x.Contains(value, StringComparison.OrdinalIgnoreCase))
            .AsEnumerable());
    }

    private async Task SaveAllChangesAsync()
    {
        foreach (var tagName in _orderedTags)
        {
            var hex = _pickerColors[tagName].ToString(MudColorOutputFormats.Hex);
            TagColors.SetHexForTag(tagName, hex);

            var icon = _pickerIcons[tagName];
            TagColors.SetIconForTag(tagName, icon);

            var category = NormalizeCategory(_pickerCategories.GetValueOrDefault(tagName));
            var tag = await TagRepository.GetByNameAsync(tagName);
            if (tag is null)
                continue;

            tag.Category = category;
            await TagRepository.UpdateAsync(tag);

            if (category is not null)
                await TagCategoryRepository.EnsureExistsAsync(category);
        }

        foreach (var categoryName in _orderedCategoryNames)
        {
            var entity = await TagCategoryRepository.GetByNameAsync(categoryName);
            if (entity is null)
                continue;

            entity.Color = _categoryPickerColors[categoryName].ToString(MudColorOutputFormats.Hex);
            await TagCategoryRepository.UpdateAsync(entity);
        }

        await LoadCategoriesAsync();
        Snackbar.Add(AppLabels.ChangesSaved, Severity.Success, config => { config.VisibleStateDuration = 3000; });
        StateHasChanged();
    }

    private void MoveTagUp(int index)
    {
        if (index <= 0 || index >= _orderedTags.Count) return;

        (_orderedTags[index], _orderedTags[index - 1]) = (_orderedTags[index - 1], _orderedTags[index]);

        SaveTagOrder();
        StateHasChanged();
    }

    private void MoveTagDown(int index)
    {
        if (index < 0 || index >= _orderedTags.Count - 1) return;

        (_orderedTags[index], _orderedTags[index + 1]) = (_orderedTags[index + 1], _orderedTags[index]);

        SaveTagOrder();
        StateHasChanged();
    }

    private void SaveTagOrder()
    {
        TagColors.SetTagOrder([.. _orderedTags]);
    }

    private async Task OpenAddTagDialog()
    {
        var parameters = new DialogParameters
        {
            { nameof(AddTagDialog.UsedCategories), _categoryNames }
        };

        var dialog = await DialogService.ShowAsync<AddTagDialog>(AppLabels.AddNewTag, parameters);
        var result = await dialog.Result;

        if (result == null || result.Canceled)
            return;

        if (result.Data is not AddTagDialogResult dialogResult)
            return;

        var trimmedName = dialogResult.Name.Trim();

        var existingTag = await TagRepository.GetByNameAsync(trimmedName);
        if (existingTag != null)
        {
            Snackbar.Add(AppLabels.TagAlreadyExists, Severity.Warning);
            return;
        }

        var category = NormalizeCategory(dialogResult.Category);
        if (category is not null)
            await TagCategoryRepository.EnsureExistsAsync(category);

        var allTags = await TagRepository.GetAllAsync();
        var maxOrder = allTags.Any() ? allTags.Max(t => t.Order) : -1;

        var newTag = new Tag
        {
            Name = trimmedName,
            Color = "#808080",
            Icon = string.Empty,
            Order = maxOrder + 1,
            Category = category
        };

        await TagRepository.CreateAsync(newTag);

        await TagColors.ReloadFromDatabaseAsync();
        await LoadOrderedTagsAsync();
        await LoadCategoriesAsync();

        _pickerColors[trimmedName] = SafeMudColor(newTag.Color);
        _pickerIcons[trimmedName] = newTag.Icon;
        _pickerCategories[trimmedName] = category;

        Snackbar.Add(AppLabels.TagAddedSuccess, Severity.Success);
        StateHasChanged();
    }

    private async Task OpenAllIconsDialog()
    {
        var options = new DialogOptions { FullScreen = true, CloseButton = true };
        await DialogService.ShowAsync<AllIconsDialog>("Wszystkie ikony", options);
    }

    private async Task OpenIconSelectDialog(string tagName)
    {
        var parameters = new DialogParameters
        {
            { nameof(IconSelectDialog.InitialIcon), _pickerIcons[tagName] }
        };

        var options = new DialogOptions { FullScreen = true, CloseButton = true };
        var dialog = await DialogService.ShowAsync<IconSelectDialog>(AppLabels.ChooseIcon, parameters, options);
        var result = await dialog.Result;

        if (result == null || result.Canceled)
            return;

        if (result.Data is not string selectedIcon)
            return;

        _pickerIcons[tagName] = selectedIcon;
    }
}
