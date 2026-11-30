using System.Security.Claims;
using Ferreteria.Services;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class VentaController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IComprobanteService _comprobanteService;

        public VentaController(
            IVentaService ventaService,
            IComprobanteService comprobanteService)
        {
            _ventaService = ventaService;
            _comprobanteService = comprobanteService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int? idSede,
            EstadoVenta? estado,
            DateTime? desde,
            DateTime? hasta)
        {
            DateTime? hastaExclusivo = hasta.HasValue
                ? hasta.Value.Date.AddDays(1)
                : null;

            var ventas = await _ventaService.ListarVentasAsync(
                idSede, estado, desde, hastaExclusivo);

            ViewBag.IdSede = idSede;
            ViewBag.Estado = estado;
            ViewBag.Desde = desde?.ToString("yyyy-MM-dd");
            ViewBag.Hasta = hasta?.ToString("yyyy-MM-dd");

            await CargarFiltros(idSede, estado);

            return View(ventas);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var venta = await _ventaService.ObtenerVentaAsync(id);

            if (venta == null)
            {
                return NotFound();
            }

            var comprobante = await _comprobanteService
                .ObtenerPorVentaAsync(id);

            if (comprobante != null)
            {
                venta.IdComprobante = comprobante.IdComprobante;
                venta.NumeroComprobante = $"{comprobante.Tipo} {comprobante.NumeroCompleto}";
                venta.TipoComprobante = comprobante.Tipo.ToString();
                venta.EstadoComprobante = comprobante.Estado.ToString();
            }

            return View(venta);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new VentaVM();

            await CargarListas(modelo);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(VentaVM modelo)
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

            var (error, id) = await _ventaService
                .CrearPedidoAsync(modelo, idUsuario);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);

                await CargarListas(modelo);

                return View(modelo);
            }

            TempData["Mensaje"] =
                "Pedido registrado. El stock quedó reservado por 24 horas.";

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(int id)
        {
            if (!TryObtenerUsuario(out int idUsuario))
            {
                return Forbid();
            }

            var error = await _ventaService
                .ConfirmarVentaAsync(id, idUsuario);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] =
                    "Venta confirmada. La reserva se consumió y el stock se descontó.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            if (!TryObtenerUsuario(out int idUsuario))
            {
                return Forbid();
            }

            var error = await _ventaService.AnularVentaAsync(id, idUsuario);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] =
                    "Venta anulada. El stock reservado fue liberado.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Reservas(
            bool soloActivas = true, bool soloVencidas = false)
        {
            ViewBag.SoloActivas = soloActivas;
            ViewBag.SoloVencidas = soloVencidas;

            var reservas = await _ventaService
                .ListarReservasAsync(soloActivas, soloVencidas);

            return View(reservas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LiberarVencidas()
        {
            if (!TryObtenerUsuario(out int idUsuario))
            {
                return Forbid();
            }

            var (error, cantidad) = await _ventaService
                .LiberarReservasVencidasAsync(idUsuario);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] = cantidad == 0
                    ? "No hay reservas vencidas pendientes de liberar."
                    : $"Se liberaron {cantidad} reserva(s) vencida(s).";
            }

            return RedirectToAction(nameof(Reservas));
        }

        private bool TryObtenerUsuario(out int idUsuario)
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return int.TryParse(claimId, out idUsuario);
        }

        private async Task CargarFiltros(int? idSede, EstadoVenta? estado)
        {
            ViewBag.Sedes = new SelectList(
                await _ventaService.ListarSedesAsync(),
                "IdSede", "Nombre", idSede);

            ViewBag.Estados = new SelectList(
                Enum.GetValues<EstadoVenta>()
                    .Select(e => new
                    {
                        Id = (int)e,
                        Nombre = e.ToString()
                    }),
                "Id", "Nombre", estado);
        }

        private async Task CargarListas(VentaVM modelo)
        {
            var clientes = await _ventaService.ListarClientesAsync();
            ViewBag.Clientes = new SelectList(
                clientes.Select(cliente => new
                {
                    cliente.IdCliente,
                    Etiqueta = $"{cliente.Nombres} {cliente.ApePat} {cliente.ApeMat}".Trim()
                        + $" — {cliente.TipoDoc} {cliente.NumDoc}"
                }),
                "IdCliente", "Etiqueta", modelo.IdCliente);

            ViewBag.Empleados = new SelectList(
                await _ventaService.ListarEmpleadosAsync(),
                "IdEmpleado", "Nombres", modelo.IdEmpleado);

            ViewBag.MetodosPago = new SelectList(
                await _ventaService.ListarMetodosPagoAsync(),
                "IdMetPago", "Nombre", modelo.IdMetodoPago);

            ViewBag.Sedes = new SelectList(
                await _ventaService.ListarSedesAsync(),
                "IdSede", "Nombre", modelo.IdSede);

            ViewBag.Productos = await _ventaService.ListarProductosAsync();
        }
    }
}
