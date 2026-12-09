using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace reactnewAPI.Migrations
{
    /// <inheritdoc />
    public partial class r3r32r32dww : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "QuantityResult",
                table: "Project04StockMovement",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuantityResult",
                table: "Project04StockMovement");
        }
    }
}
