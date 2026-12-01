using Ferreteria.Models;
using Ferreteria.Repositories;
using Ferreteria.States;
using Ferreteria.ViewModels;
using Microsoft.EntityFrameworkCore;
using StateMachine.Core;

namespace Ferreteria.Services
{
    public class CompraService : ICompraService
    {
        private readonly ICompraRepository _compraRepository;
        private readonly IInventarioService _inventarioService;
        private readonly StateMachine<EstadoRequerimiento> _estadosRequerimiento;
        private readonly StateMachine<EstadoOrdenCompra> _estadosOrden;

        public CompraService(
            ICompraRepository compraRepository,
            IInventarioService inventarioService,
            StateMachine<EstadoRequerimiento> estadosRequerimiento,
            StateMachine<EstadoOrdenCompra> estadosOrden)
        {
            _compraRepository = compraRepository;
            _inventarioService = inventarioService;
            _estadosRequerimiento = estadosRequerimiento;
            _estadosOrden = estadosOrden;
        }

        #region Proveedores

        public async Task<List<ProveedorVM>> ListarProveedoresAsync(
            string? buscar = null, bool soloActivos = false)
        {
            var proveedores = await _compraRepository
                .GetProveedoresAsync(buscar, soloActivos);

            return proveedores.Select(MapProveedor).ToList();
        }

        public async Task<ProveedorVM?> ObtenerProveedorAsync(int idProveedor)
        {
            var proveedor = await _compraRepository
                .GetProveedorAsync(idProveedor);

            return proveedor == null ? null : MapProveedor(proveedor);
        }

        public async Task<string?> GuardarProveedorAsync(ProveedorVM modelo)
        {
            var ruc = modelo.Ruc?.Trim() ?? string.Empty;
            var razonSocial = modelo.RazonSocial?.Trim() ?? string.Empty;

            if (ruc.Length != 11 || !ruc.All(char.IsDigit))
            {
                return "El RUC debe tener 11 dígitos numéricos.";
            }

            if (string.IsNullOrWhiteSpace(razonSocial))
            {
                return "Ingrese la razón social del proveedor.";
            }

            if (await _compraRepository.RucExisteAsync(
                ruc, modelo.IdProveedor == 0 ? null : modelo.IdProveedor))
            {
                return "Ya existe un proveedor con ese RUC.";
            }

            Proveedor proveedor;

            if (modelo.IdProveedor > 0)
            {
                var proveedorExistente = await _compraRepository
                    .GetProveedorAsync(modelo.IdProveedor);

                if (proveedorExistente == null)
                {
                    return "El proveedor seleccionado no existe.";
                }

                proveedor = proveedorExistente;
            }
            else
            {
                proveedor = new Proveedor();
                _compraRepository.AddProveedor(proveedor);
            }

            proveedor.Ruc = ruc;
            proveedor.RazonSocial = razonSocial;
            proveedor.Contacto = modelo.Contacto?.Trim();
            proveedor.Telefono = modelo.Telefono?.Trim();
            proveedor.Correo = modelo.Correo?.Trim();
            proveedor.Direccion = modelo.Direccion?.Trim();
            proveedor.Activo = modelo.Activo;

            try
            {
                await _compraRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return "No se pudo guardar el proveedor. Verifique los datos.";
            }

            return null;
        }

        public async Task<string?> DesactivarProveedorAsync(int idProveedor)
        {
            var proveedor = await _compraRepository
                .GetProveedorAsync(idProveedor);

            if (proveedor == null)
            {
                return "El proveedor seleccionado no existe.";
            }

            // No se elimina físicamente para conservar el historial de órdenes.
            proveedor.Activo = false;

            await _compraRepository.SaveChangesAsync();

            return null;
        }

        #endregion

        #region Requerimientos de compra

        public async Task<List<RequerimientoVM>> ListarRequerimientosAsync(
            int? idSede = null,
            EstadoRequerimiento? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var requerimientos = await _compraRepository
                .GetRequerimientosAsync(idSede, estado, desde, hastaExclusivo);

            return requerimientos.Select(r => MapRequerimiento(r, false)).ToList();
        }

        public async Task<RequerimientoVM?> ObtenerRequerimientoAsync(
            int idRequerimiento)
        {
            var requerimiento = await _compraRepository
                .GetRequerimientoAsync(idRequerimiento);

            return requerimiento == null
                ? null
                : MapRequerimiento(requerimiento, true);
        }

