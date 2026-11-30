
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class UsuarioPasswordVM
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese la nueva contraseña.")]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la nueva contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}
