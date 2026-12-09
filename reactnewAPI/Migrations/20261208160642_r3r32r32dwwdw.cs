using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace reactnewAPI.Migrations
{
    /// <inheritdoc />
    public partial class r3r32r32dwwdw : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "QuantityResult",
                table: "Project04StockMovement",
                newName: "QuantityBefore");

            migrationBuilder.AddColumn<int>(
                name: "QuantityAfter",
                table: "Project04StockMovement",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityAfter",
                table: "Project04Order",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityBefore",
                table: "Project04Order",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantityAfter",
                table: "Project04StockMovement");

            migrationBuilder.DropColumn(
                name: "QuantityAfter",
                table: "Project04Order");

            migrationBuilder.DropColumn(
                name: "QuantityBefore",
                table: "Project04Order");

            migrationBuilder.RenameColumn(
                name: "QuantityBefore",
                table: "Project04StockMovement",
                newName: "QuantityResult");
        }
    }
}
