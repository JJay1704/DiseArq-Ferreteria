using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class ProveedorVM
    {
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "Ingrese el RUC.")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "El RUC debe tener 11 dígitos.")]
        [RegularExpression(@"^\d{11}$",
            ErrorMessage = "El RUC solo debe contener números.")]
        [Display(Name = "RUC")]
        public string Ruc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la razón social.")]
        [StringLength(150)]
        [Display(Name = "Razón social")]
        public string RazonSocial { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Contacto { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        public string? Correo { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        [Display(Name = "Proveedor activo")]
        public bool Activo { get; set; } = true;
    }
}
