
using Ferreteria.Data;
using Ferreteria.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class TipoClienteController : Controller
    {
        private readonly AppData _appData;

        public TipoClienteController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tiposCliente = await _appData.TipoClientes
                .AsNoTracking()
                .OrderBy(tc => tc.Tipo)
                .ToListAsync();

            return View(tiposCliente);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            [Bind("Tipo,Descr")] TipoCliente tipoCliente)
        {
            if (!ModelState.IsValid)
            {
                return View(tipoCliente);
            }

            _appData.TipoClientes.Add(tipoCliente);
            await _appData.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoCliente = await _appData.TipoClientes
                .FindAsync(id.Value);

            if (tipoCliente == null)
            {
                return NotFound();
            }

            return View(tipoCliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            [Bind("IdTpeCliente,Tipo,Descr")] TipoCliente tipoCliente)
        {
            if (id != tipoCliente.IdTpeCliente)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(tipoCliente);
            }

            var existe = await _appData.TipoClientes
                .AnyAsync(tc => tc.IdTpeCliente == id);

            if (!existe)
            {
                return NotFound();
            }

            _appData.TipoClientes.Update(tipoCliente);
            await _appData.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoCliente = await _appData.TipoClientes
                .AsNoTracking()
                .FirstOrDefaultAsync(tc => tc.IdTpeCliente == id);

            if (tipoCliente == null)
            {
                return NotFound();
            }

            return View(tipoCliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var tipoCliente = await _appData.TipoClientes
                .FindAsync(id);

            if (tipoCliente == null)
            {
                return NotFound();
            }

            var tieneClientes = await _appData.Clientes
                .AnyAsync(c => c.TpeCliente == id);

            if (tieneClientes)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el tipo de cliente porque tiene clientes asociados.");

                return View(tipoCliente);
            }

            try
            {
                _appData.TipoClientes.Remove(tipoCliente);
                await _appData.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el tipo de cliente porque tiene registros asociados.");

                return View(tipoCliente);
            }
        }
    }
}
