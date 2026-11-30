namespace Ferreteria.ViewModels
{
    public class InventarioVM
    {
        public int IdProducto { get; set; }

        public string Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string Unidad { get; set; } = string.Empty;

        public int IdSede { get; set; }

        public string SedeNombre { get; set; } = string.Empty;

        public decimal StockActual { get; set; }

        public decimal StockReservado { get; set; }

        public decimal StockMinimo { get; set; }

        public decimal StockDisponible => StockActual - StockReservado;

        public bool TieneAlerta => StockDisponible <= StockMinimo;

        public DateTime? FechaActualizacion { get; set; }
    }
}
