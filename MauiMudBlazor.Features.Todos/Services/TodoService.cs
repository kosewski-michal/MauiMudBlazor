using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Helpers;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Dialogs;
using MauiMudBlazor.Shared.Services;
using MudBlazor;
using TagListNormalizer = MauiMudBlazor.Data.TagListNormalizer;

namespace MauiMudBlazor.Features.Todos.Services;

public class TodoService(ITodoRepository todoRepository, ISnackbar snackBar, ITagColorService tagColorService)
    : EntitySaveServiceBase<TodoTask, TodoDialogViewModel, ITodoRepository>(
        snackBar, tagColorService),
    ITodoService
{
    public async Task<TodoTask?> GetTodoByIdAsync(Guid id)
    {
        // May be useful later
        return await todoRepository.GetByIdAsync(id);
    }

    public async Task<bool> SaveTodoAsync(TodoDialogViewModel vm)
    {
        return await SaveEntityAsync(vm);
    }

    protected override bool IsValid(TodoDialogViewModel vm)
    {
        return !string.IsNullOrWhiteSpace(vm.TaskName);
    }

    protected override IEnumerable<string> NormalizeTags(TodoDialogViewModel vm)
    {
        return TagListNormalizer.Normalize(vm.Tags);
    }

    protected override TodoTask CreateNew(TodoDialogViewModel vm, IEnumerable<string> tags)
    {
        var deadlineUtc = DateTimeHelper.ToUtc(vm.Deadline);

        return new TodoTask
        {
            TaskName = vm.TaskName.Trim(),
            Priority = vm.Priority,
            IsDone = vm.IsDone,
            CreatedAtUtc = DateTime.UtcNow,
            DeadlineUtc = deadlineUtc,
            TodoTaskTags = tags.Select(t => new TodoTaskTag { Tag = t }).ToList()
        };
    }

    protected override void ApplyToExisting(TodoTask entity, TodoDialogViewModel vm, IEnumerable<string> tags)
    {
        var deadlineUtc = DateTimeHelper.ToUtc(vm.Deadline);

        entity.TaskName = vm.TaskName.Trim();
        entity.Priority = vm.Priority;
        entity.IsDone = vm.IsDone;
        entity.DeadlineUtc = deadlineUtc;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.TodoTaskTags = tags.Select(t => new TodoTaskTag { Tag = t }).ToList();
    }

    protected override ITodoRepository GetRepository()
    {
        return todoRepository;
    }

    protected override Guid? GetEditingId(TodoDialogViewModel vm)
    {
        return vm.EditingTodoId;
    }

    protected override async Task<TodoTask?> GetByIdAsync(ITodoRepository repo, Guid id)
    {
        return await repo.GetByIdAsync(id);
    }

    protected override async Task AddAsync(ITodoRepository repo, TodoTask entity)
    {
        await repo.AddAsync(entity);
    }

    protected override async Task UpdateAsync(ITodoRepository repo, TodoTask entity)
    {
        await repo.UpdateAsync(entity);
    }
}
