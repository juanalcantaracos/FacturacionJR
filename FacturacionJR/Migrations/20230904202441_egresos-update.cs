using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionJR.Migrations
{
    /// <inheritdoc />
    public partial class egresosupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Proveedor",
                table: "Factura",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RFC",
                table: "Factura",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Proveedor",
                table: "Factura");

            migrationBuilder.DropColumn(
                name: "RFC",
                table: "Factura");
        }
    }
}
