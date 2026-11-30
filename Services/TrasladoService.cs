using Ferreteria.Models;
using Ferreteria.Repositories;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.EntityFrameworkCore;
using StateMachine.Core;

namespace Ferreteria.Services
{
    public class TrasladoService : ITrasladoService
    {
        private readonly ITrasladoRepository _trasladoRepository;
        private readonly IInventarioService _inventarioService;
        private readonly StateMachine<EstadoTraslado> _estados;

        public TrasladoService(
            ITrasladoRepository trasladoRepository,
            IInventarioService inventarioService,
            StateMachine<EstadoTraslado> estados)
        {
            _trasladoRepository = trasladoRepository;
            _inventarioService = inventarioService;
            _estados = estados;
        }

        public async Task<List<TrasladoVM>> ListarTrasladosAsync(
            int? idSedeOrigen = null,
            int? idSedeDestino = null,
            EstadoTraslado? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var traslados = await _trasladoRepository.GetTrasladosAsync(
                idSedeOrigen, idSedeDestino, estado, desde, hastaExclusivo);

            return traslados.Select(MapTraslado).ToList();
        }

        public async Task<TrasladoVM?> ObtenerTrasladoAsync(int idTraslado)
        {
            var traslado = await _trasladoRepository
                .GetTrasladoAsync(idTraslado);

            return traslado == null ? null : MapTraslado(traslado);
        }

        public async Task<(string? Error, int Id)> CrearTrasladoAsync(
            TrasladoVM modelo, int idUsuario)
        {
            if (!await _trasladoRepository.UsuarioExisteAsync(idUsuario))
            {
                return ("El usuario de la sesión ya no existe.", 0);
            }

            if (modelo.IdSedeOrigen == modelo.IdSedeDestino)
            {
                return ("La sede de origen y destino deben ser diferentes.", 0);
            }

            if (!await _trasladoRepository.SedeExisteAsync(modelo.IdSedeOrigen) ||
                !await _trasladoRepository.SedeExisteAsync(modelo.IdSedeDestino))
            {
                return ("Una de las sedes seleccionadas no existe.", 0);
            }

            var lineas = modelo.Lineas
                .Where(l => l.IdProducto.HasValue || l.Cantidad > 0)
                .ToList();

            if (lineas.Count == 0)
            {
                return ("Ingrese al menos un producto para el traslado.", 0);
            }

            if (lineas.Any(l => !l.IdProducto.HasValue || l.IdProducto.Value <= 0 || l.Cantidad <= 0))
            {
                return ("Cada línea debe tener producto y cantidad mayor a cero.", 0);
            }

            if (lineas.Any(l => TieneMasDeDosDecimales(l.Cantidad)))
            {
                return ("Las cantidades deben tener máximo dos decimales.", 0);
            }

            if (lineas.Select(l => l.IdProducto!.Value).Distinct().Count() != lineas.Count)
            {
                return ("No se puede repetir un producto en el traslado.", 0);
            }

            foreach (var linea in lineas)
            {
                var idProducto = linea.IdProducto!.Value;
                var producto = await _trasladoRepository
                    .GetProductoAsync(idProducto);

                if (producto == null || producto.Estado != 1)
                {
                    return ("Uno de los productos seleccionados no está activo.", 0);
                }

                var stock = await _inventarioService
                    .ObtenerStockAsync(idProducto, modelo.IdSedeOrigen);

                if (stock == null)
                {
                    return ("No se encontró inventario del producto en la sede de origen.", 0);
                }

                if (stock.StockDisponible < linea.Cantidad)
                {
                    return ($"Stock insuficiente en la sede de origen para " +
                            $"{producto.Nombre}. Disponible: " +
                            $"{stock.StockDisponible.ToString("N2")}.", 0);
                }
            }

            var traslado = new Traslado
            {
                Fecha = DateTime.Now,
                IdSedeOrigen = modelo.IdSedeOrigen,
                IdSedeDestino = modelo.IdSedeDestino,
                IdUsuario = idUsuario,
                Estado = (int)EstadoTraslado.Pendiente,
                Observacion = modelo.Observacion?.Trim(),
                Detalles = lineas.Select(l => new DetalleTraslado
                {
                    IdProducto = l.IdProducto!.Value,
                    Cantidad = l.Cantidad
                }).ToList()
            };

            _trasladoRepository.AddTraslado(traslado);

            try
            {
                await _trasladoRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return ("No se pudo registrar el traslado.", 0);
            }

            return (null, traslado.IdTraslado);
        }

