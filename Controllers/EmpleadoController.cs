
using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class EmpleadoController : Controller
    {
        private readonly AppData _appData;

        public EmpleadoController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _appData.Empleados
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                if (buscar.All(char.IsDigit))
                {
                    consulta = consulta.Where(e =>
                        e.NumDoc == buscar);
                }
                else
                {
                    consulta = consulta.Where(e =>
                        e.NumDoc == buscar ||
                        e.Nombres.Contains(buscar) ||
                        e.ApePat.Contains(buscar) ||
                        e.ApeMat.Contains(buscar));
                }
            }

            ViewBag.Buscar = buscar;

            var empleados = await consulta
                .OrderBy(e => e.Nombres)
                .ToListAsync();

            return View(empleados);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new EmpleadoVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(EmpleadoVM modelo)
        {
            await ValidarEmpleado(modelo);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var empleado = new Empleado
            {
                Nombres = modelo.Nombres.Trim(),
                ApePat = modelo.ApePat.Trim(),
                ApeMat = modelo.ApeMat?.Trim() ?? string.Empty,
                TipoDoc = modelo.TipoDoc,
                NumDoc = modelo.NumDoc.Trim()
            };

            _appData.Empleados.Add(empleado);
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

            var empleado = await _appData.Empleados
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound();
            }

            var modelo = new EmpleadoVM
            {
                IdEmpleado = empleado.IdEmpleado,
                Nombres = empleado.Nombres,
                ApePat = empleado.ApePat,
                ApeMat = empleado.ApeMat,
                TipoDoc = empleado.TipoDoc,
                NumDoc = empleado.NumDoc
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, EmpleadoVM modelo)
        {
            if (id != modelo.IdEmpleado)
            {
                return NotFound();
            }

            var empleado = await _appData.Empleados
                .FindAsync(id);

            if (empleado == null)
            {
                return NotFound();
            }

            await ValidarEmpleado(modelo, id);

            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            empleado.Nombres = modelo.Nombres.Trim();
            empleado.ApePat = modelo.ApePat.Trim();
            empleado.ApeMat = modelo.ApeMat?.Trim()
                ?? string.Empty;
            empleado.TipoDoc = modelo.TipoDoc;
            empleado.NumDoc = modelo.NumDoc.Trim();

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

            var empleado = await _appData.Empleados
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound();
            }

            return View(empleado);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var empleado = await _appData.Empleados
                .FindAsync(id);

            if (empleado == null)
            {
                return NotFound();
            }

            var tieneUsuario = await _appData.Usuarios
                .AnyAsync(u => u.IdEmpleado == id);

            if (tieneUsuario)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el empleado porque tiene una cuenta de usuario asociada.");

                return View(empleado);
            }

            var tieneVentas = await _appData.Ventas
                .AnyAsync(v => v.IdEmpleado == id);

            if (tieneVentas)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el empleado porque tiene ventas asociadas.");

                return View(empleado);
            }

            _appData.Empleados.Remove(empleado);

            try
            {
                await _appData.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo eliminar el empleado. Verifique que no tenga registros asociados.");

                return View(empleado);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task ValidarEmpleado(
            EmpleadoVM modelo, int? id = null)
        {
            if (modelo.TipoDoc != "DNI" &&
                modelo.TipoDoc != "CE")
            {
                ModelState.AddModelError(
                    nameof(modelo.TipoDoc),
                    "Seleccione DNI o CE.");
            }

            var documento = modelo.NumDoc?.Trim()
                ?? string.Empty;

            if (modelo.TipoDoc == "DNI")
            {
                if (documento.Any(c => c < '0' || c > '9'))
                {
                    ModelState.AddModelError(
                        nameof(modelo.NumDoc),
                        "El DNI solo debe contener números.");
                }

                if (documento.Length != 8)
                {
                    ModelState.AddModelError(
                        nameof(modelo.NumDoc),
                        "El DNI debe tener 8 dígitos.");
                }
            }

            if (modelo.TipoDoc == "CE" &&
                !string.IsNullOrWhiteSpace(documento))
            {
                if (!documento.All(char.IsLetterOrDigit))
                {
                    ModelState.AddModelError(
                        nameof(modelo.NumDoc),
                        "El documento solo debe contener letras o números.");
                }
            }

            if (!string.IsNullOrWhiteSpace(documento))
            {
                var documentoExiste = await _appData.Empleados
                    .AnyAsync(e =>
                        e.TipoDoc == modelo.TipoDoc &&
                        e.NumDoc == documento &&
                        (!id.HasValue || e.IdEmpleado != id.Value));

                if (documentoExiste)
                {
                    ModelState.AddModelError(
                        nameof(modelo.NumDoc),
                        "Ya existe un empleado con este documento.");
                }
            }
        }
    }
}
