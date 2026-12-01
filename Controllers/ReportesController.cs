using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class ReportesController : Controller
    {
        private readonly AppData _appData;

        public ReportesController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Ventas(
            DateTime? desde, DateTime? hasta, int? idSede, EstadoVenta? estado)
        {
            var modelo = new ReporteVentasVM
            {
                Desde = desde?.Date,
                Hasta = hasta?.Date,
                IdSede = idSede,
                Estado = estado.HasValue ? (int)estado.Value : null
            };

            await CargarSedesAsync(modelo);
            modelo.Estados = CrearOpcionesEstado<EstadoVenta>(modelo.Estado);

            if (!ValidarFechas(desde, hasta))
            {
                return View(modelo);
            }

            var consulta = _appData.Ventas
                .AsNoTracking()
                .Include(v => v.Cliente)
                .Include(v => v.Sede)
                .AsQueryable();

            AplicarFiltrosFecha(ref consulta, desde, hasta);

            if (idSede.HasValue)
            {
                consulta = consulta.Where(v => v.IdSede == idSede.Value);
            }

            if (estado.HasValue && Enum.IsDefined(estado.Value))
            {
                consulta = consulta.Where(v => v.Estado == (int)estado.Value);
            }

            var ventas = await consulta
                .OrderByDescending(v => v.Fecha)
                .ThenByDescending(v => v.IdVenta)
                .ToListAsync();

            modelo.Filas = ventas.Select(v => new ReporteVentaFilaVM
            {
                IdVenta = v.IdVenta,
                Fecha = v.Fecha,
                Cliente = v.Cliente.Nombres,
                Sede = v.Sede.Nombre,
                Estado = NombreEstado<EstadoVenta>(v.Estado),
                EsPagada = v.Estado == (int)EstadoVenta.Pagada,
                SubTotal = v.SubTotal,
                Impuesto = v.Impuesto,
                Total = v.Total
            }).ToList();

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Compras(
            DateTime? desde, DateTime? hasta, int? idSede,
            int? idProveedor, EstadoOrdenCompra? estado)
        {
            var modelo = new ReporteComprasVM
            {
                Desde = desde?.Date,
                Hasta = hasta?.Date,
                IdSede = idSede,
                IdProveedor = idProveedor,
                Estado = estado.HasValue ? (int)estado.Value : null
            };

            await CargarSedesAsync(modelo);
            modelo.Estados = CrearOpcionesEstado<EstadoOrdenCompra>(modelo.Estado);
            modelo.Proveedores = await _appData.Proveedores
                .AsNoTracking()
                .OrderBy(p => p.RazonSocial)
                .Select(p => new SelectListItem
                {
                    Value = p.IdProveedor.ToString(),
                    Text = p.RazonSocial,
                    Selected = p.IdProveedor == idProveedor
                })
                .ToListAsync();

            if (!ValidarFechas(desde, hasta))
            {
                return View(modelo);
            }

            var consulta = _appData.OrdenesCompra
                .AsNoTracking()
                .Include(o => o.Proveedor)
                .Include(o => o.Sede)
                .AsQueryable();

            AplicarFiltrosFecha(ref consulta, desde, hasta);

            if (idSede.HasValue)
            {
                consulta = consulta.Where(o => o.IdSede == idSede.Value);
            }

            if (idProveedor.HasValue)
            {
                consulta = consulta.Where(o => o.IdProveedor == idProveedor.Value);
            }

            if (estado.HasValue && Enum.IsDefined(estado.Value))
            {
                consulta = consulta.Where(o => o.Estado == (int)estado.Value);
            }

            var ordenes = await consulta
                .OrderByDescending(o => o.Fecha)
                .ThenByDescending(o => o.IdOrdenCompra)
                .ToListAsync();

            modelo.Filas = ordenes.Select(o => new ReporteCompraFilaVM
            {
                IdOrdenCompra = o.IdOrdenCompra,
                Fecha = o.Fecha,
                Proveedor = o.Proveedor.RazonSocial,
                Sede = o.Sede.Nombre,
                Estado = NombreEstado<EstadoOrdenCompra>(o.Estado),
                Total = o.Total
            }).ToList();

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Inventario(
            int? idSede, string? buscar, bool soloAlertas = false)
        {
            var modelo = new ReporteInventarioVM
            {
                IdSede = idSede,
                Buscar = Busqueda.Limpiar(buscar),
                SoloAlertas = soloAlertas
            };

            modelo.Sedes = await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .Select(s => new SelectListItem
                {
                    Value = s.IdSede.ToString(),
                    Text = s.Nombre,
                    Selected = s.IdSede == idSede
                })
                .ToListAsync();

            var productosConsulta = _appData.Productos
                .AsNoTracking()
                .Where(p => p.Estado == 1);

            if (!string.IsNullOrWhiteSpace(modelo.Buscar))
            {
                productosConsulta = productosConsulta.Where(p =>
                    p.Codigo.Contains(modelo.Buscar) ||
                    p.Nombre.Contains(modelo.Buscar));
            }

            var productos = await productosConsulta
                .OrderBy(p => p.Nombre)
                .Select(p => new
                {
                    p.IdProducto,
                    p.Codigo,
                    p.Nombre,
                    p.Unidad,
                    p.StockMinimo
                })
                .ToListAsync();

            var sedesConsulta = _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo);

            if (idSede.HasValue)
            {
                sedesConsulta = sedesConsulta.Where(s => s.IdSede == idSede.Value);
            }

            var sedes = await sedesConsulta
                .OrderBy(s => s.Nombre)
                .Select(s => new { s.IdSede, s.Nombre })
                .ToListAsync();

            var idProductos = productos.Select(p => p.IdProducto).ToList();
            var idSedes = sedes.Select(s => s.IdSede).ToList();

            var inventarios = await _appData.Inventarios
                .AsNoTracking()
                .Where(i => idProductos.Contains(i.IdProducto) &&
                            idSedes.Contains(i.IdSede))
                .ToListAsync();

            var porProductoSede = inventarios.ToDictionary(
                i => (i.IdProducto, i.IdSede));

            foreach (var producto in productos)
            {
                foreach (var sede in sedes)
                {
                    porProductoSede.TryGetValue(
                        (producto.IdProducto, sede.IdSede), out var inventario);

                    var fila = new ReporteInventarioFilaVM
                    {
                        Codigo = producto.Codigo,
                        Producto = producto.Nombre,
                        Unidad = producto.Unidad,
                        Sede = sede.Nombre,
                        StockActual = inventario?.StockActual ?? 0m,
                        StockReservado = inventario?.StockReservado ?? 0m,
                        StockMinimo = producto.StockMinimo,
                        Actualizado = inventario?.FechaActualizacion
                    };

                    if (!soloAlertas || fila.TieneAlerta)
                    {
                        modelo.Filas.Add(fila);
                    }
                }
            }

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Traslados(
            DateTime? desde, DateTime? hasta, int? idSede, EstadoTraslado? estado)
        {
            var modelo = new ReporteTrasladosVM
            {
                Desde = desde?.Date,
                Hasta = hasta?.Date,
                IdSede = idSede,
                Estado = estado.HasValue ? (int)estado.Value : null
            };

            await CargarSedesAsync(modelo);
            modelo.Estados = CrearOpcionesEstado<EstadoTraslado>(modelo.Estado);

            if (!ValidarFechas(desde, hasta))
            {
                return View(modelo);
            }

            var consulta = _appData.Traslados
                .AsNoTracking()
                .Include(t => t.SedeOrigen)
                .Include(t => t.SedeDestino)
                .Include(t => t.Detalles)
                .AsQueryable();

            AplicarFiltrosFecha(ref consulta, desde, hasta);

            if (idSede.HasValue)
            {
                consulta = consulta.Where(t =>
                    t.IdSedeOrigen == idSede.Value ||
                    t.IdSedeDestino == idSede.Value);
            }

            if (estado.HasValue && Enum.IsDefined(estado.Value))
            {
                consulta = consulta.Where(t => t.Estado == (int)estado.Value);
            }

            var traslados = await consulta
                .OrderByDescending(t => t.Fecha)
                .ThenByDescending(t => t.IdTraslado)
                .ToListAsync();

            modelo.Filas = traslados.Select(t => new ReporteTrasladoFilaVM
            {
                IdTraslado = t.IdTraslado,
                Fecha = t.Fecha,
                SedeOrigen = t.SedeOrigen.Nombre,
                SedeDestino = t.SedeDestino.Nombre,
                Estado = NombreEstado<EstadoTraslado>(t.Estado),
                CantidadLineas = t.Detalles.Count,
                CantidadProductos = t.Detalles.Sum(d => d.Cantidad)
            }).ToList();

            return View(modelo);
        }

        private async Task CargarSedesAsync(ReporteFechasVM modelo)
        {
            modelo.Sedes = await _appData.Sedes
                .AsNoTracking()
                .Where(s => s.Activo)
                .OrderBy(s => s.Nombre)
                .Select(s => new SelectListItem
                {
                    Value = s.IdSede.ToString(),
                    Text = s.Nombre,
                    Selected = s.IdSede == modelo.IdSede
                })
                .ToListAsync();
        }

        private bool ValidarFechas(DateTime? desde, DateTime? hasta)
        {
            if (desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
            {
                ModelState.AddModelError(string.Empty,
                    "La fecha inicial no puede ser posterior a la fecha final.");
                return false;
            }

            return true;
        }

        private static void AplicarFiltrosFecha<TEntity>(
            ref IQueryable<TEntity> consulta,
            DateTime? desde,
            DateTime? hasta) where TEntity : class
        {
            if (desde.HasValue)
            {
                var fechaDesde = desde.Value.Date;
                consulta = consulta.Where(entity => EF.Property<DateTime>(entity, "Fecha") >= fechaDesde);
            }

            if (hasta.HasValue)
            {
                var hastaExclusivo = hasta.Value.Date.AddDays(1);
                consulta = consulta.Where(entity => EF.Property<DateTime>(entity, "Fecha") < hastaExclusivo);
            }
        }

        private static List<SelectListItem> CrearOpcionesEstado<TEnum>(int? seleccionado)
            where TEnum : struct, Enum
        {
            return Enum.GetValues<TEnum>()
                .Select(estado => new SelectListItem
                {
                    Value = Convert.ToInt32(estado).ToString(),
                    Text = estado.ToString(),
                    Selected = Convert.ToInt32(estado) == seleccionado
                })
                .ToList();
        }

        private static string NombreEstado<TEnum>(int estado)
            where TEnum : struct, Enum
        {
            return Enum.IsDefined(typeof(TEnum), estado)
                ? Enum.GetName(typeof(TEnum), estado) ?? estado.ToString()
                : estado.ToString();
        }
    }
}
