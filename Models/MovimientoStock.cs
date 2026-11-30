using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public enum TipoMovimientoStock
    {
        Ingreso = 1,
        Salida = 2,
        Reserva = 3,
        Liberacion = 4,
        TrasladoSalida = 5,
        TrasladoEntrada = 6
    }

    public class MovimientoStock
    {
        [Key]
        public int IdMovimientoStock { get; set; }

        public int IdProducto { get; set; }

        public int IdSede { get; set; }

        public int Tipo { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockAnterior { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal StockPosterior { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public int? IdUsuario { get; set; }

        [StringLength(50)]
        public string? Referencia { get; set; }

        [StringLength(200)]
        public string? Observacion { get; set; }

        // Relaciones
        [ForeignKey("IdProducto")]
        public virtual Producto Producto { get; set; } = null!;

        [ForeignKey("IdSede")]
        public virtual Sede Sede { get; set; } = null!;

        [ForeignKey("IdUsuario")]
        public virtual Usuario? Usuario { get; set; }
    }
}
