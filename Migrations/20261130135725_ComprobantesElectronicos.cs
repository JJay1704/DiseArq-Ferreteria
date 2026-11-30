using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ferreteria.Migrations
{
    /// <inheritdoc />
    public partial class ComprobantesElectronicos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ComprobanteElectronico",
                columns: table => new
                {
                    IdComprobante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdVenta = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Serie = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Correlativo = table.Column<int>(type: "int", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    ClienteNombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TipoDocumentoCliente = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    NumeroDocumentoCliente = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Impuesto = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Respuesta = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComprobanteElectronico", x => x.IdComprobante);
                    table.ForeignKey(
                        name: "FK_ComprobanteElectronico_Venta_IdVenta",
                        column: x => x.IdVenta,
                        principalTable: "Venta",
                        principalColumn: "IdVenta",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleComprobanteElectronico",
                columns: table => new
                {
                    IdDetalleComprobante = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdComprobante = table.Column<int>(type: "int", nullable: false),
                    CodigoProducto = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Descuento = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleComprobanteElectronico", x => x.IdDetalleComprobante);
                    table.ForeignKey(
                        name: "FK_DetalleComprobanteElectronico_ComprobanteElectronico_IdComprobante",
                        column: x => x.IdComprobante,
                        principalTable: "ComprobanteElectronico",
                        principalColumn: "IdComprobante",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComprobanteElectronico_FechaEmision",
                table: "ComprobanteElectronico",
                column: "FechaEmision");

            migrationBuilder.CreateIndex(
                name: "IX_ComprobanteElectronico_IdVenta",
                table: "ComprobanteElectronico",
                column: "IdVenta",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ComprobanteElectronico_Tipo_Serie_Correlativo",
                table: "ComprobanteElectronico",
                columns: new[] { "Tipo", "Serie", "Correlativo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetalleComprobanteElectronico_IdComprobante",
                table: "DetalleComprobanteElectronico",
                column: "IdComprobante");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleComprobanteElectronico");

            migrationBuilder.DropTable(
                name: "ComprobanteElectronico");
        }
    }
}
