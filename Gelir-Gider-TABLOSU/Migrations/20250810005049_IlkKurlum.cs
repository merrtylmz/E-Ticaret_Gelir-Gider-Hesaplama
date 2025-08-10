using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gelir_Gider_TABLOSU.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurlum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Gelirler");

            migrationBuilder.RenameColumn(
                name: "Tutar",
                table: "Gelirler",
                newName: "UrunSatisFiyati");

            migrationBuilder.RenameColumn(
                name: "Tarih",
                table: "Gelirler",
                newName: "SatisTarihi");

            migrationBuilder.AddColumn<decimal>(
                name: "KargoUcreti",
                table: "Gelirler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "KomisyonOrani",
                table: "Gelirler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "NetKar",
                table: "Gelirler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PaketlemeGideri",
                table: "Gelirler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Platform",
                table: "Gelirler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StopajOrani",
                table: "Gelirler",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "ToplamGider",
                table: "Gelirler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KargoUcreti",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "KomisyonOrani",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "NetKar",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "PaketlemeGideri",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "Platform",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "StopajOrani",
                table: "Gelirler");

            migrationBuilder.DropColumn(
                name: "ToplamGider",
                table: "Gelirler");

            migrationBuilder.RenameColumn(
                name: "UrunSatisFiyati",
                table: "Gelirler",
                newName: "Tutar");

            migrationBuilder.RenameColumn(
                name: "SatisTarihi",
                table: "Gelirler",
                newName: "Tarih");

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Gelirler",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
