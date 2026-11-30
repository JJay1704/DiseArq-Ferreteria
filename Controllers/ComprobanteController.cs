using Ferreteria.Models;
using Ferreteria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class ComprobanteController : Controller
    {
        private readonly IComprobanteService _comprobanteService;

        public ComprobanteController(IComprobanteService comprobanteService)
        {
            _comprobanteService = comprobanteService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _comprobanteService.ListarAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var comprobante = await _comprobanteService.ObtenerAsync(id);

            return comprobante == null
                ? NotFound()
                : View(comprobante);
        }

        [HttpGet]
        public async Task<IActionResult> PorVenta(int idVenta)
        {
            var comprobante = await _comprobanteService
                .ObtenerPorVentaAsync(idVenta);

            return comprobante == null
                ? NotFound()
                : RedirectToAction(nameof(Detalles), new { id = comprobante.IdComprobante });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reenviar(int id)
        {
            var error = await _comprobanteService.ReenviarAsync(id);

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                TempData["Mensaje"] = "El comprobante fue aceptado.";
            }

            return RedirectToAction(nameof(Detalles), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarRechazado(int id)
        {
            var comprobante = await _comprobanteService.ObtenerAsync(id);
            if (comprobante == null)
            {
                return NotFound();
            }

            var error = await _comprobanteService.EliminarRechazadoAsync(id);
            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Detalles), new { id });
            }

            TempData["Mensaje"] = "Se eliminó el comprobante rechazado. Ya puedes emitir otro desde la venta.";
            return RedirectToAction("Detalles", "Venta", new { id = comprobante.IdVenta });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Emitir(
            int idVenta, TipoComprobanteElectronico tipo)
        {
            var (error, idComprobante) = await _comprobanteService
                .EmitirAsync(idVenta, tipo);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction("Detalles", "Venta", new { id = idVenta });
            }

            return RedirectToAction(nameof(Detalles), new { id = idComprobante });
        }
    }
}
