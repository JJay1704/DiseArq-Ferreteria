namespace Ferreteria.ViewModels
{
    public class RecepcionDetalleVM
    {
        public int IdDetalleOrden { get; set; }

        public int IdProducto { get; set; }

        public string? ProductoNombre { get; set; }

        public decimal CantidadOrdenada { get; set; }

        public decimal CantidadRecibida { get; set; }

        public decimal CantidadDanada { get; set; }

        public decimal CantidadIngresada =>
            Math.Max(0, CantidadRecibida - CantidadDanada);

        public string? Observacion { get; set; }
    }

    public class RecepcionVM
    {
        public int IdOrdenCompra { get; set; }

        public string? ProveedorNombre { get; set; }

        public string? SedeNombre { get; set; }

        public List<RecepcionDetalleVM> Detalles { get; set; }
            = new List<RecepcionDetalleVM>();
    }
}
