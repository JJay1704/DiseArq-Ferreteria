using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ferreteria.Migrations
{
    /// <inheritdoc />
    public partial class ComprasYProveedores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    IdProveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ruc = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    RazonSocial = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Contacto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.IdProveedor);
                });

            migrationBuilder.CreateTable(
                name: "RequerimientoCompra",
                columns: table => new
                {
                    IdRequerimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IdSede = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequerimientoCompra", x => x.IdRequerimiento);
                    table.ForeignKey(
                        name: "FK_RequerimientoCompra_Sede_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Sede",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RequerimientoCompra_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleRequerimiento",
                columns: table => new
                {
                    IdDetalleRequerimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRequerimiento = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleRequerimiento", x => x.IdDetalleRequerimiento);
                    table.ForeignKey(
                        name: "FK_DetalleRequerimiento_Producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetalleRequerimiento_RequerimientoCompra_IdRequerimiento",
                        column: x => x.IdRequerimiento,
                        principalTable: "RequerimientoCompra",
                        principalColumn: "IdRequerimiento",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdenCompra",
                columns: table => new
                {
                    IdOrdenCompra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IdRequerimiento = table.Column<int>(type: "int", nullable: true),
                    IdProveedor = table.Column<int>(type: "int", nullable: false),
                    IdSede = table.Column<int>(type: "int", nullable: false),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdenCompra", x => x.IdOrdenCompra);
                    table.ForeignKey(
                        name: "FK_OrdenCompra_Proveedor_IdProveedor",
                        column: x => x.IdProveedor,
                        principalTable: "Proveedor",
                        principalColumn: "IdProveedor",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenCompra_RequerimientoCompra_IdRequerimiento",
                        column: x => x.IdRequerimiento,
                        principalTable: "RequerimientoCompra",
                        principalColumn: "IdRequerimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenCompra_Sede_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Sede",
                        principalColumn: "IdSede",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrdenCompra_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleOrdenCompra",
                columns: table => new
                {
                    IdDetalleOrden = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrdenCompra = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleOrdenCompra", x => x.IdDetalleOrden);
                    table.ForeignKey(
                        name: "FK_DetalleOrdenCompra_OrdenCompra_IdOrdenCompra",
                        column: x => x.IdOrdenCompra,
                        principalTable: "OrdenCompra",
                        principalColumn: "IdOrdenCompra",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleOrdenCompra_Producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IngresoCompra",
                columns: table => new
                {
                    IdIngresoCompra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOrdenCompra = table.Column<int>(type: "int", nullable: false),
                    IdDetalleOrden = table.Column<int>(type: "int", nullable: false),
                    IdProducto = table.Column<int>(type: "int", nullable: false),
                    CantidadOrdenada = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CantidadRecibida = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CantidadDanada = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CantidadIngresada = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Observacion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngresoCompra", x => x.IdIngresoCompra);
                    table.ForeignKey(
                        name: "FK_IngresoCompra_DetalleOrdenCompra_IdDetalleOrden",
                        column: x => x.IdDetalleOrden,
                        principalTable: "DetalleOrdenCompra",
                        principalColumn: "IdDetalleOrden",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresoCompra_OrdenCompra_IdOrdenCompra",
                        column: x => x.IdOrdenCompra,
                        principalTable: "OrdenCompra",
                        principalColumn: "IdOrdenCompra",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresoCompra_Producto_IdProducto",
                        column: x => x.IdProducto,
                        principalTable: "Producto",
                        principalColumn: "IdProducto",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_IngresoCompra_Usuario_IdUsuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DetalleOrdenCompra_IdOrdenCompra_IdProducto",
                table: "DetalleOrdenCompra",
                columns: new[] { "IdOrdenCompra", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DetalleOrdenCompra_IdProducto",
                table: "DetalleOrdenCompra",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleRequerimiento_IdProducto",
                table: "DetalleRequerimiento",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleRequerimiento_IdRequerimiento_IdProducto",
                table: "DetalleRequerimiento",
                columns: new[] { "IdRequerimiento", "IdProducto" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IngresoCompra_IdDetalleOrden",
                table: "IngresoCompra",
                column: "IdDetalleOrden");

            migrationBuilder.CreateIndex(
                name: "IX_IngresoCompra_IdOrdenCompra",
                table: "IngresoCompra",
                column: "IdOrdenCompra");

            migrationBuilder.CreateIndex(
                name: "IX_IngresoCompra_IdProducto",
                table: "IngresoCompra",
                column: "IdProducto");

            migrationBuilder.CreateIndex(
                name: "IX_IngresoCompra_IdUsuario",
                table: "IngresoCompra",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_Estado",
                table: "OrdenCompra",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_Fecha",
                table: "OrdenCompra",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_IdProveedor",
                table: "OrdenCompra",
                column: "IdProveedor");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_IdRequerimiento",
                table: "OrdenCompra",
                column: "IdRequerimiento");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_IdSede",
                table: "OrdenCompra",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_OrdenCompra_IdUsuario",
                table: "OrdenCompra",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Activo",
                table: "Proveedor",
                column: "Activo");

            migrationBuilder.CreateIndex(
                name: "IX_Proveedor_Ruc",
                table: "Proveedor",
                column: "Ruc",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequerimientoCompra_Estado",
                table: "RequerimientoCompra",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_RequerimientoCompra_Fecha",
                table: "RequerimientoCompra",
                column: "Fecha");

            migrationBuilder.CreateIndex(
                name: "IX_RequerimientoCompra_IdSede",
                table: "RequerimientoCompra",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_RequerimientoCompra_IdUsuario",
                table: "RequerimientoCompra",
                column: "IdUsuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetalleRequerimiento");

            migrationBuilder.DropTable(
                name: "IngresoCompra");

            migrationBuilder.DropTable(
                name: "DetalleOrdenCompra");

            migrationBuilder.DropTable(
                name: "OrdenCompra");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropTable(
                name: "RequerimientoCompra");
        }
    }
}
