using Ferreteria.Models;

namespace Ferreteria.Services
{
    public interface IComprobanteService
    {
        Task<List<ComprobanteElectronico>> ListarAsync();
        Task<ComprobanteElectronico?> ObtenerAsync(int idComprobante);
        Task<ComprobanteElectronico?> ObtenerPorVentaAsync(int idVenta);
        Task<string?> ReenviarAsync(int idComprobante);
        Task<string?> EliminarRechazadoAsync(int idComprobante);
        Task<(string? Error, int IdComprobante)> EmitirAsync(
            int idVenta, TipoComprobanteElectronico tipo);
    }
}
