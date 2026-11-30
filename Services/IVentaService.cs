using Ferreteria.Models;
using Ferreteria.States;
using Ferreteria.ViewModels;

namespace Ferreteria.Services
{
    public interface IVentaService
    {
        Task<List<VentaVM>> ListarVentasAsync(
            int? idSede = null,
            EstadoVenta? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<VentaVM?> ObtenerVentaAsync(int idVenta);

        Task<(string? Error, int Id)> CrearPedidoAsync(
            VentaVM modelo, int idUsuario);
        Task<string?> ConfirmarVentaAsync(int idVenta, int idUsuario);
        Task<string?> AnularVentaAsync(int idVenta, int idUsuario);

        Task<List<ReservaStockVM>> ListarReservasAsync(
            bool soloActivas = false, bool soloVencidas = false);
        Task<(string? Error, int Cantidad)> LiberarReservasVencidasAsync(
            int idUsuario);

        Task<List<Cliente>> ListarClientesAsync();
        Task<List<Empleado>> ListarEmpleadosAsync();
        Task<List<MetodoPago>> ListarMetodosPagoAsync();
        Task<List<Sede>> ListarSedesAsync();
        Task<List<Producto>> ListarProductosAsync();
    }
}
