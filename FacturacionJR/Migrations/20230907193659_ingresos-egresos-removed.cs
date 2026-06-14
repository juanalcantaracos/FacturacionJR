using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionJR.Migrations
{
    /// <inheritdoc />
    public partial class ingresosegresosremoved : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IngresosEgresos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IngresosEgresos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false),
                    TotalEgresos = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    TotalIngresos = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Utilidad = table.Column<decimal>(type: "decimal(18,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresosEgresos", x => x.Id);
                });
        }
    }
}
