using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ferreteria.ViewModels
{
    public class ReporteFechasVM
    {
        public DateTime? Desde { get; set; }
        public DateTime? Hasta { get; set; }
        public int? IdSede { get; set; }
        public int? Estado { get; set; }
        public List<SelectListItem> Sedes { get; set; } = new();
        public List<SelectListItem> Estados { get; set; } = new();
    }

    public sealed class ReporteVentasVM : ReporteFechasVM
    {
        public List<ReporteVentaFilaVM> Filas { get; set; } = new();
        public decimal TotalVendido => Filas
            .Where(v => v.EsPagada)
            .Sum(v => v.Total);
    }

    public sealed class ReporteVentaFilaVM
    {
        public int IdVenta { get; set; }
        public DateTime Fecha { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public bool EsPagada { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }
    }

    public sealed class ReporteComprasVM : ReporteFechasVM
    {
        public int? IdProveedor { get; set; }
        public List<SelectListItem> Proveedores { get; set; } = new();
        public List<ReporteCompraFilaVM> Filas { get; set; } = new();
        public decimal TotalComprado => Filas.Sum(c => c.Total);
    }

    public sealed class ReporteCompraFilaVM
    {
        public int IdOrdenCompra { get; set; }
        public DateTime Fecha { get; set; }
        public string Proveedor { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public sealed class ReporteInventarioVM
    {
        public int? IdSede { get; set; }
        public string? Buscar { get; set; }
        public bool SoloAlertas { get; set; }
        public List<SelectListItem> Sedes { get; set; } = new();
        public List<ReporteInventarioFilaVM> Filas { get; set; } = new();
        public decimal StockFisicoTotal => Filas.Sum(i => i.StockActual);
        public decimal StockDisponibleTotal => Filas.Sum(i => i.StockDisponible);
        public int CantidadAlertas => Filas.Count(i => i.TieneAlerta);
    }

    public sealed class ReporteInventarioFilaVM
    {
        public string Codigo { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public string Unidad { get; set; } = string.Empty;
        public string Sede { get; set; } = string.Empty;
        public decimal StockActual { get; set; }
        public decimal StockReservado { get; set; }
        public decimal StockMinimo { get; set; }
        public DateTime? Actualizado { get; set; }
        public decimal StockDisponible => StockActual - StockReservado;
        public bool TieneAlerta => StockDisponible <= StockMinimo;
    }

    public sealed class ReporteTrasladosVM : ReporteFechasVM
    {
        public List<ReporteTrasladoFilaVM> Filas { get; set; } = new();
        public decimal CantidadTrasladada => Filas
            .Where(t => t.Estado == "Confirmado")
            .Sum(t => t.CantidadProductos);
    }

    public sealed class ReporteTrasladoFilaVM
    {
        public int IdTraslado { get; set; }
        public DateTime Fecha { get; set; }
        public string SedeOrigen { get; set; } = string.Empty;
        public string SedeDestino { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int CantidadLineas { get; set; }
        public decimal CantidadProductos { get; set; }
    }
}
