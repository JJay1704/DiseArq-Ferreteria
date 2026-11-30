namespace Ferreteria.ViewModels
{
    public class DetalleOrdenVM
    {
        public int IdDetalleOrden { get; set; }

        public int IdProducto { get; set; }

        public string? ProductoNombre { get; set; }

        public decimal Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
