using Ferreteria.Models;
using Ferreteria.States;
using Ferreteria.ViewModels;

namespace Ferreteria.Services
{
    public interface ICompraService
    {
        // Proveedores
        Task<List<ProveedorVM>> ListarProveedoresAsync(
            string? buscar = null, bool soloActivos = false);
        Task<ProveedorVM?> ObtenerProveedorAsync(int idProveedor);
        Task<string?> GuardarProveedorAsync(ProveedorVM modelo);
        Task<string?> DesactivarProveedorAsync(int idProveedor);

        // Requerimientos de compra
        Task<List<RequerimientoVM>> ListarRequerimientosAsync(
            int? idSede = null,
            EstadoRequerimiento? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<RequerimientoVM?> ObtenerRequerimientoAsync(int idRequerimiento);
        Task<(string? Error, int Id)> CrearRequerimientoAsync(
            RequerimientoVM modelo, int idUsuario);
        Task<string?> CambiarEstadoRequerimientoAsync(
            int idRequerimiento, EstadoRequerimiento nuevoEstado);
        Task<List<RequerimientoVM>> ListarRequerimientosPendientesAsync();

        // Órdenes de compra
        Task<List<OrdenCompraVM>> ListarOrdenesAsync(
            int? idProveedor = null,
            int? idSede = null,
            EstadoOrdenCompra? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<OrdenCompraVM?> ObtenerOrdenAsync(int idOrdenCompra);
        Task<(string? Error, int Id)> CrearOrdenAsync(
            OrdenCompraVM modelo, int idUsuario);
        Task<string?> CambiarEstadoOrdenAsync(
            int idOrdenCompra, EstadoOrdenCompra nuevoEstado);
        Task<RecepcionVM?> ObtenerRecepcionAsync(int idOrdenCompra);
        Task<string?> RegistrarRecepcionAsync(
            RecepcionVM modelo, int idUsuario);

        // Auxiliares para formularios
        Task<List<Producto>> ListarProductosAsync();
        Task<List<Sede>> ListarSedesAsync();
    }
}
