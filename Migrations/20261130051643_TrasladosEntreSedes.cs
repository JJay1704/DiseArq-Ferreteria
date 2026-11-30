using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ferreteria.Migrations
{
    /// <inheritdoc />
    public partial class TrasladosEntreSedes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Traslado",
                columns: table => new
                {
                    IdTraslado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IdSedeOrigen = table.Column<int>(type: "int", nullable: false),
                    IdSedeDestino = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Traslado", x => x.IdTraslado);
                    table.ForeignKey(
                        name: "FK_Traslado_Sede_IdSedeDestino",
                        column: x => x.IdSedeDestino,
                        principalTable: "Sede",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Traslado_Sede_IdSedeOrigen",
                        column: x => x.IdSedeOrigen,
                        principalTable: "Sede",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Traslado_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleTraslado",
                columns: table => new
                {
                    IdDetalleTraslado = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdTraslado = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleTraslado", x => x.IdDetalleTraslado);
                    table.ForeignKey(
                        name: "FK_DetalleTraslado_Producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleTraslado_Traslado_IdTraslado",
                        column: x => x.IdTraslado,
                        principalTable: "Traslado",
                        principalColumn: "IdTraslado",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleTraslado_IdProducto",
                table: "DetalleTraslado",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleTraslado_IdTraslado_IdProducto",
                table: "DetalleTraslado",
                columns: new[] { "IdTraslado", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_Estado",
                table: "Traslado",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdSedeDestino",
                table: "Traslado",
                column: "IdSedeDestino");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdSedeOrigen",
                table: "Traslado",
                column: "IdSedeOrigen");

            migrationBuilder.CreateIndex(
                name: "IX_Traslado_IdUsuario",
                table: "Traslado",
                column: "IdUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleTraslado");

            migrationBuilder.DropTable(
                name: "Traslado");
        }
    }
}
