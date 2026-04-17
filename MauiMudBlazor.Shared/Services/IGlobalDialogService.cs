using MauiMudBlazor.Data.Entities;

namespace MauiMudBlazor.Shared.Services;

public interface IGlobalDialogService
{
    /// <summary>
    ///     Opens the Todo editor dialog for the specified Todo ID.
    ///     Returns true if the dialog was saved successfully, false if canceled.
    /// </summary>
    Task<bool> OpenTodoEditorAsync(Guid id);

    /// <summary>
    ///     Opens the Note editor dialog for the specified Note.
    ///     Returns true if the dialog was saved successfully, false if canceled.
    /// </summary>
    Task<bool> OpenNoteEditorAsync(Note note);
}
