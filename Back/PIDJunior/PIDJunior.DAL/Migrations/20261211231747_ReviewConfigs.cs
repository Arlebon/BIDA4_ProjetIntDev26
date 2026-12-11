using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PIDJunior.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ReviewConfigs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "Product");

            migrationBuilder.RenameColumn(
                name: "PickupPoint",
                table: "Address",
                newName: "IsPickupPoint");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReleaseDate",
                table: "Product",
                type: "date",
                nullable: false,
                defaultValueSql: "CURRENT_DATE");

            migrationBuilder.CreateIndex(
                name: "IX_Series_Name",
                table: "Series",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Genre_Name",
                table: "Genre",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Author_Name",
                table: "Author",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Series_Name",
                table: "Series");

            migrationBuilder.DropIndex(
                name: "IX_Genre_Name",
                table: "Genre");

            migrationBuilder.DropIndex(
                name: "IX_Author_Name",
                table: "Author");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "Product");

            migrationBuilder.RenameColumn(
                name: "IsPickupPoint",
                table: "Address",
                newName: "PickupPoint");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "Product",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "CURRENT_TIMESTAMP");
        }
    }
}
