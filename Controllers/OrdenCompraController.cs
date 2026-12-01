using System.Security.Claims;
using Ferreteria.Services;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StateMachine.Core;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class OrdenCompraController : Controller
    {
        private readonly ICompraService _compraService;
        private readonly StateMachine<EstadoOrdenCompra> _estados;

        public OrdenCompraController(
            ICompraService compraService,
            StateMachine<EstadoOrdenCompra> estados)
        {
            _compraService = compraService;
            _estados = estados;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? idProveedor,
            int? idSede,
            EstadoOrdenCompra? estado,
            DateTime? desde,
            DateTime? hasta)
        {
            DateTime? hastaExclusivo = hasta.HasValue
                ? hasta.Value.Date.AddDays(1)
                : null;

            var ordenes = await _compraService.ListarOrdenesAsync(
                idProveedor, idSede, estado, desde, hastaExclusivo);

            ViewBag.IdProveedor = idProveedor;
            ViewBag.IdSede = idSede;
            ViewBag.Estado = estado;
            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            ViewBag.Proveedores = new SelectList(
                await _compraService.ListarProveedoresAsync(soloActivos: true),
                "IdProveedor", "RazonSocial", idProveedor);

            ViewBag.Sedes = new SelectList(
                await _compraService.ListarSedesAsync(),
                "IdSede", "Nombre", idSede);

            ViewBag.EstadosFiltro = new SelectList(
                Enum.GetValues<EstadoOrdenCompra>()
                    .Select(e => new
                    {
                        Id = (int)e,
                        Nombre = e.ToString()
                    }),
                "Id", "Nombre", estado);

            return View(ordenes);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var orden = await _compraService.ObtenerOrdenAsync(id);

            if (orden == null)
            {
                return NotFound();
            }

            return View(orden);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear(int? idRequerimiento = null)
        {
            var modelo = new OrdenCompraVM
            {
                IdRequerimiento = idRequerimiento
            };

            await CargarListas(modelo);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear(OrdenCompraVM modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarListas(modelo);
                return View(modelo);
            }

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuario))
            {
                return Forbid();
            }

            var (error, id) = await _compraService
                .CrearOrdenAsync(modelo, idUsuario);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                await CargarListas(modelo);

                return View(modelo);
            }

            TempData["Mensaje"] = "Orden de compra registrada correctamente.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var orden = await _compraService.ObtenerOrdenAsync(id);

            if (orden == null)
            {
                return NotFound();
            }

            ViewBag.Estados = _estados.ToSelectList(
                (EstadoOrdenCompra)orden.Estado);

            return View(orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> CambiarEstado(
            int id, EstadoOrdenCompra nuevoEstado)
        {
            var error = await _compraService
                .CambiarEstadoOrdenAsync(id, nuevoEstado);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Detalles), new { id });
            }

            TempData["Mensaje"] = "Estado de la orden actualizado.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Recibir(int id)
        {
            var orden = await _compraService.ObtenerOrdenAsync(id);

            if (orden == null)
            {
                return NotFound();
            }

            if (orden.Estado != (int)EstadoOrdenCompra.EnCamino)
            {
                TempData["Error"] =
                    "La orden debe estar EnCamino para poder recibirla.";

                return RedirectToAction(nameof(Detalles), new { id });
            }

            var recepcion = await _compraService.ObtenerRecepcionAsync(id);

            if (recepcion == null)
            {
                return NotFound();
            }

            return View(recepcion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Recibir(RecepcionVM modelo)
        {
            modelo.Detalles ??= new();

            if (!ModelState.IsValid)
            {
                var datosBase = await _compraService.ObtenerRecepcionAsync(modelo.IdOrdenCompra);
                if (datosBase != null)
                {
                    modelo.ProveedorNombre ??= datosBase.ProveedorNombre;
                    modelo.SedeNombre ??= datosBase.SedeNombre;
                    if (modelo.Detalles.Count == 0)
                    {
                        modelo.Detalles = datosBase.Detalles;
                    }
                    else
                    {
                        foreach (var det in modelo.Detalles)
                        {
                            if (string.IsNullOrEmpty(det.ProductoNombre))
                            {
                                det.ProductoNombre = datosBase.Detalles
                                    .FirstOrDefault(d => d.IdDetalleOrden == det.IdDetalleOrden)
                                    ?.ProductoNombre;
                            }
                        }
                    }
                }
                return View(modelo);
            }

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuario))
            {
                return Forbid();
            }

            var error = await _compraService
                .RegistrarRecepcionAsync(modelo, idUsuario);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Detalles),
                    new { id = modelo.IdOrdenCompra });
            }

            TempData["Mensaje"] =
                "Recepción registrada. El stock fue actualizado.";

            return RedirectToAction(nameof(Detalles),
                new { id = modelo.IdOrdenCompra });
        }

        private async Task CargarListas(OrdenCompraVM modelo)
        {
            ViewBag.Productos = new SelectList(
                await _compraService.ListarProductosAsync(),
                "IdProducto", "Nombre");

            ViewBag.Sedes = new SelectList(
                await _compraService.ListarSedesAsync(),
                "IdSede", "Nombre", modelo.IdSede);

            ViewBag.Proveedores = new SelectList(
                await _compraService.ListarProveedoresAsync(soloActivos: true),
                "IdProveedor", "RazonSocial", modelo.IdProveedor);

            ViewBag.Requerimientos = new SelectList(
                await _compraService.ListarRequerimientosPendientesAsync(),
                "IdRequerimiento", "IdRequerimiento", modelo.IdRequerimiento);
        }
    }
}
