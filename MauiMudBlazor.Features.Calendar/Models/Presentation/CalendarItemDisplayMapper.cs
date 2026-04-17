using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Features.Calendar.Models.Data;
using MauiMudBlazor.Features.Calendar.Services.Implementations;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;
using Color = MudBlazor.Color;

namespace MauiMudBlazor.Features.Calendar.Models.Presentation;

public static class CalendarItemDisplayMapper
{
    public static CalendarItemDisplayModel MapToDisplayModel(
        object item,
        CalendarItemType itemType,
        bool isMonthGridView,
        bool iconOnly,
        ITagColorService tagColors)
    {
        var model = new CalendarItemDisplayModel
        {
            ItemType = itemType,
            IsMonthGridView = isMonthGridView,
            IconOnly = iconOnly
        };

        _ = item switch
        {
            CalendarEvent ev => MapEvent(model, ev, tagColors),
            Note note => MapNote(model, note, tagColors),
            TodoTask td => MapTodo(model, td, isMonthGridView, tagColors),
            _ => model
        };

        if (model.HasTags) model.ChipStyle = tagColors.GetChipStyle(model.Tags[0]);

        return model;
    }

    public static CalendarItemCardPresentation BuildCardPresentation(
        object item,
        CalendarItemType itemType,
        bool isMonthGridView,
        bool iconOnly,
        ITagColorService tagColors)
    {
        var display = MapToDisplayModel(item, itemType, isMonthGridView, iconOnly, tagColors);

        var title = item switch
        {
            Note n => n.Title,
            CalendarEvent e => GetEventTitle(e),
            TodoTask t => t.TaskName,
            _ => ""
        } ?? "";

        var body = item switch
        {
            Note n => n.Body,
            CalendarEvent e => e.Description,
            _ => null
        };

        var hasContent = !string.IsNullOrWhiteSpace(body);
        var showFullBody = !isMonthGridView && !iconOnly && hasContent;

        var showTagsRow = display.HasTags &&
                          (display.IconOnly || !string.IsNullOrEmpty(title) || showFullBody);

        var showContentStack = !showTagsRow || !display.IconOnly;

        return new CalendarItemCardPresentation
        {
            Display = display,
            Title = title,
            Body = body,
            HasContent = hasContent,
            ShowFullBody = showFullBody,
            TitleTypo = isMonthGridView ? Typo.caption : Typo.subtitle2,
            ShowTagsRow = showTagsRow,
            ShowContentStack = showContentStack
        };
    }

    private static CalendarItemDisplayModel MapEvent(CalendarItemDisplayModel m, CalendarEvent ev, ITagColorService tc)
    {
        m.Tags = CalendarFormattingService.OrderedTagLabels(ev, tc);
        m.Title = GetEventTitle(ev);
        m.Tooltip = GetSharedTooltip(m.Title, m.Tags);
        m.ChipColor = m.HasTags ? Color.Default : Color.Primary;
        m.AriaLabel = AppLabels.EventDialogEditTitle;
        return m;
    }

    private static CalendarItemDisplayModel MapNote(CalendarItemDisplayModel m, Note note,
        ITagColorService tc)
    {
        m.Tags = CalendarFormattingService.OrderedTagLabels(note, tc);
        m.Title = GetNotePreview(note);
        m.Tooltip = GetNoteTooltip(note, m.Tags);
        m.BaseIcon = Icons.Material.Outlined.StickyNote2;
        m.ChipVariant = m.HasTags ? Variant.Filled : Variant.Outlined;
        m.ChipColor = m.HasTags ? Color.Default : Color.Secondary;
        m.AriaLabel = AppLabels.AriaEditNote;
        return m;
    }

    private static CalendarItemDisplayModel MapTodo(CalendarItemDisplayModel m, TodoTask td, bool isMonth,
        ITagColorService tc)
    {
        m.Tags = CalendarFormattingService.OrderedTagLabels(td, tc);
        m.Title = TruncateText(td.TaskName, isMonth);
        m.Tooltip = GetTodoTooltip(td, m.Tags);
        m.BaseIcon = Icons.Material.Outlined.ChecklistRtl;
        m.ChipVariant = m.HasTags ? Variant.Filled : Variant.Outlined;
        m.ChipColor = m.HasTags ? Color.Default : CalendarFormattingService.PriorityColor(td.Priority);
        m.AriaLabel = AppLabels.AriaEditTask;
        return m;
    }

    #region Helpers

    public static string GetTagIconStyle(ITagColorService tc, string firstTag, string currentTag)
    {
        var hex = tc.GetHexForTag(currentTag);
        var isSameAsBg = string.Equals(hex, tc.GetHexForTag(firstTag), StringComparison.OrdinalIgnoreCase);
        return $"color:{hex};{(isSameAsBg ? "filter:brightness(0.35);" : "")}";
    }

    private static string GetEventTitle(CalendarEvent ev)
    {
        if (ev.IsAllDay) return ev.Title;

        var startTime = ev.StartsAtUtc.ToLocalTime().ToString("HH:mm");
        if (ev.EndsAtUtc.HasValue)
        {
            var endTime = ev.EndsAtUtc.Value.ToLocalTime().ToString("HH:mm");
            return $"{ev.Title} ({startTime} - {endTime})";
        }

        return $"{ev.Title} ({startTime})";
    }

    private static string GetNotePreview(Note note)
    {
        var content = !string.IsNullOrWhiteSpace(note.Title) ? note.Title : note.Body;
        return string.IsNullOrWhiteSpace(content) ? "" : content.Replace("\r", "").Replace("\n", " ");
    }

    private static string TruncateText(string text, bool shouldTruncate)
    {
        if (!shouldTruncate || text.Length <= 99) return text;
        return text[..99].TrimEnd() + "…";
    }

    private static string GetSharedTooltip(string headline, List<string> tags)
    {
        return tags.Count > 0
            ? $"{headline}\n{string.Format(AppLabels.TooltipTagsPrefix, string.Join(", ", tags))}"
            : headline;
    }

    private static string GetTodoTooltip(TodoTask td, List<string> tags)
    {
        var priority = td.Priority switch
        {
            TodoPriority.High => AppLabels.PriorityHighLower,
            TodoPriority.Medium => AppLabels.PriorityMediumLower,
            TodoPriority.Low => AppLabels.PriorityLowLower,
            _ => ""
        };
        return GetSharedTooltip(string.Format(AppLabels.TooltipTaskPriority, td.TaskName, priority), tags);
    }

    private static string GetNoteTooltip(Note note, List<string> tags)
    {
        var result = GetNotePreview(note);
        if (string.IsNullOrWhiteSpace(note.Title) || string.IsNullOrWhiteSpace(note.Body))
            return GetSharedTooltip(result, tags);
        var body = note.Body.Length > 50 ? note.Body[..50] + "..." : note.Body;
        result += $"\n{body}";

        return GetSharedTooltip(result, tags);
    }

    #endregion
}
