using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMicroHabits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MicroHabits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TaskName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    IsDone = table.Column<bool>(type: "INTEGER", nullable: false),
                    RenewalIntervalDays = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 1),
                    LastCompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    TimeWindowStart = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                    TimeWindowEnd = table.Column<TimeSpan>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MicroHabits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MicroHabitTags",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    MicroHabitId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Tag = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MicroHabitTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MicroHabitTags_MicroHabits_MicroHabitId",
                        column: x => x.MicroHabitId,
                        principalTable: "MicroHabits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabits_CreatedAtUtc",
                table: "MicroHabits",
                column: "CreatedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabits_IsDone",
                table: "MicroHabits",
                column: "IsDone");

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabits_LastCompletedAtUtc",
                table: "MicroHabits",
                column: "LastCompletedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabitTags_MicroHabitId",
                table: "MicroHabitTags",
                column: "MicroHabitId");

            migrationBuilder.CreateIndex(
                name: "IX_MicroHabitTags_MicroHabitId_Tag",
                table: "MicroHabitTags",
                columns: new[] { "MicroHabitId", "Tag" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MicroHabitTags");

            migrationBuilder.DropTable(
                name: "MicroHabits");
        }
    }
}
