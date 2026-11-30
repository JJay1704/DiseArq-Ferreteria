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
    public class RequerimientoController : Controller
    {
        private readonly ICompraService _compraService;
        private readonly StateMachine<EstadoRequerimiento> _estados;

        public RequerimientoController(
            ICompraService compraService,
            StateMachine<EstadoRequerimiento> estados)
        {
            _compraService = compraService;
            _estados = estados;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? idSede,
            EstadoRequerimiento? estado,
            DateTime? desde,
            DateTime? hasta)
        {
            DateTime? hastaExclusivo = hasta.HasValue
                ? hasta.Value.Date.AddDays(1)
                : null;

            var requerimientos = await _compraService
                .ListarRequerimientosAsync(
                    idSede, estado, desde, hastaExclusivo);

            ViewBag.IdSede = idSede;
            ViewBag.Estado = estado;
            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            ViewBag.Sedes = new SelectList(
                await _compraService.ListarSedesAsync(),
                "IdSede", "Nombre", idSede);

            ViewBag.EstadosFiltro = new SelectList(
                Enum.GetValues<EstadoRequerimiento>()
                    .Select(e => new
                    {
                        Id = (int)e,
                        Nombre = e.ToString()
                    }),
                "Id", "Nombre", estado);

            return View(requerimientos);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var requerimiento = await _compraService
                .ObtenerRequerimientoAsync(id);

            if (requerimiento == null)
            {
                return NotFound();
            }

            return View(requerimiento);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear()
        {
            var modelo = new RequerimientoVM();

            await CargarListas();

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear(RequerimientoVM modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarListas();
                return View(modelo);
            }

            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuario))
            {
                return Forbid();
            }

            var (error, id) = await _compraService
                .CrearRequerimientoAsync(modelo, idUsuario);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                await CargarListas();

                return View(modelo);
            }

            TempData["Mensaje"] =
                "Requerimiento de compra registrado correctamente.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var requerimiento = await _compraService
                .ObtenerRequerimientoAsync(id);

            if (requerimiento == null)
            {
                return NotFound();
            }

            ViewBag.Estados = _estados.ToSelectList(
                (EstadoRequerimiento)requerimiento.Estado);

            return View(requerimiento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> CambiarEstado(
            int id, EstadoRequerimiento nuevoEstado)
        {
            var error = await _compraService
                .CambiarEstadoRequerimientoAsync(id, nuevoEstado);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Detalles), new { id });
            }

            TempData["Mensaje"] = "Estado del requerimiento actualizado.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        private async Task CargarListas()
        {
            ViewBag.Sedes = new SelectList(
                await _compraService.ListarSedesAsync(),
                "IdSede", "Nombre");

            ViewBag.Productos = new SelectList(
                await _compraService.ListarProductosAsync(),
                "IdProducto", "Nombre");
        }
    }
}
