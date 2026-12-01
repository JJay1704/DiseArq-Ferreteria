
using Ferreteria.Data;
using Ferreteria.Models;
using Ferreteria.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Controllers
{
    [Authorize(Roles = "Administrador,Responsable de almacén")]
    public class ProductoController : Controller
    {
        private readonly AppData _appData;

        public ProductoController(AppData appData)
        {
            _appData = appData;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? buscar)
        {
            var consulta = _appData.Productos
                .AsNoTracking()
                .Include(p => p.Cat)
                .Include(p => p.Marc)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                consulta = consulta.Where(p =>
                    p.Codigo.Contains(buscar) ||
                    p.Nombre.Contains(buscar) ||
                    p.Cat.Nombre.Contains(buscar) ||
                    p.Marc.Nombre.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            var productos = await consulta
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return View(productos);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarListas();

            return View(new ProductoVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ProductoVM modelo)
        {
            await ValidarProducto(modelo);

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo.IdCat, modelo.IdMarca);
                return View(modelo);
            }

            var categoria = await _appData.Categorias
                .FindAsync(modelo.IdCat);

            var marca = await _appData.Marcas
                .FindAsync(modelo.IdMarca);

            if (categoria == null || marca == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La categoría o marca seleccionada no existe.");

                await CargarListas(modelo.IdCat, modelo.IdMarca);

                return View(modelo);
            }

            var producto = new Producto
            {
                Codigo = modelo.Codigo.Trim(),
                Nombre = modelo.Nombre.Trim(),
                Descripcion = modelo.Descripcion?.Trim()
                    ?? string.Empty,
                IdCat = modelo.IdCat,
                IdMarca = modelo.IdMarca,
                Tipo = modelo.Tipo?.Trim() ?? string.Empty,
                Unidad = modelo.Unidad.Trim(),
                PrecioCosto = modelo.PrecioCosto,
                PrecioVenta = modelo.PrecioVenta,
                StockActual = 0.00m,
                StockMinimo = modelo.StockMinimo,
                Ubicacion = modelo.Ubicacion?.Trim()
                    ?? string.Empty,
                Estado = modelo.Estado,
                Cat = categoria,
                Marc = marca
            };

            _appData.Productos.Add(producto);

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

            var producto = await _appData.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return NotFound();
            }

            var modelo = new ProductoVM
            {
                IdProducto = producto.IdProducto,
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                IdCat = producto.IdCat,
                IdMarca = producto.IdMarca,
                Tipo = producto.Tipo,
                Unidad = producto.Unidad,
                PrecioCosto = producto.PrecioCosto,
                PrecioVenta = producto.PrecioVenta,
                StockMinimo = producto.StockMinimo,
                Ubicacion = producto.Ubicacion,
                Estado = producto.Estado
            };

            ViewBag.StockActual = producto.StockActual;

            await CargarListas(modelo.IdCat, modelo.IdMarca);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id, ProductoVM modelo)
        {
            if (id != modelo.IdProducto)
            {
                return NotFound();
            }

            var producto = await _appData.Productos
                .FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            await ValidarProducto(modelo, id);

            ViewBag.StockActual = producto.StockActual;

            if (!ModelState.IsValid)
            {
                await CargarListas(modelo.IdCat, modelo.IdMarca);
                return View(modelo);
            }

            var categoria = await _appData.Categorias
                .FindAsync(modelo.IdCat);

            var marca = await _appData.Marcas
                .FindAsync(modelo.IdMarca);

            if (categoria == null || marca == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "La categoría o marca seleccionada no existe.");

                await CargarListas(modelo.IdCat, modelo.IdMarca);

                return View(modelo);
            }

            producto.Codigo = modelo.Codigo.Trim();
            producto.Nombre = modelo.Nombre.Trim();

            producto.Descripcion = modelo.Descripcion?.Trim()
                ?? string.Empty;

            producto.IdCat = modelo.IdCat;
            producto.IdMarca = modelo.IdMarca;

            producto.Tipo = modelo.Tipo?.Trim()
                ?? string.Empty;

            producto.Unidad = modelo.Unidad.Trim();

            producto.PrecioCosto = modelo.PrecioCosto;
            producto.PrecioVenta = modelo.PrecioVenta;
            producto.StockMinimo = modelo.StockMinimo;

            producto.Ubicacion = modelo.Ubicacion?.Trim()
                ?? string.Empty;

            producto.Estado = modelo.Estado;

            producto.Cat = categoria;
            producto.Marc = marca;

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

            var producto = await _appData.Productos
                .AsNoTracking()
                .Include(p => p.Cat)
                .Include(p => p.Marc)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _appData.Productos
                .Include(p => p.Cat)
                .Include(p => p.Marc)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return NotFound();
            }

            var tieneVentas = await _appData.DetallesVenta
                .AnyAsync(dv => dv.IdProducto == id);

            if (tieneVentas)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar el producto porque tiene ventas asociadas.");

                return View(producto);
            }

            if (producto.StockActual != 0)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se puede eliminar un producto que tiene existencias registradas.");

                return View(producto);
            }

            _appData.Productos.Remove(producto);

            try
            {
                await _appData.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "No se pudo eliminar el producto. Verifique que no tenga registros asociados.");

                return View(producto);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarListas(
            int? categoriaSeleccionada = null,
            int? marcaSeleccionada = null)
        {
            var categorias = await _appData.Categorias
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            var marcas = await _appData.Marcas
                .AsNoTracking()
                .OrderBy(m => m.Nombre)
                .ToListAsync();

            ViewBag.Categorias = new SelectList(
                categorias,
                "IdCat",
                "Nombre",
                categoriaSeleccionada);

            ViewBag.Marcas = new SelectList(
                marcas,
                "IdMarca",
                "Nombre",
                marcaSeleccionada);
        }

        private async Task ValidarProducto(
            ProductoVM modelo, int? id = null)
        {
            var codigo = modelo.Codigo?.Trim()
                ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(codigo))
            {
                var codigoExiste = await _appData.Productos
                    .AnyAsync(p =>
                        p.Codigo == codigo &&
                        (!id.HasValue ||
                         p.IdProducto != id.Value));

                if (codigoExiste)
                {
                    ModelState.AddModelError(
                        nameof(modelo.Codigo),
                        "Ya existe un producto con este código.");
                }
            }

            var categoriaExiste = await _appData.Categorias
                .AnyAsync(c => c.IdCat == modelo.IdCat);

            if (!categoriaExiste)
            {
                ModelState.AddModelError(
                    nameof(modelo.IdCat),
                    "Seleccione una categoría válida.");
            }

            var marcaExiste = await _appData.Marcas
                .AnyAsync(m => m.IdMarca == modelo.IdMarca);

            if (!marcaExiste)
            {
                ModelState.AddModelError(
                    nameof(modelo.IdMarca),
                    "Seleccione una marca válida.");
            }

            if (modelo.PrecioVenta < modelo.PrecioCosto)
            {
                ModelState.AddModelError(
                    nameof(modelo.PrecioVenta),
                    "El precio de venta no puede ser menor al precio de costo.");
            }

            if (decimal.Round(modelo.PrecioCosto, 2)
                != modelo.PrecioCosto)
            {
                ModelState.AddModelError(
                    nameof(modelo.PrecioCosto),
                    "Ingrese como máximo dos decimales.");
            }

            if (decimal.Round(modelo.PrecioVenta, 2)
                != modelo.PrecioVenta)
            {
                ModelState.AddModelError(
                    nameof(modelo.PrecioVenta),
                    "Ingrese como máximo dos decimales.");
            }

            if (decimal.Round(modelo.StockMinimo, 2)
                != modelo.StockMinimo)
            {
                ModelState.AddModelError(
                    nameof(modelo.StockMinimo),
                    "Ingrese como máximo dos decimales.");
            }
        }
    }
}
