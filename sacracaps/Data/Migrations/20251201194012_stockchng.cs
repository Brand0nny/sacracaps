using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sacracaps.Data.Migrations
{
    /// <inheritdoc />
    public partial class stockchng : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Stock",
                table: "Gorras",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Stock",
                table: "Gorras");
        }
    }
}
