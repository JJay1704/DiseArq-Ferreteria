using Ferreteria.States;

namespace Ferreteria.ViewModels
{
    public class VentaVM
    {
        public const decimal TasaIgv = 0.18m;

        public int IdVenta { get; set; }

        public DateTime Fecha { get; set; }

        public int IdCliente { get; set; }

        public string? ClienteNombre { get; set; }

        public string? ClienteTipoDocumento { get; set; }

        public string? ClienteNumeroDocumento { get; set; }

        public int IdEmpleado { get; set; }

        public string? EmpleadoNombre { get; set; }

        public int IdMetodoPago { get; set; }

        public string? MetodoPagoNombre { get; set; }

        public int IdSede { get; set; }

        public string? SedeNombre { get; set; }

        public int Estado { get; set; } = (int)EstadoVenta.Pendiente;

        public string EstadoNombre =>
            Enum.IsDefined(typeof(EstadoVenta), Estado)
                ? ((EstadoVenta)Estado).ToString()
                : string.Empty;

        public decimal SubTotal { get; set; }

        public decimal Impuesto { get; set; }

        public decimal Total { get; set; }

        public int? IdComprobante { get; set; }

        public string? NumeroComprobante { get; set; }

        public string? TipoComprobante { get; set; }

        public string? EstadoComprobante { get; set; }

        public decimal SubtotalCalculado =>
            Lineas.Sum(l => l.Subtotal);

        public decimal ImpuestoCalculado =>
            decimal.Round(SubtotalCalculado * TasaIgv, 2);

        public decimal TotalCalculado =>
            SubtotalCalculado + ImpuestoCalculado;

        public List<DetalleVentaVM> Lineas { get; set; }
            = Enumerable.Range(0, 5)
                .Select(_ => new DetalleVentaVM())
                .ToList();
    }
}
