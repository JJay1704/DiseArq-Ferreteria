
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.ViewModels
{
    public class ClienteVM
    {
        public int IdCliente { get; set; }

        [Display(Name = "Código")]
        [StringLength(100)]
        public string? Codigo { get; set; }

        [Required(ErrorMessage = "Ingrese los nombres o razón social.")]
        [StringLength(200)]
        [Display(Name = "Nombres o razón social")]
        public string Nombres { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Apellido paterno")]
        public string? ApePat { get; set; }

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

        [Range(1, int.MaxValue,
            ErrorMessage = "Seleccione un tipo de cliente.")]
        [Display(Name = "Tipo de cliente")]
        public int TpeCliente { get; set; }

        [StringLength(100)]
        [Display(Name = "Número de cuenta")]
        public string? NumCuenta { get; set; }
    }
}
