using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public enum EstadoReservaStock
    {
        Activa = 0,
        Consumida = 1,
        Vencida = 2,
        Cancelada = 3
    }

    public class ReservaStock
    {
        [Key]
        public int IdReserva { get; set; }

        public int IdProducto { get; set; }

        public int IdSede { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime FechaExpiracion { get; set; }

        public int Estado { get; set; } = (int)EstadoReservaStock.Activa;

        public int? IdVenta { get; set; }

        public int IdUsuario { get; set; }

        [StringLength(50)]
        public string? Referencia { get; set; }

        // Relaciones
        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;

        [ForeignKey("IdSede")]
        public virtual Sede Sede { get; set; } = null!;

        [ForeignKey("IdVenta")]
        public virtual Venta? Venta { get; set; }

        [ForeignKey("IdUsuario")]
        public virtual Usuario Usuario { get; set; } = null!;
    }
}
