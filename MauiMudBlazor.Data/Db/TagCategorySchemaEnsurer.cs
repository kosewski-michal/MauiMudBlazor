using Microsoft.EntityFrameworkCore;

namespace MauiMudBlazor.Data.Db;

/// <summary>
///     Idempotent SQLite schema patch for TagCategories table and Tags.Category column.
///     Runs after EF migrations so existing databases are repaired when a migration was skipped.
/// </summary>
internal static class TagCategorySchemaEnsurer
{
    public static async Task EnsureAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TABLE IF NOT EXISTS "TagCategories" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                "Name" TEXT NOT NULL COLLATE NOCASE,
                "Color" TEXT NOT NULL
            );
            """, cancellationToken);

        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE UNIQUE INDEX IF NOT EXISTS "IX_TagCategories_Name"
            ON "TagCategories" ("Name");
            """, cancellationToken);

        if (!await TagsCategoryColumnExistsAsync(db, cancellationToken))
        {
            await db.Database.ExecuteSqlRawAsync(
                "ALTER TABLE \"Tags\" ADD COLUMN \"Category\" TEXT NULL",
                cancellationToken);
        }
    }

    private static async Task<bool> TagsCategoryColumnExistsAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var openedHere = connection.State != System.Data.ConnectionState.Open;
        if (openedHere)
            await connection.OpenAsync(cancellationToken);

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Tags') WHERE name = 'Category'";
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt64(result) > 0;
        }
        finally
        {
            if (openedHere)
                await connection.CloseAsync();
        }
    }
}
