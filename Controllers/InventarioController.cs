using System.Security.Claims;
using Ferreteria.Services;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class InventarioController : Controller
    {
        private readonly IInventarioService _inventarioService;

        public InventarioController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? buscar,
            int? idSede,
            bool soloAlertas = false)
        {
            ViewBag.Buscar = buscar;
            ViewBag.IdSede = idSede;
            ViewBag.SoloAlertas = soloAlertas;

            await CargarSedes(idSede);

            var stock = await _inventarioService
                .ListarStockAsync(buscar, idSede, soloAlertas);

            return View(stock);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(
            int idProducto, int idSede)
        {
            var stock = await _inventarioService
                .ObtenerStockAsync(idProducto, idSede);

            if (stock == null)
            {
                return NotFound();
            }

            ViewBag.Movimientos = await _inventarioService
                .ListarMovimientosAsync(idProducto, idSede);

            return View(stock);
        }

        [HttpGet]
        public async Task<IActionResult> Movimientos(
            int? idProducto,
            int? idSede,
            DateTime? desde,
            DateTime? hasta)
        {
            DateTime? hastaExclusivo = hasta.HasValue
                ? hasta.Value.Date.AddDays(1)
                : null;

            var movimientos = await _inventarioService
                .ListarMovimientosAsync(
                    idProducto,
                    idSede,
                    desde,
                    hastaExclusivo);

            ViewBag.IdProducto = idProducto;
            ViewBag.IdSede = idSede;
            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            await CargarProductos(idProducto);
            await CargarSedes(idSede);

            return View(movimientos);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Registrar(
            int? idProducto = null, int? idSede = null)
        {
            var modelo = new MovimientoStockVM
            {
                IdProducto = idProducto ?? 0,
                IdSede = idSede ?? 0
            };

            await CargarListas(modelo.IdProducto, modelo.IdSede);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Registrar(
            MovimientoStockVM modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarListas(modelo.IdProducto, modelo.IdSede);
                return View(modelo);
            }

            var claimId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimId, out int idUsuario))
            {
                return Forbid();
            }

            var error = await _inventarioService
                .RegistrarMovimientoAsync(modelo, idUsuario);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                await CargarListas(modelo.IdProducto, modelo.IdSede);

                return View(modelo);
            }

            TempData["Mensaje"] =
                "Movimiento de stock registrado correctamente.";

            return RedirectToAction(nameof(Movimientos), new
            {
                idProducto = modelo.IdProducto,
                idSede = modelo.IdSede
            });
        }

        private async Task CargarListas(
            int? idProducto = null, int? idSede = null)
        {
            await CargarProductos(idProducto);
            await CargarSedes(idSede);

            ViewBag.TiposMovimiento = new SelectList(
                Enum.GetValues<Ferreteria.Models.TipoMovimientoStock>()
                    .Select(t => new
                    {
                        Value = (int)t,
                        Text = t.ToString()
                    }),
                "Value",
                "Text");
        }

        private async Task CargarProductos(int? seleccionado = null)
        {
            var productos = await _inventarioService
                .ListarProductosAsync();

            ViewBag.Productos = new SelectList(
                productos.Select(p => new
                {
                    p.IdProducto,
                    Nombre = $"{p.Codigo} - {p.Nombre}"
                }),
                "IdProducto",
                "Nombre",
                seleccionado);
        }

        private async Task CargarSedes(int? seleccionada = null)
        {
            var sedes = await _inventarioService.ListarSedesAsync();

            ViewBag.Sedes = new SelectList(
                sedes,
                "IdSede",
                "Nombre",
                seleccionada);
        }
    }
}
