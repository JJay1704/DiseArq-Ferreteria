using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public interface ITrasladoRepository
    {
        Task<List<Traslado>> GetTrasladosAsync(
            int? idSedeOrigen = null,
            int? idSedeDestino = null,
            EstadoTraslado? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<Traslado?> GetTrasladoAsync(int idTraslado);

        Task<List<Sede>> GetSedesAsync();
        Task<List<Producto>> GetProductosAsync();
        Task<Producto?> GetProductoAsync(int idProducto);
        Task<bool> SedeExisteAsync(int idSede);
        Task<bool> UsuarioExisteAsync(int idUsuario);

        void AddTraslado(Traslado traslado);
        void UpdateTraslado(Traslado traslado);

        Task<IDbContextTransaction> BeginTransactionAsync();
        Task SaveChangesAsync();
    }
}
