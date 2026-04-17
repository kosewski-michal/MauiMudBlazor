using MauiMudBlazor.Data.Db;
using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Features.Summary.Services;

public sealed class PriorityDistributionCalculator(IDbContextFactory<AppDbContext> dbContextFactory)
{
    public async Task<Dictionary<string, int>> CalculateAsync(DateTime fromUtc, DateTime toUtc, CancellationToken cancellationToken = default)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync(cancellationToken);
        var todos = await db.TodoTasks
            .Where(t => t.CreatedAtUtc >= fromUtc && t.CreatedAtUtc < toUtc)
            .ToListAsync(cancellationToken);

        var distribution = new Dictionary<string, int>();
        foreach (var todo in todos)
        {
            var priority = todo.Priority.ToString();
            distribution[priority] = distribution.GetValueOrDefault(priority) + 1;
        }
        return distribution;
    }
}
