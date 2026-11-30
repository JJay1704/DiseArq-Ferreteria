using Ferreteria.States;

namespace Ferreteria.ViewModels
{
    public class OrdenCompraVM
    {
        public int IdOrdenCompra { get; set; }

        public DateTime Fecha { get; set; }

        public int? IdRequerimiento { get; set; }

        public int IdProveedor { get; set; }

        public string? ProveedorNombre { get; set; }

        public int IdSede { get; set; }

        public string? SedeNombre { get; set; }

        public int Estado { get; set; } = (int)EstadoOrdenCompra.Pendiente;

        public string EstadoNombre =>
            Enum.IsDefined(typeof(EstadoOrdenCompra), Estado)
                ? ((EstadoOrdenCompra)Estado).ToString()
                : string.Empty;

        public string? Observacion { get; set; }

        public decimal Total => Lineas.Sum(l => l.Subtotal);

        public List<DetalleOrdenVM> Lineas { get; set; }
            = Enumerable.Range(0, 5)
                .Select(_ => new DetalleOrdenVM())
                .ToList();

        public List<RecepcionDetalleVM> Ingresos { get; set; }
            = new List<RecepcionDetalleVM>();
    }
}
