using MauiMudBlazor.Data.Repositories;

namespace MauiMudBlazor.Features.Todos.Services;

public sealed class MicroHabitRenewalService(IMicroHabitRepository repository) : IMicroHabitRenewalService
{
    public Task ApplyRenewalsAsync(CancellationToken cancellationToken = default) =>
        repository.ApplyRenewalsAsync(cancellationToken);
}
