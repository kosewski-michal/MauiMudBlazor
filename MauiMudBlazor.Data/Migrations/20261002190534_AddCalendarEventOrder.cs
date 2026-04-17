using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCalendarEventOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "CalendarEvents",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE CalendarEvents
                SET "Order" = (
                    SELECT COUNT(*)
                    FROM CalendarEvents e2
                    WHERE e2.StartsAtUtc < CalendarEvents.StartsAtUtc
                       OR (e2.StartsAtUtc = CalendarEvents.StartsAtUtc AND e2.Id < CalendarEvents.Id)
                );
                """);

            migrationBuilder.CreateIndex(
                name: "IX_CalendarEvents_Order",
                table: "CalendarEvents",
                column: "Order");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CalendarEvents_Order",
                table: "CalendarEvents");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "CalendarEvents");
        }
    }
}