        public async Task<string?> AutorizarTrasladoAsync(int idTraslado)
        {
            var traslado = await _trasladoRepository
                .GetTrasladoAsync(idTraslado);

            if (traslado == null)
            {
                return "El traslado seleccionado no existe.";
            }

            var estadoActual = (EstadoTraslado)traslado.Estado;

            if (!_estados.CanTransition(
                estadoActual, EstadoTraslado.Autorizado))
            {
                return $"No se puede autorizar un traslado en estado {estadoActual}.";
            }

            traslado.Estado = (int)EstadoTraslado.Autorizado;

            await _trasladoRepository.SaveChangesAsync();

            return null;
        }

        public async Task<string?> ConfirmarTrasladoAsync(
            int idTraslado, int idUsuario)
        {
            if (!await _trasladoRepository.UsuarioExisteAsync(idUsuario))
            {
                return "El usuario de la sesión ya no existe.";
            }

            var traslado = await _trasladoRepository
                .GetTrasladoAsync(idTraslado);

            if (traslado == null)
            {
                return "El traslado seleccionado no existe.";
            }

            var estadoActual = (EstadoTraslado)traslado.Estado;

            if (estadoActual != EstadoTraslado.Autorizado ||
                !_estados.CanTransition(
                    estadoActual, EstadoTraslado.Confirmado))
            {
                return "El traslado debe estar Autorizado para confirmarlo.";
            }

            var movimientos = new List<MovimientoStockVM>();

            foreach (var detalle in traslado.Detalles)
            {
                movimientos.Add(new MovimientoStockVM
                {
                    IdProducto = detalle.IdProducto,
                    IdSede = traslado.IdSedeOrigen,
                    Tipo = (int)TipoMovimientoStock.TrasladoSalida,
                    Cantidad = detalle.Cantidad,
                    Referencia = $"TR-{idTraslado}",
                    Observacion = "Salida por traslado entre sedes"
                });

                movimientos.Add(new MovimientoStockVM
                {
                    IdProducto = detalle.IdProducto,
                    IdSede = traslado.IdSedeDestino,
                    Tipo = (int)TipoMovimientoStock.TrasladoEntrada,
                    Cantidad = detalle.Cantidad,
                    Referencia = $"TR-{idTraslado}",
                    Observacion = "Entrada por traslado entre sedes"
                });
            }

            await using var transaccion = await _trasladoRepository
                .BeginTransactionAsync();

            try
            {
                traslado.Estado = (int)EstadoTraslado.Confirmado;
                _trasladoRepository.UpdateTraslado(traslado);

                await _trasladoRepository.SaveChangesAsync();

                var error = await _inventarioService
                    .RegistrarMovimientosAsync(movimientos, idUsuario);

                if (error != null)
                {
                    await transaccion.RollbackAsync();
                    return error;
                }

                await transaccion.CommitAsync();

                return null;
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return "No se pudo confirmar el traslado.";
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<string?> AnularTrasladoAsync(int idTraslado)
        {
            var traslado = await _trasladoRepository
                .GetTrasladoAsync(idTraslado);

            if (traslado == null)
            {
                return "El traslado seleccionado no existe.";
            }

            var estadoActual = (EstadoTraslado)traslado.Estado;

            if (!_estados.CanTransition(estadoActual, EstadoTraslado.Anulado))
            {
                return $"No se puede anular un traslado en estado {estadoActual}.";
            }

            traslado.Estado = (int)EstadoTraslado.Anulado;

            await _trasladoRepository.SaveChangesAsync();

            return null;
        }

        public async Task<List<Sede>> ListarSedesAsync()
        {
            return await _trasladoRepository.GetSedesAsync();
        }

        public async Task<List<Producto>> ListarProductosAsync()
        {
            return await _trasladoRepository.GetProductosAsync();
        }

        private static TrasladoVM MapTraslado(Traslado traslado)
        {
            return new TrasladoVM
            {
                IdTraslado = traslado.IdTraslado,
                Fecha = traslado.Fecha,
                IdSedeOrigen = traslado.IdSedeOrigen,
                SedeOrigenNombre = traslado.SedeOrigen?.Nombre,
                IdSedeDestino = traslado.IdSedeDestino,
                SedeDestinoNombre = traslado.SedeDestino?.Nombre,
                Estado = traslado.Estado,
                Observacion = traslado.Observacion,
                Lineas = traslado.Detalles.Select(d => new DetalleTrasladoVM
                {
                    IdProducto = d.IdProducto,
                    ProductoNombre = d.Producto?.Nombre,
                    Cantidad = d.Cantidad
                }).ToList()
            };
        }

        private static bool TieneMasDeDosDecimales(decimal valor)
        {
            return decimal.Round(valor, 2) != valor;
        }
    }
}