        public async Task<List<RequerimientoVM>>
            ListarRequerimientosPendientesAsync()
        {
            var requerimientos = await _compraRepository
                .GetRequerimientosPendientesAsync();

            return requerimientos.Select(r => MapRequerimiento(r, false)).ToList();
        }

        public async Task<(string? Error, int Id)> CrearRequerimientoAsync(
            RequerimientoVM modelo, int idUsuario)
        {
            if (!await _compraRepository.SedeExisteAsync(modelo.IdSede))
            {
                return ("La sede seleccionada no existe.", 0);
            }

            if (!await _compraRepository.UsuarioExisteAsync(idUsuario))
            {
                return ("El usuario de la sesión ya no existe.", 0);
            }

            var lineas = (modelo.Lineas ?? new List<DetalleRequerimientoVM>())
                .Where(l => l.IdProducto.HasValue || l.Cantidad > 0)
                .ToList();

            if (lineas.Count == 0)
            {
                return ("Ingrese al menos un producto para el requerimiento.", 0);
            }

            if (lineas.Any(l => !l.IdProducto.HasValue || l.IdProducto.Value <= 0 || l.Cantidad <= 0))
            {
                return ("Cada línea debe tener un producto y una cantidad mayor a cero.", 0);
            }

            if (lineas.Any(l => TieneMasDeDosDecimales(l.Cantidad)))
            {
                return ("Las cantidades deben tener como máximo dos decimales.", 0);
            }

            if (lineas.Select(l => l.IdProducto!.Value).Distinct().Count() != lineas.Count)
            {
                return ("No se puede repetir un producto en el requerimiento.", 0);
            }

            foreach (var linea in lineas)
            {
                var idProducto = linea.IdProducto!.Value;
                var producto = await _compraRepository
                    .GetProductoAsync(idProducto);

                if (producto == null || producto.Estado != 1)
                {
                    return ("Uno de los productos seleccionados no está activo.", 0);
                }
            }

            var requerimiento = new RequerimientoCompra
            {
                Fecha = DateTime.Now,
                IdSede = modelo.IdSede,
                IdUsuario = idUsuario,
                Estado = (int)EstadoRequerimiento.Pendiente,
                Observacion = modelo.Observacion?.Trim(),
                Detalles = lineas.Select(l => new DetalleRequerimiento
                {
                    IdProducto = l.IdProducto!.Value,
                    Cantidad = l.Cantidad
                }).ToList()
            };

            _compraRepository.AddRequerimiento(requerimiento);

            try
            {
                await _compraRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return ("No se pudo registrar el requerimiento.", 0);
            }

            return (null, requerimiento.IdRequerimiento);
        }

        public async Task<string?> CambiarEstadoRequerimientoAsync(
            int idRequerimiento, EstadoRequerimiento nuevoEstado)
        {
            if (!Enum.IsDefined(typeof(EstadoRequerimiento), nuevoEstado))
            {
                return "El estado seleccionado no es válido.";
            }

            var requerimiento = await _compraRepository
                .GetRequerimientoAsync(idRequerimiento);

            if (requerimiento == null)
            {
                return "El requerimiento seleccionado no existe.";
            }

            var estadoActual = (EstadoRequerimiento)requerimiento.Estado;

            if (!_estadosRequerimiento.CanTransition(estadoActual, nuevoEstado))
            {
                return $"No se puede cambiar de {estadoActual} a {nuevoEstado}.";
            }

            requerimiento.Estado = (int)nuevoEstado;

            await _compraRepository.SaveChangesAsync();

            return null;
        }

        #endregion

        #region Órdenes de compra

        public async Task<List<OrdenCompraVM>> ListarOrdenesAsync(
            int? idProveedor = null,
            int? idSede = null,
            EstadoOrdenCompra? estado = null,
            DateTime? desde = null,
            DateTime? hastaExclusivo = null)
        {
            var ordenes = await _compraRepository.GetOrdenesAsync(
                idProveedor, idSede, estado, desde, hastaExclusivo);

            return ordenes.Select(MapOrden).ToList();
        }

        public async Task<OrdenCompraVM?> ObtenerOrdenAsync(int idOrdenCompra)
        {
            var orden = await _compraRepository.GetOrdenAsync(idOrdenCompra);

            return orden == null ? null : MapOrden(orden);
        }

