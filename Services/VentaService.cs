using Ferreteria.Models;
using Ferreteria.Repositories;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.EntityFrameworkCore;
using StateMachine.Core;

namespace Ferreteria.Services
{
    public class VentaService : IVentaService
    {
        private const int HorasReserva = 24;

        private readonly IVentaRepository _ventaRepository;
        private readonly IInventarioService _inventarioService;
        private readonly StateMachine<EstadoVenta> _estadosVenta;

        public VentaService(
            IVentaRepository ventaRepository,
            IInventarioService inventarioService,
            StateMachine<EstadoVenta> estadosVenta)
        {
            _ventaRepository = ventaRepository;
            _inventarioService = inventarioService;
            _estadosVenta = estadosVenta;
        }

        #region Consultas

        public async Task<List<VentaVM>> ListarVentasAsync(
            int? idSede = null,
            EstadoVenta? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var ventas = await _ventaRepository.GetVentasAsync(
                idSede, estado, desde, hastaExclusivo);

            return ventas.Select(MapVenta).ToList();
        }

        public async Task<VentaVM?> ObtenerVentaAsync(int idVenta)
        {
            var venta = await _ventaRepository.GetVentaAsync(idVenta);
            if (venta == null)
            {
                return null;
            }

            var modelo = MapVenta(venta);
            var cliente = await _ventaRepository.GetClienteAsync(venta.IdCliente);
            if (cliente != null)
            {
                 modelo.ClienteNombre = string.Join(" ", new[]
                {
                    cliente.Nombres,
                    cliente.ApePat,
                    cliente.ApeMat
                }.Where(parte => !string.IsNullOrWhiteSpace(parte)));
                modelo.ClienteTipoDocumento = cliente.TipoDoc;
                modelo.ClienteNumeroDocumento = cliente.NumDoc;
            }

            return modelo;
        }

        public async Task<List<ReservaStockVM>> ListarReservasAsync(
            bool soloActivas = false, bool soloVencidas = false)
        {
            var reservas = await _ventaRepository
                .GetReservasAsync(soloActivas, soloVencidas);

            return reservas.Select(r => new ReservaStockVM
            {
                IdReserva = r.IdReserva,
                IdProducto = r.IdProducto,
                ProductoNombre = r.Producto?.Nombre,
                IdSede = r.IdSede,
                SedeNombre = r.Sede?.Nombre,
                Cantidad = r.Cantidad,
                FechaCreacion = r.FechaCreacion,
                FechaExpiracion = r.FechaExpiracion,
                Estado = r.Estado,
                IdVenta = r.IdVenta,
                Referencia = r.Referencia
            }).ToList();
        }

        public async Task<List<Cliente>> ListarClientesAsync()
        {
            return await _ventaRepository.GetClientesAsync();
        }

        public async Task<List<Empleado>> ListarEmpleadosAsync()
        {
            return await _ventaRepository.GetEmpleadosAsync();
        }

        public async Task<List<MetodoPago>> ListarMetodosPagoAsync()
        {
            return await _ventaRepository.GetMetodosPagoAsync();
        }

        public async Task<List<Sede>> ListarSedesAsync()
        {
            return await _ventaRepository.GetSedesAsync();
        }

        public async Task<List<Producto>> ListarProductosAsync()
        {
            return await _ventaRepository.GetProductosAsync();
        }

        #endregion

        #region Registro de pedidos

