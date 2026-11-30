namespace Ferreteria.ViewModels
{
    public class DetalleVentaVM
    {
        public int IdProducto { get; set; }

        public string? Codigo { get; set; }

        public string? ProductoNombre { get; set; }

        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Descuento { get; set; }

        public decimal Subtotal =>
            Math.Max(0, Cantidad * PrecioUnitario - Descuento);
    }
}
