using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FacturacionJR.Migrations
{
    [Migration("20240613000000_UpdateLecturaModel")]
    public partial class UpdateLecturaModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop table if it exists to ensure a clean state
            migrationBuilder.Sql("IF OBJECT_ID('Lectura', 'U') IS NOT NULL DROP TABLE Lectura;");

            migrationBuilder.CreateTable(
                name: "Lectura",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    ClienteNombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Anio = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lectura", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lectura_Cliente_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Cliente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lectura_ClienteId",
                table: "Lectura",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Lectura_ClienteId_Anio_Mes",
                table: "Lectura",
                columns: new[] { "ClienteId", "Anio", "Mes" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Lectura");
        }
    }
}
