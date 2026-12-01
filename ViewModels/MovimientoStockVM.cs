using System.ComponentModel.DataAnnotations;
using Ferreteria.Models;

namespace Ferreteria.ViewModels
{
    public class MovimientoStockVM
    {
        public int IdMovimientoStock { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto.")]
        [Display(Name = "Producto")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una sede.")]
        [Display(Name = "Sede")]
        public int IdSede { get; set; }

        [Range(1, 6, ErrorMessage = "Seleccione un tipo de movimiento.")]
        [Display(Name = "Tipo de movimiento")]
        public int Tipo { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Ingrese una cantidad mayor a cero.")]
        public decimal Cantidad { get; set; }

        [StringLength(50)]
        public string? Referencia { get; set; }

        [StringLength(200)]
        public string? Observacion { get; set; }

        public bool ConsumeReserva { get; set; }

        // Datos de solo lectura para el listado
        public string? ProductoNombre { get; set; }

        public string? SedeNombre { get; set; }

        public string? UsuarioNombre { get; set; }

        public string TipoNombre => Enum.IsDefined(typeof(TipoMovimientoStock), Tipo)
            ? ((TipoMovimientoStock)Tipo).ToString()
            : string.Empty;

        public decimal StockAnterior { get; set; }

        public decimal StockPosterior { get; set; }

        public DateTime Fecha { get; set; }

        public int? IdUsuario { get; set; }
    }
}
