using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace sacracaps.Data.Migrations
{
    /// <inheritdoc />
    public partial class CambioURLIMAGEN : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlImagen",
                table: "Gorras",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlImagen",
                table: "Gorras");
        }
    }
}
