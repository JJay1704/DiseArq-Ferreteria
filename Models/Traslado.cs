using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class Traslado
    {
        [Key]
        public int IdTraslado { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdSedeOrigen { get; set; }

        public int IdSedeDestino { get; set; }

        public int IdUsuario { get; set; }

        public int Estado { get; set; }

        [StringLength(300)]
        public string? Observacion { get; set; }

        // Relaciones
        [ForeignKey("IdSedeOrigen")]
        public virtual Sede SedeOrigen { get; set; } = null!;

        [ForeignKey("IdSedeDestino")]
        public virtual Sede SedeDestino { get; set; } = null!;

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;

        public virtual ICollection<DetalleTraslado> Detalles { get; set; }
            = new List<DetalleTraslado>();
    }
}