        public async Task<(string? Error, int Id)> CrearOrdenAsync(
            OrdenCompraVM modelo, int idUsuario)
        {
            if (!await _compraRepository.UsuarioExisteAsync(idUsuario))
            {
                return ("El usuario de la sesión ya no existe.", 0);
            }

            if (!await _compraRepository.SedeExisteAsync(modelo.IdSede))
            {
                return ("La sede seleccionada no existe.", 0);
            }

            var proveedor = await _compraRepository
                .GetProveedorAsync(modelo.IdProveedor);

            if (proveedor == null || !proveedor.Activo)
            {
                return ("El proveedor seleccionado no existe o está desactivado.", 0);
            }

            RequerimientoCompra? requerimiento = null;

            if (modelo.IdRequerimiento.HasValue)
            {
                requerimiento = await _compraRepository
                    .GetRequerimientoAsync(modelo.IdRequerimiento.Value);

                if (requerimiento == null)
                {
                    return ("El requerimiento seleccionado no existe.", 0);
                }

                var estadoRequerimiento =
                    (EstadoRequerimiento)requerimiento.Estado;

                if (estadoRequerimiento == EstadoRequerimiento.Atendido ||
                    !_estadosRequerimiento.CanTransition(
                        estadoRequerimiento, EstadoRequerimiento.Atendido))
                {
                    return ("El requerimiento ya fue atendido o anulado.", 0);
                }
            }

            var lineas = (modelo.Lineas ?? new List<DetalleOrdenVM>())
                .Where(l => l.IdProducto.HasValue || l.Cantidad > 0 || l.PrecioUnitario > 0)
                .ToList();

            if (lineas.Count == 0)
            {
                return ("Ingrese al menos un producto para la orden.", 0);
            }

            if (lineas.Any(l => !l.IdProducto.HasValue || l.IdProducto.Value <= 0 ||
                                l.Cantidad <= 0 || l.PrecioUnitario < 0))
            {
                return ("Cada línea debe tener producto, cantidad y precio válidos.", 0);
            }

            if (lineas.Any(l => TieneMasDeDosDecimales(l.Cantidad) ||
                                TieneMasDeDosDecimales(l.PrecioUnitario)))
            {
                return ("Las cantidades y precios deben tener máximo dos decimales.", 0);
            }

            if (lineas.Select(l => l.IdProducto!.Value).Distinct().Count() != lineas.Count)
            {
                return ("No se puede repetir un producto en la orden.", 0);
            }

            foreach (var linea in lineas)
            {
                var idProducto = linea.IdProducto!.Value;
                var producto = await _compraRepository
                    .GetProductoAsync(idProducto);

                if (producto == null || producto.Estado != 1)
                {
                    return ("Uno de los productos seleccionados no está activo.", 0);
                }

                if (linea.PrecioUnitario == 0)
                {
                    linea.PrecioUnitario = producto.PrecioCosto;
                }
            }

            var orden = new OrdenCompra
            {
                Fecha = DateTime.Now,
                IdRequerimiento = modelo.IdRequerimiento,
                IdProveedor = modelo.IdProveedor,
                IdSede = modelo.IdSede,
                IdUsuario = idUsuario,
                Estado = (int)EstadoOrdenCompra.Pendiente,
                Observacion = modelo.Observacion?.Trim(),
                Detalles = lineas.Select(l => new DetalleOrdenCompra
                {
                    IdProducto = l.IdProducto!.Value,
                    Cantidad = l.Cantidad,
                    PrecioUnitario = l.PrecioUnitario
                }).ToList()
            };

            orden.Total = decimal.Round(
                orden.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario), 2);

            if (requerimiento != null)
            {
                requerimiento.Estado = (int)EstadoRequerimiento.Atendido;
            }

            _compraRepository.AddOrden(orden);

            try
            {
                await _compraRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return ("No se pudo registrar la orden de compra.", 0);
            }

            return (null, orden.IdOrdenCompra);
        }

