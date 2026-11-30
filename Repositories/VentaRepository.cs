using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly AppData _appData;

        public VentaRepository(AppData appData)
        {
            _appData = appData;
        }

        public async Task<List<Venta>> GetVentasAsync(
            int? idSede = null,
            EstadoVenta? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var consulta = _appData.Ventas
                .AsNoTracking()
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .Include(v => v.MetodoPago)
                .Include(v => v.Sede)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .AsQueryable();

            if (idSede.HasValue)
            {
                consulta = consulta.Where(v => v.IdSede == idSede.Value);
            }

            if (estado.HasValue)
            {
                consulta = consulta.Where(v => v.Estado == (int)estado.Value);
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(v => v.Fecha >= desde.Value);
            }

            if (hastaExclusivo.HasValue)
            {
                consulta = consulta.Where(v => v.Fecha < hastaExclusivo.Value);
            }

            return await consulta
                .OrderByDescending(v => v.Fecha)
                .ThenByDescending(v => v.IdVenta)
                .ToListAsync();
        }

        public async Task<Venta?> GetVentaAsync(int idVenta)
        {
            return await _appData.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .Include(v => v.MetodoPago)
                .Include(v => v.Sede)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.IdVenta == idVenta);
        }

        public async Task<List<ReservaStock>> GetReservasAsync(
            bool soloActivas = false, bool soloVencidas = false)
        {
            var consulta = _appData.ReservasStock
                .AsNoTracking()
                .Include(r => r.Producto)
                .Include(r => r.Sede)
                .AsQueryable();

            if (soloActivas)
            {
                consulta = consulta.Where(r =>
                    r.Estado == (int)EstadoReservaStock.Activa);
            }

            if (soloVencidas)
            {
                consulta = consulta.Where(r =>
                    r.Estado == (int)EstadoReservaStock.Activa &&
                    r.FechaExpiracion < DateTime.Now);
            }

            return await consulta
                .OrderBy(r => r.FechaExpiracion)
                .ToListAsync();
        }

        public async Task<List<ReservaStock>>
            GetReservasActivasPorVentaAsync(int idVenta)
        {
            return await _appData.ReservasStock
                .Include(r => r.Producto)
                .Include(r => r.Sede)
                .Where(r =>
                    r.IdVenta == idVenta &&
                    r.Estado == (int)EstadoReservaStock.Activa)
                .ToListAsync();
        }

        public async Task<List<ReservaStock>>
            GetReservasVencidasParaLiberarAsync()
        {
            return await _appData.ReservasStock
                .Include(r => r.Producto)
                .Where(r =>
                    r.Estado == (int)EstadoReservaStock.Activa &&
                    r.FechaExpiracion < DateTime.Now)
                .ToListAsync();
        }

        public async Task<ReservaStock?> GetReservaAsync(int idReserva)
        {
            return await _appData.ReservasStock
                .FirstOrDefaultAsync(r => r.IdReserva == idReserva);
        }

        public async Task<List<Cliente>> GetClientesAsync()
        {
            return await _appData.Clientes
                .AsNoTracking()
                .Where(c => c.Nombres.Trim() != string.Empty &&
                            c.TipoDoc.Trim() != string.Empty &&
                            c.NumDoc.Trim() != string.Empty)
                .OrderBy(c => c.Nombres)
                .ToListAsync();
        }

        public async Task<Cliente?> GetClienteAsync(int idCliente)
        {
            return await _appData.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);
        }

        public async Task<List<Empleado>> GetEmpleadosAsync()
        {
            return await _appData.Empleados
                .AsNoTracking()
                .Where(e => e.Nombres.Trim() != string.Empty)
                .OrderBy(e => e.Nombres)
                .ToListAsync();
        }

        public async Task<List<MetodoPago>> GetMetodosPagoAsync()
        {
            return await _appData.MetodosPago
                .AsNoTracking()
                .Where(mp => mp.Nombre.Trim() != string.Empty)
                .OrderBy(mp => mp.Nombre)
                .ToListAsync();
        }

        public async Task<List<Sede>> GetSedesAsync()
        {
            return await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo && s.Nombre.Trim() != string.Empty)
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        public async Task<List<Producto>> GetProductosAsync()
        {
            return await _appData.Productos
                .AsNoTracking()
                .Where(p => p.Estado == 1 && p.Nombre.Trim() != string.Empty)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> GetProductoAsync(int idProducto)
        {
            return await _appData.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == idProducto);
        }

        public async Task<int?> GetIdEmpleadoAsync(int idUsuario)
        {
            return await _appData.Usuarios
                .AsNoTracking()
                .Where(u => u.IdUsuario == idUsuario)
                .Select(u => (int?)u.IdEmpleado)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ClienteExisteAsync(int idCliente)
        {
            return await _appData.Clientes
                .AnyAsync(c => c.IdCliente == idCliente);
        }

        public async Task<bool> EmpleadoExisteAsync(int idEmpleado)
        {
            return await _appData.Empleados
                .AnyAsync(e => e.IdEmpleado == idEmpleado);
        }

        public async Task<bool> MetodoPagoExisteAsync(int idMetodoPago)
        {
            return await _appData.MetodosPago
                .AnyAsync(mp => mp.IdMetPago == idMetodoPago);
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

        public void AddVenta(Venta venta)
        {
            _appData.Ventas.Add(venta);
        }

        public void AddReserva(ReservaStock reserva)
        {
            _appData.ReservasStock.Add(reserva);
        }

        public void UpdateVenta(Venta venta)
        {
            _appData.Ventas.Update(venta);
        }

        public void UpdateReserva(ReservaStock reserva)
        {
            _appData.ReservasStock.Update(reserva);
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
