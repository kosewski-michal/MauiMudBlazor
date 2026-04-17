using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMapPlacesAndTrips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MapPlaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PlaceType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DetailsJson = table.Column<string>(type: "TEXT", nullable: false),
                    ExternalSlug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    IsBase = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    IsRemoved = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapPlaces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MapTrips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Country = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IsCustom = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DetailsJson = table.Column<string>(type: "TEXT", nullable: false),
                    ExternalSlug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    IsRemoved = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifiedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapTrips", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_Country",
                table: "MapPlaces",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_ExternalSlug",
                table: "MapPlaces",
                column: "ExternalSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_IsRemoved",
                table: "MapPlaces",
                column: "IsRemoved");

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_Name",
                table: "MapPlaces",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_PlaceType",
                table: "MapPlaces",
                column: "PlaceType");

            migrationBuilder.CreateIndex(
                name: "IX_MapPlaces_Region",
                table: "MapPlaces",
                column: "Region");

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_Country",
                table: "MapTrips",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_ExternalSlug",
                table: "MapTrips",
                column: "ExternalSlug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_IsCustom",
                table: "MapTrips",
                column: "IsCustom");

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_IsRemoved",
                table: "MapTrips",
                column: "IsRemoved");

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_Name",
                table: "MapTrips",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_MapTrips_Region",
                table: "MapTrips",
                column: "Region");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MapPlaces");

            migrationBuilder.DropTable(
                name: "MapTrips");
        }
    }
}
