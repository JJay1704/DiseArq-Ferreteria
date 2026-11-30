using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public class DetalleRequerimiento
    {
        [Key]
        public int IdDetalleRequerimiento { get; set; }

        public int IdRequerimiento { get; set; }

        public int IdProducto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        // Relaciones
        [ForeignKey("IdRequerimiento")]
        public virtual RequerimientoCompra Requerimiento { get; set; } = null!;

        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;
    }
}
