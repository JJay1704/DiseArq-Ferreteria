using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class DetalleRequerimientoVM
    {
        [Display(Name = "Producto")]
        public int? IdProducto { get; set; }

        [Display(Name = "Cantidad")]
        public decimal Cantidad { get; set; }

        public string? ProductoNombre { get; set; }
    }
}
