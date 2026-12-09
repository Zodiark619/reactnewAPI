using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace reactnewAPI.Migrations
{
    /// <inheritdoc />
    public partial class r3r32r32 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "Project04Order");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "Project04Order",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
