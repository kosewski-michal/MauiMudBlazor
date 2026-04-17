using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MauiMudBlazor.Data.Migrations;

/// <inheritdoc />
public partial class AddMapPlaceTypeTags : Migration
{
    private const string PlaceTypeCategory = "Typ miejsca";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "INSERT OR IGNORE INTO \"Tags\" (\"Id\", \"Name\", \"Color\", \"Icon\", \"Order\", \"Category\") VALUES " +
            $"(21, 'Plaża', '#4A9FD4', 'BeachAccess', 20, '{PlaceTypeCategory}'), " +
            $"(22, 'Natura', '#37A06E', 'Park', 21, '{PlaceTypeCategory}'), " +
            $"(23, 'Miasto', '#C9A227', 'LocationCity', 22, '{PlaceTypeCategory}'), " +
            $"(24, 'Atrakcja', '#B86AD4', 'Attractions', 23, '{PlaceTypeCategory}'), " +
            $"(25, 'Muzeum', '#8B6914', 'Museum', 24, '{PlaceTypeCategory}'), " +
            $"(26, 'Zamek', '#6B5344', 'Castle', 25, '{PlaceTypeCategory}'), " +
            $"(27, 'Hotel (baza)', '#D4583B', 'Hotel', 26, '{PlaceTypeCategory}')");

        migrationBuilder.Sql(
            $"UPDATE \"Tags\" SET \"Category\" = '{PlaceTypeCategory}' WHERE \"Name\" = 'Jedzenie'");

        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Plaża' WHERE lower(\"PlaceType\") = 'plaza'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Natura' WHERE lower(\"PlaceType\") = 'natura'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Miasto' WHERE lower(\"PlaceType\") = 'miasto'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Atrakcja' WHERE lower(\"PlaceType\") = 'atrakcja'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Muzeum' WHERE lower(\"PlaceType\") = 'muzeum'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Zamek' WHERE lower(\"PlaceType\") = 'zamek'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Jedzenie' WHERE lower(\"PlaceType\") = 'jedzenie'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'Hotel (baza)' WHERE lower(\"PlaceType\") = 'hotel'");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'plaza' WHERE \"PlaceType\" = 'Plaża'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'natura' WHERE \"PlaceType\" = 'Natura'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'miasto' WHERE \"PlaceType\" = 'Miasto'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'atrakcja' WHERE \"PlaceType\" = 'Atrakcja'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'muzeum' WHERE \"PlaceType\" = 'Muzeum'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'zamek' WHERE \"PlaceType\" = 'Zamek'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'jedzenie' WHERE \"PlaceType\" = 'Jedzenie'");
        migrationBuilder.Sql("UPDATE \"MapPlaces\" SET \"PlaceType\" = 'hotel' WHERE \"PlaceType\" = 'Hotel (baza)'");

        migrationBuilder.Sql("UPDATE \"Tags\" SET \"Category\" = NULL WHERE \"Name\" = 'Jedzenie'");
        migrationBuilder.Sql(
            "DELETE FROM \"Tags\" WHERE \"Name\" IN ('Plaża', 'Natura', 'Miasto', 'Atrakcja', 'Muzeum', 'Zamek', 'Hotel (baza)')");
    }
}
