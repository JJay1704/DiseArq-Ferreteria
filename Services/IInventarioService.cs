using Ferreteria.Models;
using Ferreteria.ViewModels;

namespace Ferreteria.Services
{
    public interface IInventarioService
    {
        Task<List<InventarioVM>> ListarStockAsync(
            string? buscar = null,
            int? idSede = null,
            bool soloAlertas = false);

        Task<InventarioVM?> ObtenerStockAsync(
            int idProducto, int idSede);

        Task<List<MovimientoStockVM>> ListarMovimientosAsync(
            int? idProducto = null,
            int? idSede = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);

        Task<List<Producto>> ListarProductosAsync();

        Task<List<Sede>> ListarSedesAsync();

        Task<string?> RegistrarMovimientoAsync(
            MovimientoStockVM modelo, int? idUsuario);

        Task<string?> RegistrarMovimientosAsync(
            IReadOnlyList<MovimientoStockVM> movimientos,
            int? idUsuario);
    }
}
