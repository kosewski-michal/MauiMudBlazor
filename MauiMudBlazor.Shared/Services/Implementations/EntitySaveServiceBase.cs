using MauiMudBlazor.Shared.Common;
using MudBlazor;

namespace MauiMudBlazor.Shared.Services;

/// <summary>
/// Generic base service for entity save operations with common validation, normalization, and error handling.
/// </summary>
public abstract class EntitySaveServiceBase<TEntity, TViewModel, TRepository>(
    ISnackbar snackBar,
    ITagColorService tagColorService)
    where TEntity : class
    where TRepository : class
{
    protected readonly ISnackbar _snackBar = snackBar;
    protected readonly ITagColorService _tagColorService = tagColorService;

    /// <summary>
    /// Validates the view model before saving.
    /// </summary>
    protected abstract bool IsValid(TViewModel vm);

    /// <summary>
    /// Normalizes and validates tags from the view model.
    /// </summary>
    protected abstract IEnumerable<string> NormalizeTags(TViewModel vm);

    /// <summary>
    /// Creates a new entity from the view model.
    /// </summary>
    protected abstract TEntity CreateNew(TViewModel vm, IEnumerable<string> tags);

    /// <summary>
    /// Applies changes from view model to existing entity.
    /// </summary>
    protected abstract void ApplyToExisting(TEntity entity, TViewModel vm, IEnumerable<string> tags);

    /// <summary>
    /// Gets the repository instance.
    /// </summary>
    protected abstract TRepository GetRepository();

    /// <summary>
    /// Gets the ID of the editing entity, or null if creating new.
    /// </summary>
    protected abstract Guid? GetEditingId(TViewModel vm);

    /// <summary>
    /// Gets an entity by ID from the repository.
    /// </summary>
    protected abstract Task<TEntity?> GetByIdAsync(TRepository repo, Guid id);

    /// <summary>
    /// Adds a new entity to the repository.
    /// </summary>
    protected abstract Task AddAsync(TRepository repo, TEntity entity);

    /// <summary>
    /// Updates an existing entity in the repository.
    /// </summary>
    protected abstract Task UpdateAsync(TRepository repo, TEntity entity);

    /// <summary>
    /// Generic save method that handles the common save/create/update pattern.
    /// </summary>
    public async Task<bool> SaveEntityAsync(TViewModel vm)
    {
        if (!IsValid(vm))
            return false;

        try
        {
            var tags = NormalizeTags(vm);
            var repository = GetRepository();

            if (GetEditingId(vm) is { } id)
            {
                var entity = await GetByIdAsync(repository, id);
                if (entity is null)
                    return false;

                ApplyToExisting(entity, vm, tags);
                await UpdateAsync(repository, entity);
            }
            else
            {
                var entity = CreateNew(vm, tags);
                await AddAsync(repository, entity);
            }

            // Ensure custom tags exist in database after entity is saved
            await _tagColorService.EnsureCustomTagsExistAsync(tags);

            return true;
        }
        catch (Exception ex)
        {
            _snackBar.Add(string.Format(AppLabels.EntitySaveFailed, ex.Message), Severity.Error);
            return false;
        }
    }
}
