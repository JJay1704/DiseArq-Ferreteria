
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class SedeVM
    {
        public int IdSede { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre de la sede.")]
        [StringLength(100)]
        [Display(Name = "Nombre de la sede")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la ciudad.")]
        [StringLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Dirección")]
        public string? Direccion { get; set; }

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Display(Name = "Sede activa")]
        public bool Activo { get; set; } = true;
    }
}
