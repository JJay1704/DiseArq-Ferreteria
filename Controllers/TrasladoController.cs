using System.Security.Claims;
using Ferreteria.Services;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class TrasladoController : Controller
    {
        private readonly ITrasladoService _trasladoService;

        public TrasladoController(ITrasladoService trasladoService)
        {
            _trasladoService = trasladoService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? idSedeOrigen,
            int? idSedeDestino,
            EstadoTraslado? estado,
            DateTime? desde,
            DateTime? hasta)
        {
            DateTime? hastaExclusivo = hasta.HasValue
                ? hasta.Value.Date.AddDays(1)
                : null;

            var traslados = await _trasladoService.ListarTrasladosAsync(
                idSedeOrigen, idSedeDestino, estado, desde, hastaExclusivo);

            ViewBag.IdSedeOrigen = idSedeOrigen;
            ViewBag.IdSedeDestino = idSedeDestino;
            ViewBag.Estado = estado;
            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            await CargarListas(estado);

            return View(traslados);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var traslado = await _trasladoService.ObtenerTrasladoAsync(id);

            if (traslado == null)
            {
                return NotFound();
            }

            return View(traslado);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new TrasladoVM();

            await CargarListas();

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear(TrasladoVM modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarListas();
                return View(modelo);
            }

            if (!TryObtenerUsuario(out int idUsuario))
            {
                return Forbid();
            }

            var (error, id) = await _trasladoService
                .CrearTrasladoAsync(modelo, idUsuario);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                await CargarListas();

                return View(modelo);
            }

            TempData["Mensaje"] =
                "Traslado registrado en estado Pendiente.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Autorizar(int id)
        {
            var error = await _trasladoService.AutorizarTrasladoAsync(id);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] =
                    "Traslado autorizado. Ya puede confirmarse.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Confirmar(int id)
        {
            if (!TryObtenerUsuario(out int idUsuario))
            {
                return Forbid();
            }

            var error = await _trasladoService
                .ConfirmarTrasladoAsync(id, idUsuario);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] =
                    "Traslado confirmado. Ambas sedes fueron actualizadas.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Anular(int id)
        {
            var error = await _trasladoService.AnularTrasladoAsync(id);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] = "Traslado anulado.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        private bool TryObtenerUsuario(out int idUsuario)
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(claimId, out idUsuario);
        }

        private async Task CargarListas(EstadoTraslado? estado = null)
        {
            var sedes = await _trasladoService.ListarSedesAsync();

            ViewBag.Sedes = new SelectList(
                sedes, "IdSede", "Nombre");

            ViewBag.Productos = new SelectList(
                (await _trasladoService.ListarProductosAsync())
                    .Select(p => new
                    {
                        p.IdProducto,
                        Nombre = $"{p.Codigo} - {p.Nombre}"
                    }),
                "IdProducto", "Nombre");

            ViewBag.EstadosFiltro = new SelectList(
                Enum.GetValues<EstadoTraslado>()
                    .Select(e => new
                    {
                        Id = (int)e,
                        Nombre = e.ToString()
                    }),
                "Id", "Nombre", estado);
        }
    }
}
