using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class OrdenCompra
    {
        [Key]
        public int IdOrdenCompra { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? IdRequerimiento { get; set; }

        public int IdProveedor { get; set; }

        public int IdSede { get; set; }

        public int IdUsuario { get; set; }

        public int Estado { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [StringLength(300)]
        public string? Observacion { get; set; }

        // Relaciones
        [ForeignKey("IdRequerimiento")]
        public virtual RequerimientoCompra? Requerimiento { get; set; }

        [ForeignKey("IdProveedor")]
        public virtual Proveedor Proveedor { get; set; } = null!;

        [ForeignKey("IdSede")]
        public virtual Sede Sede { get; set; } = null!;

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;

        public virtual ICollection<DetalleOrdenCompra> Detalles { get; set; }
            = new List<DetalleOrdenCompra>();

        public virtual ICollection<IngresoCompra> Ingresos { get; set; }
            = new List<IngresoCompra>();
    }
}
