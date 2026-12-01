using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly AppData _appData;

        public CompraRepository(AppData appData)
        {
            _appData = appData;
        }

        public async Task<List<Proveedor>> GetProveedoresAsync(
            string? buscar = null, bool soloActivos = false)
        {
            var consulta = _appData.Proveedores.AsNoTracking();

            if (soloActivos)
            {
                consulta = consulta.Where(p => p.Activo);
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                consulta = consulta.Where(p =>
                    p.Ruc.Contains(buscar) ||
                    p.RazonSocial.Contains(buscar) ||
                    (p.Contacto != null && p.Contacto.Contains(buscar)));
            }

            return await consulta
                .OrderBy(p => p.RazonSocial)
                .ToListAsync();
        }

        public async Task<Proveedor?> GetProveedorAsync(int idProveedor)
        {
            return await _appData.Proveedores
                .FirstOrDefaultAsync(p => p.IdProveedor == idProveedor);
        }

        public async Task<bool> RucExisteAsync(
            string ruc, int? idExcluido = null)
        {
            return await _appData.Proveedores.AnyAsync(p =>
                p.Ruc == ruc &&
                (!idExcluido.HasValue || p.IdProveedor != idExcluido.Value));
        }

        public async Task<bool> ProveedorTieneOrdenesAsync(int idProveedor)
        {
            return await _appData.OrdenesCompra
                .AnyAsync(o => o.IdProveedor == idProveedor);
        }

        public void AddProveedor(Proveedor proveedor)
        {
            _appData.Proveedores.Add(proveedor);
        }

        public void UpdateProveedor(Proveedor proveedor)
        {
            _appData.Proveedores.Update(proveedor);
        }

        public async Task<List<RequerimientoCompra>> GetRequerimientosAsync(
            int? idSede = null,
            EstadoRequerimiento? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var consulta = _appData.RequerimientosCompra
                .AsNoTracking()
                .Include(r => r.Sede)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.Producto)
                .AsQueryable();

            if (idSede.HasValue)
            {
                consulta = consulta.Where(r => r.IdSede == idSede.Value);
            }

            if (estado.HasValue)
            {
                consulta = consulta.Where(r => r.Estado == (int)estado.Value);
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(r => r.Fecha >= desde.Value);
            }

            if (hastaExclusivo.HasValue)
            {
                consulta = consulta.Where(r => r.Fecha < hastaExclusivo.Value);
            }

            return await consulta
                .OrderByDescending(r => r.Fecha)
                .ThenByDescending(r => r.IdRequerimiento)
                .ToListAsync();
        }

        public async Task<RequerimientoCompra?> GetRequerimientoAsync(
            int idRequerimiento)
        {
            return await _appData.RequerimientosCompra
                .Include(r => r.Sede)
                .Include(r => r.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(r =>
                    r.IdRequerimiento == idRequerimiento);
        }

        public async Task<List<RequerimientoCompra>>
            GetRequerimientosPendientesAsync()
        {
            return await _appData.RequerimientosCompra
                .AsNoTracking()
                .Include(r => r.Sede)
                .Where(r => r.Estado == (int)EstadoRequerimiento.Pendiente)
                .OrderByDescending(r => r.Fecha)
                .ToListAsync();
        }

        public void AddRequerimiento(RequerimientoCompra requerimiento)
        {
            _appData.RequerimientosCompra.Add(requerimiento);
        }

        public void UpdateRequerimiento(RequerimientoCompra requerimiento)
        {
            _appData.RequerimientosCompra.Update(requerimiento);
        }

        public async Task<List<OrdenCompra>> GetOrdenesAsync(
            int? idProveedor = null,
            int? idSede = null,
            EstadoOrdenCompra? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var consulta = _appData.OrdenesCompra
                .AsNoTracking()
                .Include(o => o.Proveedor)
                .Include(o => o.Sede)
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Producto)
                .AsQueryable();

            if (idProveedor.HasValue)
            {
                consulta = consulta.Where(o =>
                    o.IdProveedor == idProveedor.Value);
            }

            if (idSede.HasValue)
            {
                consulta = consulta.Where(o => o.IdSede == idSede.Value);
            }

            if (estado.HasValue)
            {
                consulta = consulta.Where(o => o.Estado == (int)estado.Value);
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(o => o.Fecha >= desde.Value);
            }

            if (hastaExclusivo.HasValue)
            {
                consulta = consulta.Where(o => o.Fecha < hastaExclusivo.Value);
            }

            return await consulta
                .OrderByDescending(o => o.Fecha)
                .ThenByDescending(o => o.IdOrdenCompra)
                .ToListAsync();
        }

        public async Task<OrdenCompra?> GetOrdenAsync(int idOrdenCompra)
        {
            return await _appData.OrdenesCompra
                .Include(o => o.Proveedor)
                .Include(o => o.Sede)
                .Include(o => o.Requerimiento)
                .Include(o => o.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(o => o.Ingresos)
                .FirstOrDefaultAsync(o =>
                    o.IdOrdenCompra == idOrdenCompra);
        }

        public void AddOrden(OrdenCompra orden)
        {
            _appData.OrdenesCompra.Add(orden);
        }

        public void UpdateOrden(OrdenCompra orden)
        {
            _appData.OrdenesCompra.Update(orden);
        }

        public void AddIngreso(IngresoCompra ingreso)
        {
            _appData.IngresosCompra.Add(ingreso);
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            return await _appData.Productos
                .AsNoTracking()
                .Where(p => p.Estado == 1)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<List<Sede>> GetSedesAsync()
        {
            return await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> GetProductoAsync(int idProducto)
        {
            return await _appData.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == idProducto);
        }

        public async Task<bool> ProductoExisteAsync(int idProducto)
        {
            return await _appData.Productos
                .AnyAsync(p => p.IdProducto == idProducto);
        }

        public async Task<bool> SedeExisteAsync(int idSede)
        {
            return await _appData.Sedes
                .AnyAsync(s => s.IdSede == idSede);
        }

        public async Task<bool> UsuarioExisteAsync(int idUsuario)
        {
            return await _appData.Usuarios
                .AnyAsync(u => u.IdUsuario == idUsuario);
        }

        public async Task<bool> RequerimientoExisteAsync(int idRequerimiento)
        {
            return await _appData.RequerimientosCompra
                .AnyAsync(r => r.IdRequerimiento == idRequerimiento);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _appData.Database.BeginTransactionAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _appData.SaveChangesAsync();
        }
    }
}
