
using Ferreteria.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Data
{
    public class AppData : DbContext
    {
        public AppData(DbContextOptions<AppData> options)
            : base(options) { }

        public DbSet<TipoCliente> TipoClientes { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetVenta> DetallesVenta { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Inventario> Inventarios { get; set; }
        public DbSet<MovimientoStock> MovimientosStock { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<RequerimientoCompra> RequerimientosCompra { get; set; }
        public DbSet<DetalleRequerimiento> DetallesRequerimiento { get; set; }
        public DbSet<OrdenCompra> OrdenesCompra { get; set; }
        public DbSet<DetalleOrdenCompra> DetallesOrdenCompra { get; set; }
        public DbSet<IngresoCompra> IngresosCompra { get; set; }
        public DbSet<ReservaStock> ReservasStock { get; set; }
        public DbSet<Traslado> Traslados { get; set; }
        public DbSet<DetalleTraslado> DetallesTraslado { get; set; }
        public DbSet<ComprobanteElectronico> ComprobantesElectronicos { get; set; }
        public DbSet<DetalleComprobanteElectronico> DetallesComprobantesElectronicos { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Mapeo de Tablas y Llaves Primarias

            modelBuilder.Entity<TipoCliente>().ToTable("TipoCliente").HasKey(tc => tc.IdTpeCliente);
            modelBuilder.Entity<Cliente>().ToTable("Cliente").HasKey(c => c.IdCliente);
            modelBuilder.Entity<Empleado>().ToTable("Empleado").HasKey(e => e.IdEmpleado);
            modelBuilder.Entity<MetodoPago>().ToTable("MetodoPago").HasKey(mp => mp.IdMetPago);
            modelBuilder.Entity<Categoria>().ToTable("Categoria").HasKey(ca => ca.IdCat);
            modelBuilder.Entity<Marca>().ToTable("Marca").HasKey(m => m.IdMarca);
            modelBuilder.Entity<Producto>().ToTable("Producto").HasKey(p => p.IdProducto);
            modelBuilder.Entity<Venta>().ToTable("Venta").HasKey(v => v.IdVenta);
            modelBuilder.Entity<DetVenta>().ToTable("DetVent").HasKey(dv => dv.IdDetVent);
            modelBuilder.Entity<Usuario>().ToTable("Usuario").HasKey(u => u.IdUsuario);
            modelBuilder.Entity<Rol>().ToTable("Rol").HasKey(r => r.IdRol);
            modelBuilder.Entity<Sede>().ToTable("Sede").HasKey(s => s.IdSede);

            #endregion

            #region Relaciones de Cliente y TipoCliente

            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.TipoClienteNavegacion)
                .WithMany(tc => tc.Clientes)
                .HasForeignKey(c => c.TpeCliente)
                .OnDelete(DeleteBehavior.Restrict); // Evita borrado en cascada

            modelBuilder.Entity<Cliente>()
                .Property(c => c.Saldo)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Cliente>()
                .Property(c => c.TotalConsum)
                .HasPrecision(10, 2);

            #endregion

            #region Relaciones de Producto (Categoría y Marca)

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Cat)
                .WithMany(ca => ca.Productos)
                .HasForeignKey(p => p.IdCat)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Marc)
                .WithMany(m => m.Productos)
                .HasForeignKey(p => p.IdMarca)
                .OnDelete(DeleteBehavior.Restrict);

            // Mapeo de precisión decimal para inventarios ferreteros
            modelBuilder.Entity<Producto>().Property(p => p.PrecioCosto).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>().Property(p => p.PrecioVenta).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>().Property(p => p.StockActual).HasPrecision(10, 2);
            modelBuilder.Entity<Producto>().Property(p => p.StockMinimo).HasPrecision(10, 2);

            #endregion

            #region Relaciones de Venta (Cliente, Empleado, Método de Pago)

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Empleado)
                .WithMany(e => e.Ventas)
                .HasForeignKey(v => v.IdEmpleado)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.MetodoPago)
                .WithMany(mp => mp.Ventas)
                .HasForeignKey(v => v.IdMetodoPago)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Sede)
                .WithMany()
                .HasForeignKey(v => v.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .Property(v => v.SubTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Impuesto)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Total)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Venta>()
                .HasIndex(v => v.IdSede);

            #endregion

            #region Relaciones de DetVent (Venta y Producto)

            modelBuilder.Entity<DetVenta>()
                .HasOne(dv => dv.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(dv => dv.IdVenta)
                .OnDelete(DeleteBehavior.Cascade); // Si se elimina una venta de raíz, se eliminan sus renglones de detalle

            modelBuilder.Entity<DetVenta>()
                .HasOne(dv => dv.Producto)
                .WithMany() // No creamos una lista de detalles dentro de Producto para no saturar memoria
                .HasForeignKey(dv => dv.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetVenta>().Property(dv => dv.Cant).HasPrecision(10, 2);
            modelBuilder.Entity<DetVenta>().Property(dv => dv.PrecUnit).HasPrecision(10, 2);
            modelBuilder.Entity<DetVenta>().Property(dv => dv.Descuento).HasPrecision(10, 2);

            #endregion

            #region Relaciones de Usuario (Rol y Empleado)

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Empleado)
                .WithOne()
                .HasForeignKey<Usuario>(u => u.IdEmpleado)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Rol>()
                .HasIndex(r => r.NombreRol)
                .IsUnique();

            #endregion

            #region Configuración de Sede

            modelBuilder.Entity<Sede>()
                .HasIndex(s => s.Nombre)
                .IsUnique();

            #endregion

            #region Configuración de Inventario y Movimientos de Stock

            modelBuilder.Entity<Inventario>()
                .ToTable("Inventario")
                .HasKey(i => i.IdInventario);

            modelBuilder.Entity<Inventario>()
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Inventario>()
                .HasOne(i => i.Sede)
                .WithMany()
                .HasForeignKey(i => i.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Inventario>()
                .HasIndex(i => new { i.IdProducto, i.IdSede })
                .IsUnique();

            modelBuilder.Entity<Inventario>()
                .Property(i => i.StockActual)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Inventario>()
                .Property(i => i.StockReservado)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Inventario>()
                .Property(i => i.FechaActualizacion)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<MovimientoStock>()
                .ToTable("MovimientoStock")
                .HasKey(m => m.IdMovimientoStock);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.Producto)
                .WithMany()
                .HasForeignKey(m => m.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.Sede)
                .WithMany()
                .HasForeignKey(m => m.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(m => m.Usuario)
                .WithMany()
                .HasForeignKey(m => m.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoStock>()
                .Property(m => m.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MovimientoStock>()
                .Property(m => m.StockAnterior)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MovimientoStock>()
                .Property(m => m.StockPosterior)
                .HasPrecision(10, 2);

            modelBuilder.Entity<MovimientoStock>()
                .Property(m => m.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<MovimientoStock>()
                .HasIndex(m => m.Fecha);

            #endregion

            #region Configuración de Compras y Proveedores

            modelBuilder.Entity<Proveedor>()
                .ToTable("Proveedor")
                .HasKey(p => p.IdProveedor);

            modelBuilder.Entity<Proveedor>()
                .HasIndex(p => p.Ruc)
                .IsUnique();

            modelBuilder.Entity<Proveedor>()
                .HasIndex(p => p.Activo);

            modelBuilder.Entity<RequerimientoCompra>()
                .ToTable("RequerimientoCompra")
                .HasKey(r => r.IdRequerimiento);

            modelBuilder.Entity<RequerimientoCompra>()
                .HasOne(r => r.Sede)
                .WithMany()
                .HasForeignKey(r => r.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequerimientoCompra>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RequerimientoCompra>()
                .Property(r => r.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<RequerimientoCompra>()
                .HasIndex(r => r.Estado);

            modelBuilder.Entity<RequerimientoCompra>()
                .HasIndex(r => r.Fecha);

            modelBuilder.Entity<DetalleRequerimiento>()
                .ToTable("DetalleRequerimiento")
                .HasKey(d => d.IdDetalleRequerimiento);

            modelBuilder.Entity<DetalleRequerimiento>()
                .HasOne(d => d.Requerimiento)
                .WithMany(r => r.Detalles)
                .HasForeignKey(d => d.IdRequerimiento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleRequerimiento>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleRequerimiento>()
                .Property(d => d.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleRequerimiento>()
                .HasIndex(d => new { d.IdRequerimiento, d.IdProducto })
                .IsUnique();

            modelBuilder.Entity<OrdenCompra>()
                .ToTable("OrdenCompra")
                .HasKey(o => o.IdOrdenCompra);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.Requerimiento)
                .WithMany()
                .HasForeignKey(o => o.IdRequerimiento)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.Proveedor)
                .WithMany()
                .HasForeignKey(o => o.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.Sede)
                .WithMany()
                .HasForeignKey(o => o.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .HasOne(o => o.Usuario)
                .WithMany()
                .HasForeignKey(o => o.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdenCompra>()
                .Property(o => o.Total)
                .HasPrecision(10, 2);

            modelBuilder.Entity<OrdenCompra>()
                .Property(o => o.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<OrdenCompra>()
                .HasIndex(o => o.Estado);

            modelBuilder.Entity<OrdenCompra>()
                .HasIndex(o => o.Fecha);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .ToTable("DetalleOrdenCompra")
                .HasKey(d => d.IdDetalleOrden);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .HasOne(d => d.Orden)
                .WithMany(o => o.Detalles)
                .HasForeignKey(d => d.IdOrdenCompra)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .Property(d => d.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .Property(d => d.PrecioUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleOrdenCompra>()
                .HasIndex(d => new { d.IdOrdenCompra, d.IdProducto })
                .IsUnique();

            modelBuilder.Entity<IngresoCompra>()
                .ToTable("IngresoCompra")
                .HasKey(i => i.IdIngresoCompra);

            modelBuilder.Entity<IngresoCompra>()
                .HasOne(i => i.Orden)
                .WithMany(o => o.Ingresos)
                .HasForeignKey(i => i.IdOrdenCompra)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoCompra>()
                .HasOne(i => i.Detalle)
                .WithMany()
                .HasForeignKey(i => i.IdDetalleOrden)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoCompra>()
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoCompra>()
                .HasOne(i => i.Usuario)
                .WithMany()
                .HasForeignKey(i => i.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<IngresoCompra>()
                .Property(i => i.CantidadOrdenada)
                .HasPrecision(10, 2);

            modelBuilder.Entity<IngresoCompra>()
                .Property(i => i.CantidadRecibida)
                .HasPrecision(10, 2);

            modelBuilder.Entity<IngresoCompra>()
                .Property(i => i.CantidadDanada)
                .HasPrecision(10, 2);

            modelBuilder.Entity<IngresoCompra>()
                .Property(i => i.CantidadIngresada)
                .HasPrecision(10, 2);

            modelBuilder.Entity<IngresoCompra>()
                .Property(i => i.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<IngresoCompra>()
                .HasIndex(i => i.IdOrdenCompra);

            #endregion

            #region Configuración de Reservas de Stock

            modelBuilder.Entity<ReservaStock>()
                .ToTable("ReservaStock")
                .HasKey(r => r.IdReserva);

            modelBuilder.Entity<ReservaStock>()
                .HasOne(r => r.Producto)
                .WithMany()
                .HasForeignKey(r => r.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReservaStock>()
                .HasOne(r => r.Sede)
                .WithMany()
                .HasForeignKey(r => r.IdSede)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReservaStock>()
                .HasOne(r => r.Venta)
                .WithMany()
                .HasForeignKey(r => r.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReservaStock>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReservaStock>()
                .Property(r => r.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ReservaStock>()
                .Property(r => r.FechaCreacion)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<ReservaStock>()
                .HasIndex(r => r.Estado);

            modelBuilder.Entity<ReservaStock>()
                .HasIndex(r => r.FechaExpiracion);

            modelBuilder.Entity<ReservaStock>()
                .HasIndex(r => r.IdVenta);

            #endregion

            #region Configuración de Traslados entre Sedes

            modelBuilder.Entity<Traslado>()
                .ToTable("Traslado")
                .HasKey(t => t.IdTraslado);

            modelBuilder.Entity<Traslado>()
                .HasOne(t => t.SedeOrigen)
                .WithMany()
                .HasForeignKey(t => t.IdSedeOrigen)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Traslado>()
                .HasOne(t => t.SedeDestino)
                .WithMany()
                .HasForeignKey(t => t.IdSedeDestino)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Traslado>()
                .HasOne(t => t.Usuario)
                .WithMany()
                .HasForeignKey(t => t.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Traslado>()
                .Property(t => t.Fecha)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Traslado>()
                .HasIndex(t => t.Estado);

            modelBuilder.Entity<Traslado>()
                .HasIndex(t => t.IdSedeOrigen);

            modelBuilder.Entity<Traslado>()
                .HasIndex(t => t.IdSedeDestino);

            modelBuilder.Entity<DetalleTraslado>()
                .ToTable("DetalleTraslado")
                .HasKey(d => d.IdDetalleTraslado);

            modelBuilder.Entity<DetalleTraslado>()
                .HasOne(d => d.Traslado)
                .WithMany(t => t.Detalles)
                .HasForeignKey(d => d.IdTraslado)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleTraslado>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleTraslado>()
                .Property(d => d.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleTraslado>()
                .HasIndex(d => new { d.IdTraslado, d.IdProducto })
                .IsUnique();

            #endregion

            #region Configuración de Comprobantes Electrónicos

            modelBuilder.Entity<ComprobanteElectronico>()
                .ToTable("ComprobanteElectronico")
                .HasKey(c => c.IdComprobante);

            modelBuilder.Entity<ComprobanteElectronico>()
                .HasOne(c => c.Venta)
                .WithMany()
                .HasForeignKey(c => c.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ComprobanteElectronico>()
                .HasIndex(c => c.IdVenta)
                .IsUnique();

            modelBuilder.Entity<ComprobanteElectronico>()
                .HasIndex(c => new { c.Tipo, c.Serie, c.Correlativo })
                .IsUnique();

            modelBuilder.Entity<ComprobanteElectronico>()
                .HasIndex(c => c.FechaEmision);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .ToTable("DetalleComprobanteElectronico")
                .HasKey(d => d.IdDetalleComprobante);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .HasOne(d => d.Comprobante)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.IdComprobante)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .Property(d => d.Cantidad)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .Property(d => d.PrecioUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .Property(d => d.Descuento)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .Property(d => d.Importe)
                .HasPrecision(10, 2);

            modelBuilder.Entity<DetalleComprobanteElectronico>()
                .HasIndex(d => d.IdComprobante);

            #endregion

            #region Datos Iniciales de Roles

            modelBuilder.Entity<Rol>().HasData(
                new Rol
                {
                    IdRol = 1,
                    NombreRol = "Administrador",
                    Descripcion = "Administración y gestión del sistema"
                },
                new Rol
                {
                    IdRol = 2,
                    NombreRol = "Responsable de almacén",
                    Descripcion = "Gestión de inventario y almacén"
                },
                new Rol
                {
                    IdRol = 3,
                    NombreRol = "Vendedor",
                    Descripcion = "Gestión de ventas y atención al cliente"
                }
            );

            #endregion
        }
    }
}
