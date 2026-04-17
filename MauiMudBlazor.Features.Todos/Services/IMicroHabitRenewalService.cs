namespace MauiMudBlazor.Features.Todos.Services;

public interface IMicroHabitRenewalService
{
    Task ApplyRenewalsAsync(CancellationToken cancellationToken = default);
}
