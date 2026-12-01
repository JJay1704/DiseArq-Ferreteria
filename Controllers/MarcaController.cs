
using Ferreteria.Data;
using Ferreteria.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén")]
    public class MarcaController : Controller
    {
        private readonly AppData _appData;

        public MarcaController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var marcas = await _appData.Marcas
                .AsNoTracking()
                .OrderBy(m => m.Nombre)
                .ToListAsync();

            return View(marcas);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            [Bind("Nombre,Descr")] Marca marca)
        {
            if (!ModelState.IsValid)
            {
                return View(marca);
            }

            _appData.Marcas.Add(marca);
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

            var marca = await _appData.Marcas.FindAsync(id.Value);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            [Bind("IdMarca,Nombre,Descr")] Marca marca)
        {
            if (id != marca.IdMarca)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(marca);
            }

            var existe = await _appData.Marcas
                .AnyAsync(m => m.IdMarca == id);

            if (!existe)
            {
                return NotFound();
            }

            _appData.Marcas.Update(marca);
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

            var marca = await _appData.Marcas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdMarca == id);

            if (marca == null)
            {
                return NotFound();
            }

            return View(marca);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var marca = await _appData.Marcas.FindAsync(id);

            if (marca == null)
            {
                return NotFound();
            }

            var tieneProductos = await _appData.Productos
                .AnyAsync(p => p.IdMarca == id);

            if (tieneProductos)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar la marca porque tiene productos asociados.");

                return View(marca);
            }

            try
            {
                _appData.Marcas.Remove(marca);
                await _appData.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar la marca porque tiene registros asociados.");

                return View(marca);
            }
        }
    }
}
