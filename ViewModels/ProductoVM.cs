using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class ProductoVM
    {
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "Ingrese el código.")]
        [StringLength(50)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione una categoría.")]
        [Display(Name = "Categoría")]
        public int IdCat { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione una marca.")]
        [Display(Name = "Marca")]
        public int IdMarca { get; set; }

        [StringLength(50)]
        public string? Tipo { get; set; }

        [Required(ErrorMessage = "Ingrese la unidad de medida.")]
        [StringLength(50)]
        public string Unidad { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "99999999.99",
            ErrorMessage = "Ingrese un precio de costo válido.")]
        [Display(Name = "Precio de costo")]
        public decimal PrecioCosto { get; set; }

        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Ingrese un precio de venta mayor a cero.")]
        [Display(Name = "Precio de venta")]
        public decimal PrecioVenta { get; set; }

        [Range(typeof(decimal), "0", "99999999.99",
            ErrorMessage = "Ingrese un stock mínimo válido.")]
        [Display(Name = "Stock mínimo")]
        public decimal StockMinimo { get; set; }

        [StringLength(50)]
        [Display(Name = "Ubicación")]
        public string? Ubicacion { get; set; }

        [Range(0, 1, ErrorMessage = "Seleccione un estado válido.")]
        public byte Estado { get; set; } = 1;
    }
}