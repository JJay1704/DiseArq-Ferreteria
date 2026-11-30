using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ferreteria.Migrations
{
    /// <inheritdoc />
    public partial class VentasYReservas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdSede",
                table: "Venta",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Impuesto",
                table: "Venta",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SubTotal",
                table: "Venta",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "ReservaStock",
                columns: table => new
                {
                    IdReserva = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    IdSede = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    FechaExpiracion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    IdVenta = table.Column<int>(type: "int", nullable: true),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservaStock", x => x.IdReserva);
                    table.ForeignKey(
                        name: "FK_ReservaStock_Producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservaStock_Sede_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Sede",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservaStock_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReservaStock_Venta_IdVenta",
                        column: x => x.IdVenta,
                        principalTable: "Venta",
                        principalColumn: "IdVenta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Venta_IdSede",
                table: "Venta",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_Estado",
                table: "ReservaStock",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_FechaExpiracion",
                table: "ReservaStock",
                column: "FechaExpiracion");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_IdProducto",
                table: "ReservaStock",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_IdSede",
                table: "ReservaStock",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_IdUsuario",
                table: "ReservaStock",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_ReservaStock_IdVenta",
                table: "ReservaStock",
                column: "IdVenta");

            migrationBuilder.AddForeignKey(
                name: "FK_Venta_Sede_IdSede",
                table: "Venta",
                column: "IdSede",
                principalTable: "Sede",
                principalColumn: "IdSede",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Venta_Sede_IdSede",
                table: "Venta");

            migrationBuilder.DropTable(
                name: "ReservaStock");

            migrationBuilder.DropIndex(
                name: "IX_Venta_IdSede",
                table: "Venta");

            migrationBuilder.DropColumn(
                name: "IdSede",
                table: "Venta");

            migrationBuilder.DropColumn(
                name: "Impuesto",
                table: "Venta");

            migrationBuilder.DropColumn(
                name: "SubTotal",
                table: "Venta");
        }
    }
}
