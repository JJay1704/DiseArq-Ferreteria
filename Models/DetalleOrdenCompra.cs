using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class DetalleOrdenCompra
    {
        [Key]
        public int IdDetalleOrden { get; set; }

        public int IdOrdenCompra { get; set; }

        public int IdProducto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        // Relaciones
        [ForeignKey("IdOrdenCompra")]
        public virtual OrdenCompra Orden { get; set; } = null!;

        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;
    }
}