        public async Task<string?> CambiarEstadoOrdenAsync(
            int idOrdenCompra, EstadoOrdenCompra nuevoEstado)
        {
            if (!Enum.IsDefined(typeof(EstadoOrdenCompra), nuevoEstado))
            {
                return "El estado seleccionado no es válido.";
            }

            if (nuevoEstado == EstadoOrdenCompra.Recibida)
            {
                return "Para recibir la orden use la opción Registrar recepción.";
            }

            var orden = await _compraRepository.GetOrdenAsync(idOrdenCompra);

            if (orden == null)
            {
                return "La orden seleccionada no existe.";
            }

            var estadoActual = (EstadoOrdenCompra)orden.Estado;

            if (!_estadosOrden.CanTransition(estadoActual, nuevoEstado))
            {
                return $"No se puede cambiar de {estadoActual} a {nuevoEstado}.";
            }

            orden.Estado = (int)nuevoEstado;

            await _compraRepository.SaveChangesAsync();

            return null;
        }

        public async Task<RecepcionVM?> ObtenerRecepcionAsync(int idOrdenCompra)
        {
            var orden = await _compraRepository.GetOrdenAsync(idOrdenCompra);

            if (orden == null)
            {
                return null;
            }

            return new RecepcionVM
            {
                IdOrdenCompra = orden.IdOrdenCompra,
                ProveedorNombre = orden.Proveedor?.RazonSocial,
                SedeNombre = orden.Sede?.Nombre,
                Detalles = orden.Detalles.Select(d =>
                {
                    var ingreso = orden.Ingresos.FirstOrDefault(i =>
                        i.IdDetalleOrden == d.IdDetalleOrden);

                    return new RecepcionDetalleVM
                    {
                        IdDetalleOrden = d.IdDetalleOrden,
                        IdProducto = d.IdProducto,
                        ProductoNombre = d.Producto?.Nombre,
                        CantidadOrdenada = d.Cantidad,
                        CantidadRecibida = ingreso?.CantidadRecibida ?? d.Cantidad,
                        CantidadDanada = ingreso?.CantidadDanada ?? 0.00m,
                        Observacion = ingreso?.Observacion
                    };
                }).ToList()
            };
        }