        public async Task<(string? Error, int Id)> CrearPedidoAsync(
            VentaVM modelo, int idUsuario)
        {
            if (!await _ventaRepository.UsuarioExisteAsync(idUsuario))
            {
                return ("El usuario de la sesión ya no existe.", 0);
            }

            var cliente = await _ventaRepository.GetClienteAsync(modelo.IdCliente);
            if (cliente == null)
            {
                return ("El cliente seleccionado no existe.", 0);
            }

            if (string.IsNullOrWhiteSpace(cliente.Nombres) ||
                string.IsNullOrWhiteSpace(cliente.TipoDoc) ||
                string.IsNullOrWhiteSpace(cliente.NumDoc))
            {
                return ("El cliente debe tener nombre, tipo y número de documento registrados.", 0);
            }

            if (!await _ventaRepository.MetodoPagoExisteAsync(modelo.IdMetodoPago))
            {
                return ("El método de pago seleccionado no existe.", 0);
            }

            if (!await _ventaRepository.SedeExisteAsync(modelo.IdSede))
            {
                return ("La sede seleccionada no existe.", 0);
            }

            var idEmpleadoSesion = await _ventaRepository
                .GetIdEmpleadoAsync(idUsuario);

            if (idEmpleadoSesion.HasValue)
            {
                modelo.IdEmpleado = idEmpleadoSesion.Value;
            }

            if (modelo.IdEmpleado <= 0 ||
                !await _ventaRepository.EmpleadoExisteAsync(modelo.IdEmpleado))
            {
                return ("El empleado seleccionado no existe.", 0);
            }

            var lineas = (modelo.Lineas ?? new List<DetalleVentaVM>())
                .Where(l => l.IdProducto.HasValue || l.Cantidad > 0 ||
                            l.PrecioUnitario > 0 || l.Descuento > 0)
                .ToList();

            if (lineas.Count == 0)
            {
                return ("Ingrese al menos un producto para el pedido.", 0);
            }

            if (lineas.Any(l => !l.IdProducto.HasValue || l.IdProducto.Value <= 0 ||
                                l.Cantidad <= 0 || l.PrecioUnitario < 0 ||
                                l.Descuento < 0))
            {
                return ("Cada línea debe tener producto, cantidad y precios válidos.", 0);
            }

            if (lineas.Any(l => TieneMasDeDosDecimales(l.Cantidad) ||
                                TieneMasDeDosDecimales(l.PrecioUnitario) ||
                                TieneMasDeDosDecimales(l.Descuento)))
            {
                return ("Cantidades, precios y descuentos deben tener máximo dos decimales.", 0);
            }

            if (lineas.Select(l => l.IdProducto!.Value).Distinct().Count() != lineas.Count)
            {
                return ("No se puede repetir un producto en el pedido.", 0);
            }

            foreach (var linea in lineas)
            {
                var idProducto = linea.IdProducto!.Value;
                var producto = await _ventaRepository
                    .GetProductoAsync(idProducto);

                if (producto == null || producto.Estado != 1)
                {
                    return ("Uno de los productos seleccionados no está activo.", 0);
                }

                if (linea.PrecioUnitario == 0)
                {
                    linea.PrecioUnitario = producto.PrecioVenta;
                }

                if (linea.Descuento > linea.Cantidad * linea.PrecioUnitario)
                {
                    return ("El descuento no puede superar el subtotal de la línea.", 0);
                }

                var stock = await _inventarioService
                    .ObtenerStockAsync(idProducto, modelo.IdSede);

                if (stock == null)
                {
                    return ("No se encontró inventario para el producto en la sede.", 0);
                }

                if (stock.StockDisponible < linea.Cantidad)
                {
                    return ($"Stock insuficiente para {producto.Nombre}. " +
                            $"Disponible: {stock.StockDisponible.ToString("N2")}.", 0);
                }
            }

            var venta = new Venta
            {
                Fecha = DateTime.Now,
                IdCliente = modelo.IdCliente,
                IdEmpleado = modelo.IdEmpleado,
                IdMetodoPago = modelo.IdMetodoPago,
                IdSede = modelo.IdSede,
                Estado = (int)EstadoVenta.Pendiente,
                Detalles = lineas.Select(l => new DetVenta
                {
                    IdProducto = l.IdProducto!.Value,
                    Cant = l.Cantidad,
                    PrecUnit = l.PrecioUnitario,
                    Descuento = l.Descuento
                }).ToList()
            };

            venta.SubTotal = decimal.Round(lineas.Sum(l => l.Subtotal), 2);
            venta.Impuesto = decimal.Round(
                venta.SubTotal * VentaVM.TasaIgv, 2);
            venta.Total = venta.SubTotal + venta.Impuesto;

            await using var transaccion = await _ventaRepository
                .BeginTransactionAsync();

            try
            {
                _ventaRepository.AddVenta(venta);
                await _ventaRepository.SaveChangesAsync();

                var movimientos = new List<MovimientoStockVM>();

                foreach (var detalle in venta.Detalles)
                {
                    _ventaRepository.AddReserva(new ReservaStock
                    {
                        IdProducto = detalle.IdProducto!.Value,
                        IdSede = modelo.IdSede,
                        Cantidad = detalle.Cant,
                        FechaCreacion = DateTime.Now,
                        FechaExpiracion = DateTime.Now.AddHours(HorasReserva),
                        Estado = (int)EstadoReservaStock.Activa,
                        IdVenta = venta.IdVenta,
                        IdUsuario = idUsuario,
                        Referencia = $"V-{venta.IdVenta}"
                    });

                    movimientos.Add(new MovimientoStockVM
                    {
                        IdProducto = detalle.IdProducto.Value,
                        IdSede = modelo.IdSede,
                        Tipo = (int)TipoMovimientoStock.Reserva,
                        Cantidad = detalle.Cant,
                        Referencia = $"V-{venta.IdVenta}",
                        Observacion = "Reserva automática por pedido de venta"
                    });
                }

                await _ventaRepository.SaveChangesAsync();

                var error = await _inventarioService
                    .RegistrarMovimientosAsync(movimientos, idUsuario);

                if (error != null)
                {
                    await transaccion.RollbackAsync();
                    return (error, 0);
                }

                await transaccion.CommitAsync();

                return (null, venta.IdVenta);
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return ("No se pudo registrar el pedido de venta.", 0);
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region Confirmación y anulación

        public async Task<string?> ConfirmarVentaAsync(
            int idVenta, int idUsuario)
        {
            if (!await _ventaRepository.UsuarioExisteAsync(idUsuario))
            {
                return "El usuario de la sesión ya no existe.";
            }

            var venta = await _ventaRepository.GetVentaAsync(idVenta);

            if (venta == null)
            {
                return "La venta seleccionada no existe.";
            }

            var estadoActual = (EstadoVenta)venta.Estado;

            if (estadoActual != EstadoVenta.Pendiente ||
                !_estadosVenta.CanTransition(estadoActual, EstadoVenta.Pagada))
            {
                return "La venta debe estar Pendiente para poder confirmarla.";
            }

            var reservas = await _ventaRepository
                .GetReservasActivasPorVentaAsync(idVenta);

            if (reservas.Count == 0)
            {
                return "No hay reservas activas. Registre el pedido nuevamente.";
            }

            foreach (var detalle in venta.Detalles)
            {
                var reserva = reservas.FirstOrDefault(r =>
                    r.IdProducto == detalle.IdProducto);

                if (reserva == null || reserva.Cantidad < detalle.Cant)
                {
                    return "Algunas reservas vencieron o son insuficientes. " +
                           "Registre el pedido nuevamente.";
                }
            }

            var movimientos = reservas.Select(reserva =>
                new MovimientoStockVM
                {
                    IdProducto = reserva.IdProducto,
                    IdSede = reserva.IdSede,
                    Tipo = (int)TipoMovimientoStock.Salida,
                    Cantidad = reserva.Cantidad,
                    Referencia = $"V-{idVenta}",
                    Observacion = "Salida por venta confirmada",
                    ConsumeReserva = true
                }).ToList();

            await using var transaccion = await _ventaRepository
                .BeginTransactionAsync();

            try
            {
                foreach (var reserva in reservas)
                {
                    reserva.Estado = (int)EstadoReservaStock.Consumida;
                    _ventaRepository.UpdateReserva(reserva);
                }

                venta.Estado = (int)EstadoVenta.Pagada;
                _ventaRepository.UpdateVenta(venta);

                await _ventaRepository.SaveChangesAsync();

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

                return "No se pudo confirmar la venta.";
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<string?> AnularVentaAsync(
            int idVenta, int idUsuario)
        {
            if (!await _ventaRepository.UsuarioExisteAsync(idUsuario))
            {
                return "El usuario de la sesión ya no existe.";
            }

            var venta = await _ventaRepository.GetVentaAsync(idVenta);

            if (venta == null)
            {
                return "La venta seleccionada no existe.";
            }

            var estadoActual = (EstadoVenta)venta.Estado;

            if (estadoActual != EstadoVenta.Pendiente ||
                !_estadosVenta.CanTransition(estadoActual, EstadoVenta.Anulada))
            {
                return "Solo se pueden anular ventas pendientes.";
            }

            var reservas = await _ventaRepository
                .GetReservasActivasPorVentaAsync(idVenta);

            var movimientos = reservas.Select(reserva =>
                new MovimientoStockVM
                {
                    IdProducto = reserva.IdProducto,
                    IdSede = reserva.IdSede,
                    Tipo = (int)TipoMovimientoStock.Liberacion,
                    Cantidad = reserva.Cantidad,
                    Referencia = $"V-{idVenta}",
                    Observacion = "Liberación por venta anulada"
                }).ToList();

            await using var transaccion = await _ventaRepository
                .BeginTransactionAsync();

            try
            {
                foreach (var reserva in reservas)
                {
                    reserva.Estado = (int)EstadoReservaStock.Cancelada;
                    _ventaRepository.UpdateReserva(reserva);
                }

                venta.Estado = (int)EstadoVenta.Anulada;
                _ventaRepository.UpdateVenta(venta);

                await _ventaRepository.SaveChangesAsync();

                if (movimientos.Count > 0)
                {
                    var error = await _inventarioService
                        .RegistrarMovimientosAsync(movimientos, idUsuario);

                    if (error != null)
                    {
                        await transaccion.RollbackAsync();
                        return error;
                    }
                }

                await transaccion.CommitAsync();

                return null;
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return "No se pudo anular la venta.";
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        #endregion

        public async Task<(string? Error, int Cantidad)>
            LiberarReservasVencidasAsync(int idUsuario)
        {
            if (!await _ventaRepository.UsuarioExisteAsync(idUsuario))
            {
                return ("El usuario de la sesión ya no existe.", 0);
            }

            var reservas = await _ventaRepository
                .GetReservasVencidasParaLiberarAsync();

            if (reservas.Count == 0)
            {
                return (null, 0);
            }

            var movimientos = reservas.Select(reserva =>
                new MovimientoStockVM
                {
                    IdProducto = reserva.IdProducto,
                    IdSede = reserva.IdSede,
                    Tipo = (int)TipoMovimientoStock.Liberacion,
                    Cantidad = reserva.Cantidad,
                    Referencia = reserva.Referencia,
                    Observacion = "Liberación automática por vencimiento de 24 horas"
                }).ToList();

            await using var transaccion = await _ventaRepository
                .BeginTransactionAsync();

            try
            {
                foreach (var reserva in reservas)
                {
                    reserva.Estado = (int)EstadoReservaStock.Vencida;
                    _ventaRepository.UpdateReserva(reserva);
                }

                await _ventaRepository.SaveChangesAsync();

                var error = await _inventarioService
                    .RegistrarMovimientosAsync(movimientos, idUsuario);

                if (error != null)
                {
                    await transaccion.RollbackAsync();
                    return (error, 0);
                }

                await transaccion.CommitAsync();

                return (null, reservas.Count);
            }
            catch (DbUpdateException)
            {
                await transaccion.RollbackAsync();

                return ("No se pudieron liberar las reservas vencidas.", 0);
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        #region Mapeo y validaciones

        private static VentaVM MapVenta(Venta venta)
        {
            return new VentaVM
            {
                IdVenta = venta.IdVenta,
                Fecha = venta.Fecha,
                IdCliente = venta.IdCliente,
                ClienteNombre = venta.Cliente == null
                    ? null
                    : string.Join(" ", new[]
                    {
                        venta.Cliente.Nombres,
                        venta.Cliente.ApePat,
                        venta.Cliente.ApeMat
                    }.Where(parte => !string.IsNullOrWhiteSpace(parte))),
                ClienteTipoDocumento = venta.Cliente?.TipoDoc,
                ClienteNumeroDocumento = venta.Cliente?.NumDoc,
                IdEmpleado = venta.IdEmpleado,
                EmpleadoNombre = venta.Empleado?.Nombres,
                IdMetodoPago = venta.IdMetodoPago,
                MetodoPagoNombre = venta.MetodoPago?.Nombre,
                IdSede = venta.IdSede,
                SedeNombre = venta.Sede?.Nombre,
                Estado = venta.Estado,
                SubTotal = venta.SubTotal,
                Impuesto = venta.Impuesto,
                Total = venta.Total,
                Lineas = venta.Detalles.Select(d => new DetalleVentaVM
                {
                    IdProducto = d.IdProducto ?? 0,
                    Codigo = d.Producto?.Codigo,
                    ProductoNombre = d.Producto?.Nombre,
                    Cantidad = d.Cant,
                    PrecioUnitario = d.PrecUnit,
                    Descuento = d.Descuento ?? 0.00m
                }).ToList()
            };
        }

        private static bool TieneMasDeDosDecimales(decimal valor)
        {
            return decimal.Round(valor, 2) != valor;
        }

        #endregion
    }
}
