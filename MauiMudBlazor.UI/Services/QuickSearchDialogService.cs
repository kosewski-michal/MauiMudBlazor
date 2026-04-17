using MauiMudBlazor.Dialogs;
using MauiMudBlazor.Features.Calendar.Services.Interfaces;
using MauiMudBlazor.Features.Notes.Models;
using MauiMudBlazor.Features.Notes.Services;
using MauiMudBlazor.Features.Todos.Services;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;

namespace MauiMudBlazor.Services;

public sealed class QuickSearchDialogService(
    IDialogService dialogService,
    ICalendarDialogService calendarDialogService,
    INoteDialogService noteDialogService,
    ITodoDialogService todoDialogService) : IQuickSearchDialogService
{
    private static readonly DialogOptions DialogOptions = new()
    {
        CloseOnEscapeKey = true,
        CloseButton = false,
        MaxWidth = MaxWidth.Medium,
        FullWidth = true
    };

    public async Task OpenAsync()
    {
        var reference = await dialogService.ShowAsync<QuickSearchDialog>(AppLabels.QuickSearchTitle, DialogOptions);
        var result = await reference.Result;
        if (result is null or { Canceled: true } || result.Data is not QuickSearchHit hit)
            return;

        switch (hit.Kind)
        {
            case QuickSearchKind.Event when hit.Event is not null:
                await calendarDialogService.OpenEventEditorAsync(hit.Event);
                break;
            case QuickSearchKind.Note when hit.Note is not null:
                await noteDialogService.OpenNoteEditorAsync(new NoteItem { Id = hit.Note.Id });
                break;
            case QuickSearchKind.Todo when hit.Todo is not null:
                await todoDialogService.OpenTodoEditorAsync(hit.Todo.Id);
                break;
        }
    }
}
