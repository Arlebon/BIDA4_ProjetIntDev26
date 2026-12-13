using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PIDJunior.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeorderStateonorderStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OrderState",
                table: "Order",
                newName: "OrderStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OrderStatus",
                table: "Order",
                newName: "OrderState");
        }
    }
}
