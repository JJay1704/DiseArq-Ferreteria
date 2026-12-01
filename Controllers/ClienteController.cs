
using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Vendedor")]
    public class ClienteController : Controller
    {
        private readonly AppData _appData;

        public ClienteController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _appData.Clientes
                .AsNoTracking()
                .Include(c => c.TipoClienteNavegacion)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                if (buscar.All(char.IsDigit))
                {
                    consulta = consulta.Where(c =>
                        c.NumDoc == buscar);
                }
                else
                {
                    consulta = consulta.Where(c =>
                        c.Nombres.Contains(buscar) ||
                        c.ApePat.Contains(buscar) ||
                        c.ApeMat.Contains(buscar));
                }
            }

            ViewBag.Buscar = buscar;

            var clientes = await consulta
                .OrderBy(c => c.Nombres)
                .ToListAsync();

            return View(clientes);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarTiposCliente();

            return View(new ClienteVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ClienteVM modelo)
        {
            await ValidarCliente(modelo);

            if (!ModelState.IsValid)
            {
                await CargarTiposCliente(modelo.TpeCliente);
                return View(modelo);
            }

            var cliente = new Cliente
            {
                Codigo = modelo.Codigo?.Trim() ?? string.Empty,
                Nombres = modelo.Nombres.Trim(),
                ApePat = modelo.ApePat?.Trim() ?? string.Empty,
                ApeMat = modelo.ApeMat?.Trim() ?? string.Empty,
                TipoDoc = modelo.TipoDoc,
                NumDoc = modelo.NumDoc.Trim(),
                TpeCliente = modelo.TpeCliente,
                NumCuenta = modelo.NumCuenta?.Trim() ?? string.Empty,
                Saldo = 0.00m,
                TotalConsum = 0.00m
            };

            var tipoCliente = await _appData.TipoClientes
                .FindAsync(modelo.TpeCliente);

            if (tipoCliente == null)
            {
                ModelState.AddModelError(
                    nameof(modelo.TpeCliente),
                    "El tipo de cliente seleccionado no existe.");

                await CargarTiposCliente(modelo.TpeCliente);

                return View(modelo);
            }

            cliente.TipoClienteNavegacion = tipoCliente;

            _appData.Clientes.Add(cliente);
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

            var cliente = await _appData.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            var modelo = new ClienteVM
            {
                IdCliente = cliente.IdCliente,
                Codigo = cliente.Codigo,
                Nombres = cliente.Nombres,
                ApePat = cliente.ApePat,
                ApeMat = cliente.ApeMat,
                TipoDoc = cliente.TipoDoc,
                NumDoc = cliente.NumDoc,
                TpeCliente = cliente.TpeCliente,
                NumCuenta = cliente.NumCuenta
            };

            await CargarTiposCliente(modelo.TpeCliente);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, ClienteVM modelo)
        {
            if (id != modelo.IdCliente)
            {
                return NotFound();
            }

            var cliente = await _appData.Clientes
                .FindAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            await ValidarCliente(modelo, id);

            if (!ModelState.IsValid)
            {
                await CargarTiposCliente(modelo.TpeCliente);
                return View(modelo);
            }

            var tipoCliente = await _appData.TipoClientes
                .FindAsync(modelo.TpeCliente);

            if (tipoCliente == null)
            {
                ModelState.AddModelError(
                    nameof(modelo.TpeCliente),
                    "El tipo de cliente seleccionado no existe.");

                await CargarTiposCliente(modelo.TpeCliente);

                return View(modelo);
            }

            cliente.Codigo = modelo.Codigo?.Trim() ?? string.Empty;
            cliente.Nombres = modelo.Nombres.Trim();
            cliente.ApePat = modelo.ApePat?.Trim() ?? string.Empty;
            cliente.ApeMat = modelo.ApeMat?.Trim() ?? string.Empty;
            cliente.TipoDoc = modelo.TipoDoc;
            cliente.NumDoc = modelo.NumDoc.Trim();
            cliente.TpeCliente = modelo.TpeCliente;
            cliente.NumCuenta = modelo.NumCuenta?.Trim() ?? string.Empty;
            cliente.TipoClienteNavegacion = tipoCliente;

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

            var cliente = await _appData.Clientes
                .AsNoTracking()
                .Include(c => c.TipoClienteNavegacion)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var cliente = await _appData.Clientes
                .Include(c => c.TipoClienteNavegacion)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound();
            }

            var tieneVentas = await _appData.Ventas
                .AnyAsync(v => v.IdCliente == id);

            if (tieneVentas)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el cliente porque tiene ventas asociadas.");

                return View(cliente);
            }

            try
            {
                _appData.Clientes.Remove(cliente);
                await _appData.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el cliente porque tiene registros asociados.");

                return View(cliente);
            }
        }

        private async Task CargarTiposCliente(
            int? seleccionado = null)
        {
            var tipos = await _appData.TipoClientes
                .AsNoTracking()
                .OrderBy(tc => tc.Tipo)
                .ToListAsync();

            ViewBag.TiposCliente = new SelectList(
                tipos,
                "IdTpeCliente",
                "Tipo",
                seleccionado);
        }

        private async Task ValidarCliente(
            ClienteVM modelo, int? id = null)
        {
            if (modelo.TipoDoc != "DNI" &&
                modelo.TipoDoc != "RUC")
            {
                ModelState.AddModelError(
                    nameof(modelo.TipoDoc),
                    "Seleccione DNI o RUC.");
            }

            var documento = modelo.NumDoc?.Trim()
                ?? string.Empty;

            if (documento.Any(c => c < '0' || c > '9'))
            {
                ModelState.AddModelError(
                    nameof(modelo.NumDoc),
                    "El número de documento solo debe contener números.");
            }

            if (modelo.TipoDoc == "DNI" &&
                documento.Length != 8)
            {
                ModelState.AddModelError(
                    nameof(modelo.NumDoc),
                    "El DNI debe tener 8 dígitos.");
            }

            if (modelo.TipoDoc == "RUC" &&
                documento.Length != 11)
            {
                ModelState.AddModelError(
                    nameof(modelo.NumDoc),
                    "El RUC debe tener 11 dígitos.");
            }

            if (!string.IsNullOrWhiteSpace(documento))
            {
                var documentoExiste = await _appData.Clientes
                    .AnyAsync(c =>
                        c.TipoDoc == modelo.TipoDoc &&
                        c.NumDoc == documento &&
                        (!id.HasValue || c.IdCliente != id.Value));

                if (documentoExiste)
                {
                    ModelState.AddModelError(
                        nameof(modelo.NumDoc),
                        "Ya existe un cliente con este documento.");
                }
            }

            var tipoExiste = await _appData.TipoClientes
                .AnyAsync(tc =>
                    tc.IdTpeCliente == modelo.TpeCliente);

            if (!tipoExiste)
            {
                ModelState.AddModelError(
                    nameof(modelo.TpeCliente),
                    "Seleccione un tipo de cliente válido.");
            }
        }
    }
}
