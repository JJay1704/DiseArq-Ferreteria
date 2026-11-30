using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public class TrasladoRepository : ITrasladoRepository
    {
        private readonly AppData _appData;

        public TrasladoRepository(AppData appData)
        {
            _appData = appData;
        }

        public async Task<List<Traslado>> GetTrasladosAsync(
            int? idSedeOrigen = null,
            int? idSedeDestino = null,
            EstadoTraslado? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var consulta = _appData.Traslados
                .AsNoTracking()
                .Include(t => t.SedeOrigen)
                .Include(t => t.SedeDestino)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Producto)
                .AsQueryable();

            if (idSedeOrigen.HasValue)
            {
                consulta = consulta.Where(t =>
                    t.IdSedeOrigen == idSedeOrigen.Value);
            }

            if (idSedeDestino.HasValue)
            {
                consulta = consulta.Where(t =>
                    t.IdSedeDestino == idSedeDestino.Value);
            }

            if (estado.HasValue)
            {
                consulta = consulta.Where(t => t.Estado == (int)estado.Value);
            }

            if (desde.HasValue)
            {
                consulta = consulta.Where(t => t.Fecha >= desde.Value);
            }

            if (hastaExclusivo.HasValue)
            {
                consulta = consulta.Where(t => t.Fecha < hastaExclusivo.Value);
            }

            return await consulta
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.IdTraslado)
                .ToListAsync();
        }

        public async Task<Traslado?> GetTrasladoAsync(int idTraslado)
        {
            return await _appData.Traslados
                .Include(t => t.SedeOrigen)
                .Include(t => t.SedeDestino)
                .Include(t => t.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(t => t.IdTraslado == idTraslado);
        }

        public async Task<List<Sede>> GetSedesAsync()
        {
            return await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .ToListAsync();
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

        public async Task<bool> SedeExisteAsync(int idSede)
        {
            return await _appData.Sedes.AnyAsync(s => s.IdSede == idSede);
        }

        public async Task<bool> UsuarioExisteAsync(int idUsuario)
        {
            return await _appData.Usuarios
                .AnyAsync(u => u.IdUsuario == idUsuario);
        }

        public void AddTraslado(Traslado traslado)
        {
            _appData.Traslados.Add(traslado);
        }

        public void UpdateTraslado(Traslado traslado)
        {
            _appData.Traslados.Update(traslado);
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
