using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMicroHabitOrderAndCompletions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "MicroHabits",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE MicroHabits
                SET "Order" = (
                    SELECT COUNT(*)
                    FROM MicroHabits h2
                    WHERE h2.CreatedAtUtc < MicroHabits.CreatedAtUtc
                       OR (h2.CreatedAtUtc = MicroHabits.CreatedAtUtc AND h2.Id < MicroHabits.Id)
                );
                """);

            migrationBuilder.CreateTable(
                name: "MicroHabitCompletions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MicroHabitId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MicroHabitCompletions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MicroHabitCompletions_MicroHabits_MicroHabitId",
                        column: x => x.MicroHabitId,
                        principalTable: "MicroHabits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO MicroHabitCompletions (Id, MicroHabitId, CompletedAtUtc)
                SELECT lower(hex(randomblob(16))), Id, LastCompletedAtUtc
                FROM MicroHabits
                WHERE LastCompletedAtUtc IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabits_Order",
                table: "MicroHabits",
                column: "Order");

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabitCompletions_MicroHabitId_CompletedAtUtc",
                table: "MicroHabitCompletions",
                columns: new[] { "MicroHabitId", "CompletedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MicroHabitCompletions");

            migrationBuilder.DropIndex(
                name: "IX_MicroHabits_Order",
                table: "MicroHabits");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "MicroHabits");
        }
    }
}
