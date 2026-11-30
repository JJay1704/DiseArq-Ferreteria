using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class RequerimientoCompra
    {
        [Key]
        public int IdRequerimiento { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdSede { get; set; }

        public int IdUsuario { get; set; }

        public int Estado { get; set; }

        [StringLength(300)]
        public string? Observacion { get; set; }

        // Relaciones
        [ForeignKey("IdSede")]
        public virtual Sede Sede { get; set; } = null!;

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;

        public virtual ICollection<DetalleRequerimiento> Detalles { get; set; }
            = new List<DetalleRequerimiento>();
    }
}
