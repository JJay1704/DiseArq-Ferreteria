using Ferreteria.Models;

namespace Ferreteria.ViewModels
{
    public class ReservaStockVM
    {
        public int IdReserva { get; set; }

        public int IdProducto { get; set; }

        public string? ProductoNombre { get; set; }

        public int IdSede { get; set; }

        public string? SedeNombre { get; set; }

        public decimal Cantidad { get; set; }

        public DateTime FechaCreacion { get; set; }

        public DateTime FechaExpiracion { get; set; }

        public int Estado { get; set; }

        public string EstadoNombre =>
            Enum.IsDefined(typeof(EstadoReservaStock), Estado)
                ? ((EstadoReservaStock)Estado).ToString()
                : string.Empty;

        public int? IdVenta { get; set; }

        public string? Referencia { get; set; }

        public bool EstaVencida =>
            Estado == (int)EstadoReservaStock.Activa &&
            FechaExpiracion < DateTime.Now;
    }
}
