
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class EmpleadoVM
    {
        public int IdEmpleado { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres.")]
        [StringLength(200)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el apellido paterno.")]
        [StringLength(50)]
        [Display(Name = "Apellido paterno")]
        public string ApePat { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Apellido materno")]
        public string? ApeMat { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de documento.")]
        [StringLength(5)]
        [Display(Name = "Tipo de documento")]
        public string TipoDoc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el número de documento.")]
        [StringLength(12)]
        [Display(Name = "Número de documento")]
        public string NumDoc { get; set; } = string.Empty;
    }
}
