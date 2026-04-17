using MauiMudBlazor.Data.Entities;
using MauiMudBlazor.Data.Repositories;
using MauiMudBlazor.Features.Todos.Dialogs;
using MauiMudBlazor.Shared.Services;
using MauiMudBlazor.Shared.Services.Implementations;
using MudBlazor;
using TagListNormalizer = MauiMudBlazor.Data.TagListNormalizer;

namespace MauiMudBlazor.Features.Todos.Services;

public sealed class MicroHabitService(
    IMicroHabitRepository repository,
    ISnackbar snackBar,
    ITagColorService tagColorService)
    : EntitySaveServiceBase<MicroHabit, MicroHabitDialogViewModel, IMicroHabitRepository>(snackBar, tagColorService),
        IMicroHabitService
{
    public Task<bool> SaveAsync(MicroHabitDialogViewModel vm) => SaveEntityAsync(vm);

    protected override bool IsValid(MicroHabitDialogViewModel vm) =>
        !string.IsNullOrWhiteSpace(vm.TaskName) && vm.RenewalIntervalDays >= 1;

    protected override IEnumerable<string> NormalizeTags(MicroHabitDialogViewModel vm) =>
        TagListNormalizer.Normalize(vm.Tags);

    protected override MicroHabit CreateNew(MicroHabitDialogViewModel vm, IEnumerable<string> tags)
    {
        var now = DateTime.UtcNow;
        return new MicroHabit
        {
            TaskName = vm.TaskName.Trim(),
            Priority = vm.Priority,
            IsDone = vm.IsDone,
            RenewalIntervalDays = Math.Max(1, vm.RenewalIntervalDays),
            LastCompletedAtUtc = vm.IsDone ? now : null,
            TimeWindowStart = vm.TimeWindowStart,
            TimeWindowEnd = vm.TimeWindowEnd,
            CreatedAtUtc = now,
            MicroHabitTags = tags.Select(t => new MicroHabitTag { Tag = t }).ToList()
        };
    }

    protected override void ApplyToExisting(MicroHabit entity, MicroHabitDialogViewModel vm, IEnumerable<string> tags)
    {
        entity.TaskName = vm.TaskName.Trim();
        entity.Priority = vm.Priority;
        entity.IsDone = vm.IsDone;
        entity.RenewalIntervalDays = Math.Max(1, vm.RenewalIntervalDays);
        entity.LastCompletedAtUtc = vm.IsDone
            ? entity.LastCompletedAtUtc ?? DateTime.UtcNow
            : null;
        entity.TimeWindowStart = vm.TimeWindowStart;
        entity.TimeWindowEnd = vm.TimeWindowEnd;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.MicroHabitTags = tags.Select(t => new MicroHabitTag { Tag = t }).ToList();
    }

    protected override IMicroHabitRepository GetRepository() => repository;

    protected override Guid? GetEditingId(MicroHabitDialogViewModel vm) => vm.EditingId;

    protected override Task<MicroHabit?> GetByIdAsync(IMicroHabitRepository repo, Guid id) =>
        repo.GetByIdAsync(id);

    protected override Task AddAsync(IMicroHabitRepository repo, MicroHabit entity) =>
        AssignOrderAndAddAsync(repo, entity);

    private static async Task AssignOrderAndAddAsync(IMicroHabitRepository repo, MicroHabit entity)
    {
        entity.Order = await repo.GetNextOrderAsync();
        await repo.AddAsync(entity);
    }

    protected override Task UpdateAsync(IMicroHabitRepository repo, MicroHabit entity) =>
        repo.UpdateAsync(entity);
}
