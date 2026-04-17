using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTagsEntityV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create table if not exists
            migrationBuilder.Sql(
                "CREATE TABLE IF NOT EXISTS \"Tags\" (" +
                "\"Id\" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, " +
                "\"Name\" TEXT NOT NULL COLLATE NOCASE, " +
                "\"Color\" TEXT NOT NULL, " +
                "\"Icon\" TEXT NOT NULL, " +
                "\"Order\" INTEGER NOT NULL)");

            // Create indexes if not exists
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX IF NOT EXISTS \"IX_Tags_Name\" ON \"Tags\" (\"Name\")");

            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS \"IX_Tags_Order\" ON \"Tags\" (\"Order\")");

            // Seed default tags only if table is empty
            migrationBuilder.Sql(
                "INSERT OR IGNORE INTO \"Tags\" (\"Id\", \"Name\", \"Color\", \"Icon\", \"Order\") VALUES " +
                "(1, 'Praca', '#1976D2', 'Work', 0), " +
                "(2, 'Dom', '#E64A19', 'Home', 1), " +
                "(3, 'Nauka', '#8E24AA', 'School', 2), " +
                "(4, 'Zakupy', '#FBC02D', 'ShoppingCart', 3), " +
                "(5, 'Wydatki', '#2E7D32', 'AttachMoney', 4), " +
                "(6, 'Czas wolny', '#D81B60', 'FreeBreakfast', 5), " +
                "(7, 'Spotkania', '#5D4037', 'Groups', 6), " +
                "(8, 'Polecajki', '#F57C00', 'ThumbUp', 7), " +
                "(9, 'Pomysły na zajęcia', '#FDD835', 'Lightbulb', 8), " +
                "(10, 'Książki', '#3949AB', 'MenuBook', 9), " +
                "(11, 'Filmy', '#D32F2F', 'Movie', 10), " +
                "(12, 'Zapamiętać', '#0288D1', 'Bookmark', 11), " +
                "(13, 'Słówka', '#1976D2', 'Translate', 12), " +
                "(14, 'Dziennik Wdzięczności', '#AFB42B', 'SentimentSatisfied', 13), " +
                "(15, 'HighFive', '#E64A19', 'WavingHand', 14), " +
                "(16, 'Czas wolny w pracy', '#00796B', 'Coffee', 15), " +
                "(17, 'Sen', '#6A1B9A', 'Bedtime', 16), " +
                "(18, 'Sport', '#388E3C', 'SportsSoccer', 17), " +
                "(19, 'Jedzenie', '#C62828', 'Restaurant', 18), " +
                "(20, 'SelfCare', '#AD1457', 'Spa', 19)");

            // Update existing icons from full paths to just names
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Work' WHERE \"Name\" = 'Praca'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Home' WHERE \"Name\" = 'Dom'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'School' WHERE \"Name\" = 'Nauka'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'ShoppingCart' WHERE \"Name\" = 'Zakupy'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'AttachMoney' WHERE \"Name\" = 'Wydatki'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'FreeBreakfast' WHERE \"Name\" = 'Czas wolny'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Groups' WHERE \"Name\" = 'Spotkania'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'ThumbUp' WHERE \"Name\" = 'Polecajki'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Lightbulb' WHERE \"Name\" = 'Pomysły na zajęcia'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'MenuBook' WHERE \"Name\" = 'Książki'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Movie' WHERE \"Name\" = 'Filmy'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Bookmark' WHERE \"Name\" = 'Zapamiętać'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Translate' WHERE \"Name\" = 'Słówka'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'SentimentSatisfied' WHERE \"Name\" = 'Dziennik Wdzięczności'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'WavingHand' WHERE \"Name\" = 'HighFive'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Coffee' WHERE \"Name\" = 'Czas wolny w pracy'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Bedtime' WHERE \"Name\" = 'Sen'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'SportsSoccer' WHERE \"Name\" = 'Sport'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Restaurant' WHERE \"Name\" = 'Jedzenie'");
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Spa' WHERE \"Name\" = 'SelfCare'");

            // Clean up any remaining SVG paths (starting with "M") - replace with Help icon
            migrationBuilder.Sql(
                "UPDATE \"Tags\" SET \"Icon\" = 'Help' WHERE \"Icon\" LIKE 'M%' AND LENGTH(\"Icon\") > 50");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tags");
        }
    }
}
