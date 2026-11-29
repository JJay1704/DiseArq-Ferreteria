
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class UsuarioEditarVM
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Ingrese el correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(150)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un rol.")]
        [Display(Name = "Rol")]
        public int IdRol { get; set; }

        [Display(Name = "Usuario activo")]
        public bool Activo { get; set; }
    }
}
