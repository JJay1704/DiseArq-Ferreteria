using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class IngresoCompra
    {
        [Key]
        public int IdIngresoCompra { get; set; }

        public int IdOrdenCompra { get; set; }

        public int IdDetalleOrden { get; set; }

        public int IdProducto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadOrdenada { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadRecibida { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadDanada { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal CantidadIngresada { get; set; }

        [StringLength(200)]
        public string? Observacion { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int IdUsuario { get; set; }

        // Relaciones
        [ForeignKey("IdOrdenCompra")]
        public virtual OrdenCompra Orden { get; set; } = null!;

        [ForeignKey("IdDetalleOrden")]
        public virtual DetalleOrdenCompra Detalle { get; set; } = null!;

        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;
    }
}
