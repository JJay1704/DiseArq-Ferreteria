using Ferreteria.Models;
using Ferreteria.States;
using Ferreteria.ViewModels;

namespace Ferreteria.Services
{
    public interface ITrasladoService
    {
        Task<List<TrasladoVM>> ListarTrasladosAsync(
            int? idSedeOrigen = null,
            int? idSedeDestino = null,
            EstadoTraslado? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<TrasladoVM?> ObtenerTrasladoAsync(int idTraslado);

        Task<(string? Error, int Id)> CrearTrasladoAsync(
            TrasladoVM modelo, int idUsuario);
        Task<string?> AutorizarTrasladoAsync(int idTraslado);
        Task<string?> ConfirmarTrasladoAsync(
            int idTraslado, int idUsuario);
        Task<string?> AnularTrasladoAsync(int idTraslado);

        Task<List<Sede>> ListarSedesAsync();
        Task<List<Producto>> ListarProductosAsync();
    }
}
