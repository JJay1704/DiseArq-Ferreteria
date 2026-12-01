using System.Data;
using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.States;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Services
{
    public class ComprobanteService : IComprobanteService
    {
        private readonly AppData _appData;

        public ComprobanteService(AppData appData)
        {
            _appData = appData;
        }

        public async Task<List<ComprobanteElectronico>> ListarAsync()
        {
            return await _appData.ComprobantesElectronicos
                .AsNoTracking()
                .OrderByDescending(c => c.FechaEmision)
                .ThenByDescending(c => c.IdComprobante)
                .ToListAsync();
        }

        public async Task<ComprobanteElectronico?> ObtenerAsync(int idComprobante)
        {
            return await _appData.ComprobantesElectronicos
                .AsNoTracking()
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.IdComprobante == idComprobante);
        }

        public async Task<ComprobanteElectronico?> ObtenerPorVentaAsync(int idVenta)
        {
            return await _appData.ComprobantesElectronicos
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdVenta == idVenta);
        }

        public async Task<string?> ReenviarAsync(int idComprobante)
        {
            var comprobante = await _appData.ComprobantesElectronicos
                .FirstOrDefaultAsync(c => c.IdComprobante == idComprobante);

            if (comprobante == null)
            {
                return "El comprobante seleccionado no existe.";
            }

            if (comprobante.Estado != EstadoComprobanteElectronico.Rechazado)
            {
                return "Solo se pueden reenviar comprobantes rechazados.";
            }

            var venta = await _appData.Ventas
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.IdVenta == comprobante.IdVenta);

            if (venta == null || venta.Estado != (int)EstadoVenta.Pagada)
            {
                return "No se encontró una venta pagada asociada al comprobante.";
            }

            var cliente = await _appData.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == venta.IdCliente);
            if (cliente == null)
            {
                return "No se encontró el cliente asociado a la venta.";
            }

            var tipoDocumento = cliente.TipoDoc.Trim();
            var numeroDocumento = cliente.NumDoc.Trim();
            var validacion = ValidarReceptor(
                comprobante.Tipo, tipoDocumento, numeroDocumento);

            var clienteNombre = string.Join(" ", new[]
                {
                    cliente.Nombres,
                    cliente.ApePat,
                    cliente.ApeMat
                }
                .Where(parte => !string.IsNullOrWhiteSpace(parte)));

            var nombreFinal = string.IsNullOrWhiteSpace(clienteNombre)
                ? cliente.Nombres
                : clienteNombre;
            comprobante.ClienteNombre = nombreFinal.Length > 200
                ? nombreFinal[..200]
                : nombreFinal;
            comprobante.TipoDocumentoCliente = tipoDocumento;
            comprobante.NumeroDocumentoCliente = numeroDocumento;
            comprobante.Estado = validacion == null
                ? EstadoComprobanteElectronico.Aceptado
                : EstadoComprobanteElectronico.Rechazado;
            comprobante.Respuesta = validacion == null
                ? "SUNAT aceptó el comprobante."
                : $"SUNAT rechazó el comprobante: {validacion}";

            try
            {
                await _appData.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "No se pudo actualizar el comprobante.";
            }

            return validacion;
        }

        public async Task<string?> EliminarRechazadoAsync(int idComprobante)
        {
            var comprobante = await _appData.ComprobantesElectronicos
                .Include(c => c.Detalles)
                .FirstOrDefaultAsync(c => c.IdComprobante == idComprobante);

            if (comprobante == null)
            {
                return "El comprobante seleccionado no existe.";
            }

            if (comprobante.Estado != EstadoComprobanteElectronico.Rechazado)
            {
                return "Solo se pueden eliminar comprobantes rechazados.";
            }

            try
            {
                _appData.ComprobantesElectronicos.Remove(comprobante);
                await _appData.SaveChangesAsync();
                return null;
            }
            catch (DbUpdateException)
            {
                return "No se pudo eliminar el comprobante.";
            }
        }

        public async Task<(string? Error, int IdComprobante)> EmitirAsync(
            int idVenta, TipoComprobanteElectronico tipo)
        {
            if (!Enum.IsDefined(tipo))
            {
                return ("Seleccione un tipo de comprobante válido.", 0);
            }

            var venta = await _appData.Ventas
                .AsNoTracking()
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.IdVenta == idVenta);

            if (venta == null)
            {
                return ("La venta seleccionada no existe.", 0);
            }

            if (venta.Estado != (int)EstadoVenta.Pagada)
            {
                return ("Solo se pueden emitir comprobantes para ventas pagadas.", 0);
            }

            await using var transaccion = await _appData.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                var existente = await _appData.ComprobantesElectronicos
                    .AsNoTracking()
                    .AnyAsync(c => c.IdVenta == idVenta);

                if (existente)
                {
                    return ("Esta venta ya tiene un comprobante electrónico emitido.", 0);
                }

                var cliente = await _appData.Clientes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.IdCliente == venta.IdCliente);
                if (cliente == null)
                {
                    return ("No se encontró el cliente asociado a la venta.", 0);
                }

                var tipoDocumentoCliente = cliente.TipoDoc.Trim();
                var numeroDocumentoCliente = cliente.NumDoc.Trim();
                var clienteNombre = string.Join(" ", new[]
                    {
                        cliente.Nombres,
                        cliente.ApePat,
                        cliente.ApeMat
                    }
                    .Where(parte => !string.IsNullOrWhiteSpace(parte)));

                var validacion = ValidarReceptor(
                    tipo, tipoDocumentoCliente, numeroDocumentoCliente);
                var serie = tipo == TipoComprobanteElectronico.Boleta
                    ? "B001"
                    : "F001";
                var ultimoCorrelativo = await _appData.ComprobantesElectronicos
                    .Where(c => c.Tipo == tipo && c.Serie == serie)
                    .Select(c => (int?)c.Correlativo)
                    .MaxAsync() ?? 0;

                var comprobante = new ComprobanteElectronico
                {
                    IdVenta = venta.IdVenta,
                    Tipo = tipo,
                    Serie = serie,
                    Correlativo = ultimoCorrelativo + 1,
                    FechaEmision = DateTime.Now,
                    Estado = validacion == null
                        ? EstadoComprobanteElectronico.Aceptado
                        : EstadoComprobanteElectronico.Rechazado,
                    ClienteNombre = string.IsNullOrWhiteSpace(clienteNombre)
                        ? cliente.Nombres
                        : clienteNombre,
                    TipoDocumentoCliente = tipoDocumentoCliente,
                    NumeroDocumentoCliente = numeroDocumentoCliente,
                    SubTotal = venta.SubTotal,
                    Impuesto = venta.Impuesto,
                    Total = venta.Total,
                    Respuesta = validacion == null
                        ? "SUNAT aceptó el comprobante."
                        : $"SUNAT rechazó el comprobante: {validacion}",
                    Detalles = venta.Detalles.Select(detalle =>
                    {
                        var importeBruto = detalle.Cant * detalle.PrecUnit;
                        var descuento = detalle.Descuento ?? 0m;

                        return new DetalleComprobanteElectronico
                        {
                            CodigoProducto = detalle.Producto?.Codigo ?? string.Empty,
                            Descripcion = detalle.Producto?.Nombre ?? "Producto",
                            Cantidad = detalle.Cant,
                            PrecioUnitario = detalle.PrecUnit,
                            Descuento = descuento,
                            Importe = importeBruto - descuento
                        };
                    }).ToList()
                };

                _appData.ComprobantesElectronicos.Add(comprobante);
                await _appData.SaveChangesAsync();
                await transaccion.CommitAsync();

                return (null, comprobante.IdComprobante);
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();
                return ("No se pudo registrar el comprobante. Intente nuevamente.", 0);
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        private static string? ValidarReceptor(
            TipoComprobanteElectronico tipo,
            string tipoDocumento,
            string numeroDocumento)
        {
            if (string.IsNullOrWhiteSpace(tipoDocumento) ||
                string.IsNullOrWhiteSpace(numeroDocumento))
            {
                return "El cliente debe tener tipo y número de documento registrados.";
            }

            if (tipo == TipoComprobanteElectronico.Factura)
            {
                var tipoNormalizado = tipoDocumento
                    .Replace(".", string.Empty)
                    .Replace(" ", string.Empty)
                    .ToUpperInvariant();

                if (tipoNormalizado != "RUC" ||
                    numeroDocumento.Length != 11 ||
                    !numeroDocumento.All(char.IsDigit))
                {
                    return "Para emitir una factura, el cliente debe tener un RUC válido de 11 dígitos.";
                }
            }

            return null;
        }
    }
}
