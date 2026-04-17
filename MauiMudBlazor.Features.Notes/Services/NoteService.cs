using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Notes.Dialogs;
using MauiMudBlazor.Shared.Common;
using MauiMudBlazor.Shared.Services;
using MudBlazor;
using TagListNormalizer = MauiMudBlazor.Data.TagListNormalizer;

namespace MauiMudBlazor.Features.Notes.Services;

public class NoteService(INoteRepository noteRepository, ISnackbar snackBar, ITagColorService tagColorService)
    : EntitySaveServiceBase<Note, NoteDialogViewModel, INoteRepository>(
        snackBar, tagColorService),
    INoteService
{
    private readonly INoteRepository _noteRepository = noteRepository;

    public async Task<Note?> GetNoteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _noteRepository.GetByIdAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _snackBar.Add(string.Format(AppLabels.NoteLoadFailed, ex.Message), Severity.Error);
            return null;
        }
    }

    public async Task<bool> SaveNoteAsync(NoteDialogViewModel vm)
    {
        return await SaveEntityAsync(vm);
    }

    protected override bool IsValid(NoteDialogViewModel vm)
    {
        return !string.IsNullOrWhiteSpace(vm.Body);
    }

    protected override IEnumerable<string> NormalizeTags(NoteDialogViewModel vm)
    {
        return TagListNormalizer.Normalize(vm.Tags);
    }

    protected override Note CreateNew(NoteDialogViewModel vm, IEnumerable<string> tags)
    {
        var body = ValidationHelper.ValidateAndTrim(vm.Body, nameof(vm.Body));
        var title = ValidationHelper.ValidateAndTrimNullable(vm.Title, nameof(vm.Title));
        var now = DateTime.UtcNow;

        return new Note
        {
            Title = title,
            Body = body,
            CreatedAtUtc = now,
            ModifiedAtUtc = now,
            NoteTags = tags.Select(t => new NoteTag { Tag = t }).ToList()
        };
    }

    protected override void ApplyToExisting(Note entity, NoteDialogViewModel vm, IEnumerable<string> tags)
    {
        var body = ValidationHelper.ValidateAndTrim(vm.Body, nameof(vm.Body));
        var title = ValidationHelper.ValidateAndTrimNullable(vm.Title, nameof(vm.Title));

        entity.Title = title;
        entity.Body = body;
        entity.ModifiedAtUtc = DateTime.UtcNow;
        entity.NoteTags = tags.Select(t => new NoteTag { Tag = t }).ToList();
    }

    protected override INoteRepository GetRepository()
    {
        return _noteRepository;
    }

    protected override Guid? GetEditingId(NoteDialogViewModel vm)
    {
        return vm.EditingNoteId;
    }

    protected override async Task<Note?> GetByIdAsync(INoteRepository repo, Guid id)
    {
        return await repo.GetByIdAsync(id);
    }

    protected override async Task AddAsync(INoteRepository repo, Note entity)
    {
        await repo.AddAsync(entity);
    }

    protected override async Task UpdateAsync(INoteRepository repo, Note entity)
    {
        await repo.UpdateAsync(entity);
    }
}
