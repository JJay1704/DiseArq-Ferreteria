using Ferreteria.Models;
using Ferreteria.Repositories;
using Ferreteria.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Ferreteria.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _inventarioRepository;

        public InventarioService(
            IInventarioRepository inventarioRepository)
        {
            _inventarioRepository = inventarioRepository;
        }

        public async Task<List<InventarioVM>> ListarStockAsync(
            string? buscar = null,
            int? idSede = null,
            bool soloAlertas = false)
        {
            var productos = await _inventarioRepository
                .GetProductosAsync();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = Busqueda.Limpiar(buscar);

                productos = productos.Where(p =>
                    p.Codigo.Contains(buscar) ||
                    p.Nombre.Contains(buscar))
                    .ToList();
            }

            var sedes = await _inventarioRepository.GetSedesAsync();

            if (idSede.HasValue)
            {
                sedes = sedes
                    .Where(s => s.IdSede == idSede.Value)
                    .ToList();
            }

            var inventarios = await _inventarioRepository
                .GetInventarioAsync();

            var porProductoSede = inventarios.ToDictionary(
                i => (i.IdProducto, i.IdSede));

            var resultado = new List<InventarioVM>();

            foreach (var producto in productos)
            {
                foreach (var sede in sedes)
                {
                    porProductoSede.TryGetValue(
                        (producto.IdProducto, sede.IdSede),
                        out var inventario);

                    var fila = new InventarioVM
                    {
                        IdProducto = producto.IdProducto,
                        Codigo = producto.Codigo,
                        Nombre = producto.Nombre,
                        Unidad = producto.Unidad,
                        IdSede = sede.IdSede,
                        SedeNombre = sede.Nombre,
                        StockActual = inventario?.StockActual ?? 0.00m,
                        StockReservado = inventario?.StockReservado ?? 0.00m,
                        StockMinimo = producto.StockMinimo,
                        FechaActualizacion = inventario?.FechaActualizacion
                    };

                    if (!soloAlertas || fila.TieneAlerta)
                    {
                        resultado.Add(fila);
                    }
                }
            }

            return resultado
                .OrderBy(i => i.Nombre)
                .ThenBy(i => i.SedeNombre)
                .ToList();
        }

        public async Task<InventarioVM?> ObtenerStockAsync(
            int idProducto, int idSede)
        {
            var producto = await _inventarioRepository
                .GetProductoAsync(idProducto);

            var sede = await _inventarioRepository
                .GetSedeAsync(idSede);

            if (producto == null || sede == null)
            {
                return null;
            }

            var inventario = await _inventarioRepository
                .GetInventarioPorProductoSedeAsync(idProducto, idSede);

            return new InventarioVM
            {
                IdProducto = producto.IdProducto,
                Codigo = producto.Codigo,
                Nombre = producto.Nombre,
                Unidad = producto.Unidad,
                IdSede = sede.IdSede,
                SedeNombre = sede.Nombre,
                StockActual = inventario?.StockActual ?? 0.00m,
                StockReservado = inventario?.StockReservado ?? 0.00m,
                StockMinimo = producto.StockMinimo,
                FechaActualizacion = inventario?.FechaActualizacion
            };
        }

        public async Task<List<MovimientoStockVM>> ListarMovimientosAsync(
            int? idProducto = null,
            int? idSede = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var movimientos = await _inventarioRepository
                .GetMovimientosAsync(
                    idProducto,
                    idSede,
                    desde,
                    hastaExclusivo);

            return movimientos.Select(m => new MovimientoStockVM
            {
                IdMovimientoStock = m.IdMovimientoStock,
                IdProducto = m.IdProducto,
                ProductoNombre = m.Producto?.Nombre,
                IdSede = m.IdSede,
                SedeNombre = m.Sede?.Nombre,
                Tipo = m.Tipo,
                Cantidad = m.Cantidad,
                StockAnterior = m.StockAnterior,
                StockPosterior = m.StockPosterior,
                Fecha = m.Fecha,
                IdUsuario = m.IdUsuario,
                UsuarioNombre = m.Usuario != null
                    ? $"{m.Usuario.Empleado.Nombres} {m.Usuario.Empleado.ApePat}".Trim()
                    : "Sistema",
                Referencia = m.Referencia,
                Observacion = m.Observacion
            }).ToList();
        }

        public async Task<List<Producto>> ListarProductosAsync()
        {
            return await _inventarioRepository.GetProductosAsync();
        }

        public async Task<List<Sede>> ListarSedesAsync()
        {
            return await _inventarioRepository.GetSedesAsync();
        }

        public async Task<string?> RegistrarMovimientoAsync(
            MovimientoStockVM modelo, int? idUsuario)
        {
            return await RegistrarMovimientosAsync(
                new[] { modelo }, idUsuario);
        }

        public async Task<string?> RegistrarMovimientosAsync(
            IReadOnlyList<MovimientoStockVM> movimientos,
            int? idUsuario)
        {
            if (movimientos.Count == 0)
            {
                return "No se registraron movimientos.";
            }

            var preparados = new List<(
                Inventario Inventario,
                MovimientoStock Movimiento,
                decimal VariacionStockProducto)>();

            var inventariosEnProceso =
                new Dictionary<(int IdProducto, int IdSede), Inventario>();

            foreach (var modelo in movimientos)
            {
                var (error, inventario, movimiento, variacion) =
                    await PrepararMovimientoAsync(
                        modelo, idUsuario, inventariosEnProceso);

                if (error != null)
                {
                    return error;
                }

                preparados.Add((inventario!, movimiento!, variacion));
            }

            try
            {
                await _inventarioRepository
                    .RegistrarMovimientosAsync(preparados);
            }
            catch (DbUpdateException)
            {
                return "No se pudo registrar el movimiento de stock. " +
                       "Verifique los datos ingresados.";
            }

            return null;
        }

        private async Task<(
            string? Error,
            Inventario? Inventario,
            MovimientoStock? Movimiento,
            decimal VariacionStockProducto)>
            PrepararMovimientoAsync(
                MovimientoStockVM modelo,
                int? idUsuario,
                Dictionary<(int IdProducto, int IdSede), Inventario>
                    inventariosEnProceso)
        {
            if (!idUsuario.HasValue)
            {
                return ("No se pudo identificar el usuario de la sesión.",
                    null, null, 0);
            }

            if (!Enum.IsDefined(typeof(TipoMovimientoStock), modelo.Tipo))
            {
                return ("Seleccione un tipo de movimiento válido.",
                    null, null, 0);
            }

            if (modelo.Cantidad <= 0)
            {
                return ("La cantidad debe ser mayor a cero.",
                    null, null, 0);
            }

            if (decimal.Round(modelo.Cantidad, 2) != modelo.Cantidad)
            {
                return ("Ingrese como máximo dos decimales.",
                    null, null, 0);
            }

            if (!await _inventarioRepository
                .ProductoExisteAsync(modelo.IdProducto))
            {
                return ("El producto seleccionado no existe.",
                    null, null, 0);
            }

            if (!await _inventarioRepository
                .SedeExisteAsync(modelo.IdSede))
            {
                return ("La sede seleccionada no existe.",
                    null, null, 0);
            }

            if (!await _inventarioRepository
                .UsuarioExisteAsync(idUsuario.Value))
            {
                return ("El usuario de la sesión ya no existe.",
                    null, null, 0);
            }

            var clave = (modelo.IdProducto, modelo.IdSede);

            if (!inventariosEnProceso.TryGetValue(
                clave, out var inventario))
            {
                inventario = await _inventarioRepository
                    .GetInventarioPorProductoSedeAsync(
                        modelo.IdProducto, modelo.IdSede);

                if (inventario == null)
                {
                    inventario = new Inventario
                    {
                        IdProducto = modelo.IdProducto,
                        IdSede = modelo.IdSede
                    };
                }
            }

            var stockAnteriorFisico = inventario.StockActual;
            var stockAnterior = inventario.StockActual;
            var stockReservado = inventario.StockReservado;
            var stockDisponible = stockAnterior - stockReservado;
            decimal variacionStockProducto;

            switch ((TipoMovimientoStock)modelo.Tipo)
            {
                case TipoMovimientoStock.Ingreso:
                case TipoMovimientoStock.TrasladoEntrada:
                    stockAnterior += modelo.Cantidad;
                    variacionStockProducto = modelo.Cantidad;
                    break;

                case TipoMovimientoStock.Salida:
                case TipoMovimientoStock.TrasladoSalida:
                    var disponibleParaSalida = modelo.ConsumeReserva
                        ? stockAnterior
                        : stockDisponible;
                    if (disponibleParaSalida < modelo.Cantidad ||
                        (modelo.ConsumeReserva && stockReservado < modelo.Cantidad))
                    {
                        return ("Stock disponible insuficiente en la sede " +
                            "seleccionada.", null, null, 0);
                    }

                    stockAnterior -= modelo.Cantidad;
                    stockReservado = Math.Max(
                        0, stockReservado - modelo.Cantidad);
                    variacionStockProducto = -modelo.Cantidad;
                    break;

                case TipoMovimientoStock.Reserva:
                    if (stockDisponible < modelo.Cantidad)
                    {
                        return ("No hay stock disponible suficiente " +
                            "para reservar.", null, null, 0);
                    }

                    stockReservado += modelo.Cantidad;
                    variacionStockProducto = 0.00m;
                    break;

                case TipoMovimientoStock.Liberacion:
                    if (stockReservado < modelo.Cantidad)
                    {
                        return ("La cantidad a liberar supera el stock " +
                            "reservado.", null, null, 0);
                    }

                    stockReservado -= modelo.Cantidad;
                    variacionStockProducto = 0.00m;
                    break;

                default:
                    return ("El tipo de movimiento no es válido.",
                        null, null, 0);
            }

            inventario.StockActual = stockAnterior;
            inventario.StockReservado = stockReservado;
            inventario.FechaActualizacion = DateTime.Now;

            inventariosEnProceso[clave] = inventario;

            var movimiento = new MovimientoStock
            {
                IdProducto = modelo.IdProducto,
                IdSede = modelo.IdSede,
                Tipo = modelo.Tipo,
                Cantidad = modelo.Cantidad,
                StockAnterior = stockAnteriorFisico,
                StockPosterior = stockAnterior,
                Fecha = DateTime.Now,
                IdUsuario = idUsuario.Value,
                Referencia = modelo.Referencia?.Trim(),
                Observacion = modelo.Observacion?.Trim()
            };

            return (null, inventario, movimiento,
                variacionStockProducto);
        }
    }
}
