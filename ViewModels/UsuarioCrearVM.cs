
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class UsuarioCrearVM
    {
        [Required(ErrorMessage = "Ingrese el correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la contraseña.")]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un empleado.")]
        [Display(Name = "Empleado")]
        public int IdEmpleado { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un rol.")]
        [Display(Name = "Rol")]
        public int IdRol { get; set; }

        [Display(Name = "Usuario activo")]
        public bool Activo { get; set; } = true;
    }
}
