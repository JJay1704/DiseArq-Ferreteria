using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class DetalleTraslado
    {
        [Key]
        public int IdDetalleTraslado { get; set; }

        public int IdTraslado { get; set; }

        public int IdProducto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        // Relaciones
        [ForeignKey("IdTraslado")]
        public virtual Traslado Traslado { get; set; } = null!;

        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;
    }
}
