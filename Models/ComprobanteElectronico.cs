using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ferreteria.Models
{
    public enum TipoComprobanteElectronico
    {
        Boleta = 1,
        Factura = 2
    }

    public enum EstadoComprobanteElectronico
    {
        Aceptado = 1,
        Rechazado = 2
    }

    public class ComprobanteElectronico
    {
        [Key]
        public int IdComprobante { get; set; }

        public int IdVenta { get; set; }

        public TipoComprobanteElectronico Tipo { get; set; }

        [Required]
        [StringLength(4)]
        public string Serie { get; set; } = string.Empty;

        public int Correlativo { get; set; }

        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public EstadoComprobanteElectronico Estado { get; set; }

        [Required]
        [StringLength(200)]
        public string ClienteNombre { get; set; } = string.Empty;

        [Required]
        [StringLength(5)]
        public string TipoDocumentoCliente { get; set; } = string.Empty;

        [Required]
        [StringLength(12)]
        public string NumeroDocumentoCliente { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Impuesto { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(300)]
        public string Respuesta { get; set; } = string.Empty;

        [ForeignKey(nameof(IdVenta))]
        public virtual Venta Venta { get; set; } = null!;

        public virtual ICollection<DetalleComprobanteElectronico> Detalles { get; set; }
            = new List<DetalleComprobanteElectronico>();

        [NotMapped]
        public string NumeroCompleto => $"{Serie}-{Correlativo:00000000}";
    }

    public class DetalleComprobanteElectronico
    {
        [Key]
        public int IdDetalleComprobante { get; set; }

        public int IdComprobante { get; set; }

        [Required]
        [StringLength(50)]
        public string CodigoProducto { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Descuento { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Importe { get; set; }

        [ForeignKey(nameof(IdComprobante))]
        public virtual ComprobanteElectronico Comprobante { get; set; } = null!;
    }
}
