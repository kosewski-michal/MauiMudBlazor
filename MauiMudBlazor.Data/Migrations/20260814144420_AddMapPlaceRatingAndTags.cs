using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMapPlaceRatingAndTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Rating",
                table: "MapPlaces",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TagsJson",
                table: "MapPlaces",
                type: "TEXT",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.Sql("""
                UPDATE "MapPlaces"
                SET "Rating" = json_extract("DetailsJson", '$.Rating')
                WHERE json_extract("DetailsJson", '$.Rating') IS NOT NULL;
                """);

            migrationBuilder.Sql("""
                UPDATE "MapPlaces"
                SET "DetailsJson" = json_remove("DetailsJson", '$.Rating', '$.Priority', '$.Crowding', '$.Parking')
                WHERE "DetailsJson" IS NOT NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rating",
                table: "MapPlaces");

            migrationBuilder.DropColumn(
                name: "TagsJson",
                table: "MapPlaces");
        }
    }
}
