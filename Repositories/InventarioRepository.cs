using Ferreteria.Data;
using Ferreteria.Models;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Repositories
{
    public class InventarioRepository : IInventarioRepository
    {
        private readonly AppData _appData;

        public InventarioRepository(AppData appData)
        {
            _appData = appData;
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            return await _appData.Productos
                .AsNoTracking()
                .Where(p => p.Estado == 1)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> GetProductoAsync(int idProducto)
        {
            return await _appData.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == idProducto);
        }

        public async Task<List<Sede>> GetSedesAsync()
        {
            return await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<Sede?> GetSedeAsync(int idSede)
        {
            return await _appData.Sedes
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdSede == idSede);
        }

        public async Task<List<Inventario>> GetInventarioAsync()
        {
            return await _appData.Inventarios
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Inventario?> GetInventarioPorProductoSedeAsync(
            int idProducto, int idSede)
        {
            return await _appData.Inventarios
                .AsNoTracking()
                .FirstOrDefaultAsync(i =>
                    i.IdProducto == idProducto &&
                    i.IdSede == idSede);
        }

        public async Task<List<MovimientoStock>> GetMovimientosAsync(
            int? idProducto = null,
            int? idSede = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var consulta = _appData.MovimientosStock
                .AsNoTracking()
                .Include(m => m.Producto)
                .Include(m => m.Sede)
                .Include(m => m.Usuario)
                    .ThenInclude(u => u!.Empleado)
                .AsQueryable();

            if (idProducto.HasValue)
            {
                consulta = consulta.Where(m => m.IdProducto == idProducto.Value);
            }

            if (idSede.HasValue)
            {
                consulta = consulta.Where(m => m.IdSede == idSede.Value);
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(m => m.Fecha >= desde.Value);
            }

            if (hastaExclusivo.HasValue)
            {
                consulta = consulta.Where(m => m.Fecha < hastaExclusivo.Value);
            }

            return await consulta
                .OrderByDescending(m => m.Fecha)
                .ThenByDescending(m => m.IdMovimientoStock)
                .ToListAsync();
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

        public async Task RegistrarMovimientoAsync(
            Inventario inventario,
            MovimientoStock movimiento,
            decimal variacionStockProducto)
        {
            await RegistrarMovimientosAsync(new[]
            {
                (inventario, movimiento, variacionStockProducto)
            });
        }

        public async Task RegistrarMovimientosAsync(
            IReadOnlyList<(
                Inventario Inventario,
                MovimientoStock Movimiento,
                decimal VariacionStockProducto)> movimientos)
        {
            var inventariosProcesados = new HashSet<Inventario>();

            foreach (var item in movimientos)
            {
                if (inventariosProcesados.Add(item.Inventario))
                {
                    if (item.Inventario.IdInventario == 0)
                    {
                        _appData.Inventarios.Add(item.Inventario);
                    }
                    else
                    {
                        _appData.Inventarios.Attach(item.Inventario);
                        _appData.Entry(item.Inventario).State =
                            EntityState.Modified;
                    }
                }

                _appData.MovimientosStock.Add(item.Movimiento);

                var producto = await _appData.Productos
                    .FindAsync(item.Inventario.IdProducto);

                if (producto == null)
                {
                    throw new DbUpdateConcurrencyException(
                        "El producto ya no existe.");
                }

                producto.StockActual += item.VariacionStockProducto;
            }

            await _appData.SaveChangesAsync();
        }
    }
}
