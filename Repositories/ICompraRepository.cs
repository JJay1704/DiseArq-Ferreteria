using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore.Storage;

namespace Ferreteria.Repositories
{
    public interface ICompraRepository
    {
        // Proveedores
        Task<List<Proveedor>> GetProveedoresAsync(
            string? buscar = null, bool soloActivos = false);
        Task<Proveedor?> GetProveedorAsync(int idProveedor);
        Task<bool> RucExisteAsync(string ruc, int? idExcluido = null);
        Task<bool> ProveedorTieneOrdenesAsync(int idProveedor);
        void AddProveedor(Proveedor proveedor);
        void UpdateProveedor(Proveedor proveedor);

        // Requerimientos
        Task<List<RequerimientoCompra>> GetRequerimientosAsync(
            int? idSede = null,
            EstadoRequerimiento? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<RequerimientoCompra?> GetRequerimientoAsync(int idRequerimiento);
        Task<List<RequerimientoCompra>> GetRequerimientosPendientesAsync();
        void AddRequerimiento(RequerimientoCompra requerimiento);
        void UpdateRequerimiento(RequerimientoCompra requerimiento);

        // Órdenes de compra
        Task<List<OrdenCompra>> GetOrdenesAsync(
            int? idProveedor = null,
            int? idSede = null,
            EstadoOrdenCompra? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null);
        Task<OrdenCompra?> GetOrdenAsync(int idOrdenCompra);
        void AddOrden(OrdenCompra orden);
        void UpdateOrden(OrdenCompra orden);
        void AddIngreso(IngresoCompra ingreso);

        // Auxiliares para validaciones y formularios
        Task<List<Producto>> GetProductosAsync();
        Task<List<Sede>> GetSedesAsync();
        Task<Producto?> GetProductoAsync(int idProducto);
        Task<bool> ProductoExisteAsync(int idProducto);
        Task<bool> SedeExisteAsync(int idSede);
        Task<bool> UsuarioExisteAsync(int idUsuario);
        Task<bool> RequerimientoExisteAsync(int idRequerimiento);

        // Operaciones atómicas (recepción de órdenes)
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task SaveChangesAsync();
    }
}
