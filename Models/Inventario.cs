using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class Inventario
    {
        [Key]
        public int IdInventario { get; set; }

        public int IdProducto { get; set; }

        public int IdSede { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockActual { get; set; } = 0.00m;

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockReservado { get; set; } = 0.00m;

        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        // Relaciones
        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;

        [ForeignKey("IdSede")]
        public virtual Sede Sede { get; set; } = null!;
    }
}
