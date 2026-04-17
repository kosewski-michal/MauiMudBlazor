using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations;

/// <inheritdoc />
public partial class AddTagCategoriesAndTagCategoryField : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TagCategories",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Color = table.Column<string>(type: "TEXT", maxLength: 7, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TagCategories", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TagCategories_Name",
            table: "TagCategories",
            column: "Name",
            unique: true);

        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "Tags",
            type: "TEXT",
            maxLength: 200,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "TagCategories");

        migrationBuilder.DropColumn(
            name: "Category",
            table: "Tags");
    }
}
