using Ferreteria.Models;

namespace Ferreteria.Repositories
{
    public interface IInventarioRepository
    {
        Task<List<Producto>> GetProductosAsync();

        Task<Producto?> GetProductoAsync(int idProducto);

        Task<List<Sede>> GetSedesAsync();

        Task<Sede?> GetSedeAsync(int idSede);

        Task<List<Inventario>> GetInventarioAsync();

        Task<Inventario?> GetInventarioPorProductoSedeAsync(
            int idProducto, int idSede);

        Task<List<MovimientoStock>> GetMovimientosAsync(
            int? idProducto = null,
            int? idSede = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);

        Task<bool> ProductoExisteAsync(int idProducto);

        Task<bool> SedeExisteAsync(int idSede);

        Task<bool> UsuarioExisteAsync(int idUsuario);

        // Producto, inventario y movimiento se guardan en una sola
        // llamada a SaveChanges para mantener la operación atómica.
        Task RegistrarMovimientoAsync(
            Inventario inventario,
            MovimientoStock movimiento,
            decimal variacionStockProducto);

        Task RegistrarMovimientosAsync(
            IReadOnlyList<(
                Inventario Inventario,
                MovimientoStock Movimiento,
                decimal VariacionStockProducto)> movimientos);
    }
}
