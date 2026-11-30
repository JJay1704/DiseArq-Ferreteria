using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public interface IVentaRepository
    {
        Task<List<Venta>> GetVentasAsync(
            int? idSede = null,
            EstadoVenta? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<Venta?> GetVentaAsync(int idVenta);

        Task<List<ReservaStock>> GetReservasAsync(
            bool soloActivas = false, bool soloVencidas = false);
        Task<List<ReservaStock>> GetReservasActivasPorVentaAsync(int idVenta);
        Task<List<ReservaStock>> GetReservasVencidasParaLiberarAsync();
        Task<ReservaStock?> GetReservaAsync(int idReserva);

        Task<List<Cliente>> GetClientesAsync();
        Task<Cliente?> GetClienteAsync(int idCliente);
        Task<List<Empleado>> GetEmpleadosAsync();
        Task<List<MetodoPago>> GetMetodosPagoAsync();
        Task<List<Sede>> GetSedesAsync();
        Task<List<Producto>> GetProductosAsync();
        Task<Producto?> GetProductoAsync(int idProducto);

        Task<int?> GetIdEmpleadoAsync(int idUsuario);
        Task<bool> ClienteExisteAsync(int idCliente);
        Task<bool> EmpleadoExisteAsync(int idEmpleado);
        Task<bool> MetodoPagoExisteAsync(int idMetodoPago);
        Task<bool> SedeExisteAsync(int idSede);
        Task<bool> UsuarioExisteAsync(int idUsuario);

        void AddVenta(Venta venta);
        void AddReserva(ReservaStock reserva);
        void UpdateVenta(Venta venta);
        void UpdateReserva(ReservaStock reserva);

        Task<IDbContextTransaction> BeginTransactionAsync();
        Task SaveChangesAsync();
    }
}
