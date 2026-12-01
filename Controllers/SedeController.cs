using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén,Vendedor")]
    public class SedeController : Controller
    {
        private readonly AppData _appData;

        public SedeController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _appData.Sedes
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                consulta = consulta.Where(s =>
                    s.Nombre.Contains(buscar) ||
                    s.Ciudad.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            var sedes = await consulta
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            return View(sedes);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public IActionResult Crear()
        {
            return View(new SedeVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Crear(SedeVM modelo)
        {
            await ValidarSede(modelo);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var sede = new Sede
            {
                Nombre = modelo.Nombre.Trim(),
                Ciudad = modelo.Ciudad.Trim(),
                Direccion = modelo.Direccion?.Trim() ?? string.Empty,
                Telefono = modelo.Telefono?.Trim() ?? string.Empty,
                Activo = modelo.Activo
            };

            try
            {
                _appData.Sedes.Add(sede);
                await _appData.SaveChangesAsync();

                TempData["Mensaje"] =
                    "La sede se registró correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo registrar la sede. Verifique los datos ingresados.");

                return View(modelo);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sede = await _appData.Sedes
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.IdSede == id);

            if (sede == null)
            {
                return NotFound();
            }

            var modelo = new SedeVM
            {
                IdSede = sede.IdSede,
                Nombre = sede.Nombre,
                Ciudad = sede.Ciudad,
                Direccion = sede.Direccion,
                Telefono = sede.Telefono,
                Activo = sede.Activo
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Editar(
            int id, SedeVM modelo)
        {
            if (id != modelo.IdSede)
            {
                return NotFound();
            }

            var sede = await _appData.Sedes.FindAsync(id);

            if (sede == null)
            {
                return NotFound();
            }

            await ValidarSede(modelo, id);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            sede.Nombre = modelo.Nombre.Trim();
            sede.Ciudad = modelo.Ciudad.Trim();
            sede.Direccion =
                modelo.Direccion?.Trim() ?? string.Empty;
            sede.Telefono =
                modelo.Telefono?.Trim() ?? string.Empty;
            sede.Activo = modelo.Activo;

            try
            {
                await _appData.SaveChangesAsync();

                TempData["Mensaje"] =
                    "La sede se actualizó correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo actualizar la sede. Verifique los datos ingresados.");

                return View(modelo);
            }
        }

        private async Task ValidarSede(
            SedeVM modelo, int? idSede = null)
        {
            if (string.IsNullOrWhiteSpace(modelo.Nombre))
            {
                ModelState.AddModelError(
                    nameof(modelo.Nombre),
                    "Ingrese el nombre de la sede.");
            }
            else
            {
                string nombre = modelo.Nombre.Trim();

                bool existeNombre = await _appData.Sedes
                    .AnyAsync(s =>
                        s.Nombre == nombre &&
                        (!idSede.HasValue ||
                         s.IdSede != idSede.Value));

                if (existeNombre)
                {
                    ModelState.AddModelError(
                        nameof(modelo.Nombre),
                        "Ya existe una sede con ese nombre.");
                }
            }

            if (string.IsNullOrWhiteSpace(modelo.Ciudad))
            {
                ModelState.AddModelError(
                    nameof(modelo.Ciudad),
                    "Ingrese la ciudad.");
            }
        }
    }
}