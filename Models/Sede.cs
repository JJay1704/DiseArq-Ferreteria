
using System.ComponentModel.DataAnnotations;

namespace Ferreteria.Models
{
    public class Sede
    {
        [Key]
        public int IdSede { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [StringLength(200)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}
