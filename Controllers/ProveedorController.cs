using Ferreteria.Services;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class ProveedorController : Controller
    {
        private readonly ICompraService _compraService;

        public ProveedorController(ICompraService compraService)
        {
            _compraService = compraService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? buscar, bool soloActivos = false)
        {
            ViewBag.Buscar = buscar;
            ViewBag.SoloActivos = soloActivos;

            var proveedores = await _compraService
                .ListarProveedoresAsync(buscar, soloActivos);

            return View(proveedores);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public IActionResult Crear()
        {
            return View(new ProveedorVM { Activo = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Crear(ProveedorVM modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var error = await _compraService.GuardarProveedorAsync(modelo);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Proveedor registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Editar(int id)
        {
            var proveedor = await _compraService.ObtenerProveedorAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Editar(int id, ProveedorVM modelo)
        {
            if (id != modelo.IdProveedor)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var error = await _compraService.GuardarProveedorAsync(modelo);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(modelo);
            }

            TempData["Mensaje"] = "Proveedor actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var proveedor = await _compraService.ObtenerProveedorAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Eliminar")]
        [Authorize(Roles = "Administrador,Responsable de almacén")]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            var error = await _compraService.DesactivarProveedorAsync(id);

            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Index));
            }

            TempData["Mensaje"] = "Proveedor desactivado correctamente.";

            return RedirectToAction(nameof(Index));
        }
    }
}
