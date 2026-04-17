namespace MauiMudBlazor.Shared.Services;

public interface IQuickSearchService
{
    Task<QuickSearchGroups> SearchAsync(string query, CancellationToken cancellationToken = default);
}