        public async Task<string?> RegistrarRecepcionAsync(
            RecepcionVM modelo, int idUsuario)
        {
            if (!await _compraRepository.UsuarioExisteAsync(idUsuario))
            {
                return "El usuario de la sesión ya no existe.";
            }

            var orden = await _compraRepository.GetOrdenAsync(modelo.IdOrdenCompra);

            if (orden == null)
            {
                return "La orden seleccionada no existe.";
            }

            var estadoActual = (EstadoOrdenCompra)orden.Estado;

            if (estadoActual != EstadoOrdenCompra.EnCamino ||
                !_estadosOrden.CanTransition(
                    estadoActual, EstadoOrdenCompra.Recibida))
            {
                return "La orden debe estar EnCamino para poder recibirla.";
            }

            if (orden.Ingresos.Any())
            {
                return "La orden ya fue recibida anteriormente.";
            }

            if (modelo.Detalles == null || modelo.Detalles.Count == 0)
            {
                return "No se registraron cantidades de recepción.";
            }

            var ingresos = new List<IngresoCompra>();
            var movimientos = new List<MovimientoStockVM>();

            foreach (var detalle in orden.Detalles)
            {
                var recibido = modelo.Detalles.FirstOrDefault(d =>
                    d.IdDetalleOrden == detalle.IdDetalleOrden);

                if (recibido == null)
                {
                    return "Falta indicar la recepción de un producto de la orden.";
                }

                if (recibido.CantidadRecibida < 0 || recibido.CantidadDanada < 0)
                {
                    return "Las cantidades de recepción no pueden ser negativas.";
                }

                if (recibido.CantidadDanada > recibido.CantidadRecibida)
                {
                    return "La cantidad dañada no puede superar la cantidad recibida.";
                }

                if (TieneMasDeDosDecimales(recibido.CantidadRecibida) ||
                    TieneMasDeDosDecimales(recibido.CantidadDanada))
                {
                    return "Las cantidades deben tener máximo dos decimales.";
                }

                var cantidadIngresada = Math.Max(
                    0, recibido.CantidadRecibida - recibido.CantidadDanada);

                ingresos.Add(new IngresoCompra
                {
                    IdOrdenCompra = orden.IdOrdenCompra,
                    IdDetalleOrden = detalle.IdDetalleOrden,
                    IdProducto = detalle.IdProducto,
                    CantidadOrdenada = detalle.Cantidad,
                    CantidadRecibida = recibido.CantidadRecibida,
                    CantidadDanada = recibido.CantidadDanada,
                    CantidadIngresada = cantidadIngresada,
                    Observacion = recibido.Observacion?.Trim(),
                    Fecha = DateTime.Now,
                    IdUsuario = idUsuario
                });

                if (cantidadIngresada > 0)
                {
                    movimientos.Add(new MovimientoStockVM
                    {
                        IdProducto = detalle.IdProducto,
                        IdSede = orden.IdSede,
                        Tipo = (int)TipoMovimientoStock.Ingreso,
                        Cantidad = cantidadIngresada,
                        Referencia = $"OC-{orden.IdOrdenCompra}",
                        Observacion = recibido.Observacion?.Trim()
                    });
                }
            }

            await using var transaccion = await _compraRepository
                .BeginTransactionAsync();

            try
            {
                foreach (var ingreso in ingresos)
                {
                    _compraRepository.AddIngreso(ingreso);
                }

                orden.Estado = (int)EstadoOrdenCompra.Recibida;

                await _compraRepository.SaveChangesAsync();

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

                return "No se pudo registrar la recepción de la orden.";
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region Auxiliares

        public async Task<List<Producto>> ListarProductosAsync()
        {
            return await _compraRepository.GetProductosAsync();
        }

        public async Task<List<Sede>> ListarSedesAsync()
        {
            return await _compraRepository.GetSedesAsync();
        }

        private static bool TieneMasDeDosDecimales(decimal valor)
        {
            return decimal.Round(valor, 2) != valor;
        }

        private static ProveedorVM MapProveedor(Proveedor proveedor)
        {
            return new ProveedorVM
            {
                IdProveedor = proveedor.IdProveedor,
                Ruc = proveedor.Ruc,
                RazonSocial = proveedor.RazonSocial,
                Contacto = proveedor.Contacto,
                Telefono = proveedor.Telefono,
                Correo = proveedor.Correo,
                Direccion = proveedor.Direccion,
                Activo = proveedor.Activo
            };
        }

        private static RequerimientoVM MapRequerimiento(
            RequerimientoCompra requerimiento, bool incluirLineas)
        {
            return new RequerimientoVM
            {
                IdRequerimiento = requerimiento.IdRequerimiento,
                Fecha = requerimiento.Fecha,
                IdSede = requerimiento.IdSede,
                SedeNombre = requerimiento.Sede?.Nombre,
                Estado = requerimiento.Estado,
                Observacion = requerimiento.Observacion,
                Lineas = incluirLineas
                    ? requerimiento.Detalles.Select(d =>
                        new DetalleRequerimientoVM
                        {
                            IdProducto = d.IdProducto,
                            ProductoNombre = d.Producto?.Nombre,
                            Cantidad = d.Cantidad
                        }).ToList()
                    : new List<DetalleRequerimientoVM>()
            };
        }

        private static OrdenCompraVM MapOrden(OrdenCompra orden)
        {
            return new OrdenCompraVM
            {
                IdOrdenCompra = orden.IdOrdenCompra,
                Fecha = orden.Fecha,
                IdRequerimiento = orden.IdRequerimiento,
                IdProveedor = orden.IdProveedor,
                ProveedorNombre = orden.Proveedor?.RazonSocial,
                IdSede = orden.IdSede,
                SedeNombre = orden.Sede?.Nombre,
                Estado = orden.Estado,
                Observacion = orden.Observacion,
                Lineas = orden.Detalles.Select(d => new DetalleOrdenVM
                {
                    IdDetalleOrden = d.IdDetalleOrden,
                    IdProducto = d.IdProducto,
                    ProductoNombre = d.Producto?.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                }).ToList(),
                Ingresos = orden.Ingresos.Select(i => new RecepcionDetalleVM
                {
                    IdDetalleOrden = i.IdDetalleOrden,
                    IdProducto = i.IdProducto,
                    ProductoNombre = orden.Detalles
                        .FirstOrDefault(d => d.IdDetalleOrden == i.IdDetalleOrden)
                        ?.Producto?.Nombre,
                    CantidadOrdenada = i.CantidadOrdenada,
                    CantidadRecibida = i.CantidadRecibida,
                    CantidadDanada = i.CantidadDanada,
                    Observacion = i.Observacion
                }).ToList()
            };
        }

        #endregion
    }
}
