using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;
using Business.Entidades;
using Data.Repositorio;
using log4net;

namespace Business.Managers
{
    public class VentasManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(VentasManager));
        private readonly VentasRepositorio repositorio;
        private readonly VentaDetalleRepositorio detalleRepositorio;
        private readonly ProductosManager productosManager;
        private readonly StockMovimientosManager stockManager;

        public VentasManager()
        {
            repositorio = new VentasRepositorio();
            detalleRepositorio = new VentaDetalleRepositorio();
            productosManager = new ProductosManager();
            stockManager = new StockMovimientosManager();
        }

        public bool Generar(VentaDTO datos)
        {
            try
            {
                log4.Info($"Iniciando generación de venta para cliente {datos.idCliente}");
                DateTime fechaInicio = DateTime.Now;

                // Crear la venta
                var venta = new Ventas
                {
                    idCliente = datos.idCliente,
                    idUsuario = datos.idUsuario,
                    idMedioPago = datos.idMedioPago,
                    fechaVenta = datos.fechaVenta,
                    totalVenta = datos.totalVenta,
                    estadoVenta = datos.estadoVenta,
                    sucursal = datos.sucursal,
                    observaciones = datos.observaciones,
                    userLog = datos.log?.userLog ?? "Sistema",
                    fechaLog = datos.log?.fechaLog ?? DateTime.Now
                };

                var ventaId = repositorio.Insertar(venta);
                if (ventaId <= 0)
                {
                    log4.Error("Error al insertar la venta");
                    return false;
                }

                // Insertar detalles
                foreach (var detalle in datos.detalle)
                {
                    var ventaDetalle = new VentaDetalle
                    {
                        idVenta = ventaId,
                        idProducto = detalle.idProducto,
                        cantidad = detalle.cantidad,
                        precioUnitario = detalle.precioUnitario,
                        subtotal = detalle.precioUnitario * detalle.cantidad,
                        descuento = detalle.descuento,
                        total = detalle.total,
                        userLog = datos.log?.userLog ?? "Sistema",
                        fechaLog = datos.log?.fechaLog ?? DateTime.Now
                    };

                    detalleRepositorio.Insertar(ventaDetalle);

                    // Actualizar stock
                    stockManager.RegistrarMovimiento(detalle.idProducto, detalle.cantidad, "SALIDA", 
                        $"Venta #{ventaId}", ventaId, null, datos.log);
                }

                var duracion = DateTime.Now - fechaInicio;
                log4.Info($"Venta generada exitosamente. ID: {ventaId}. Duración: {duracion.TotalMilliseconds}ms");
                return true;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al generar venta: {ex.Message}", ex);
                return false;
            }
        }

        public Ventas Obtener(int id)
        {
            try
            {
                return repositorio.Obtener(id);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener venta {id}: {ex.Message}", ex);
                return null;
            }
        }

        public List<Ventas> ObtenerTodas()
        {
            try
            {
                return repositorio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todas las ventas: {ex.Message}", ex);
                return new List<Ventas>();
            }
        }

        public List<Ventas> ObtenerPorSucursal(string sucursal)
        {
            try
            {
                return repositorio.ObtenerPorSucursal(sucursal);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener ventas por sucursal {sucursal}: {ex.Message}", ex);
                return new List<Ventas>();
            }
        }

        public bool Cancelar(int idVenta, Logs log)
        {
            try
            {
                log4.Info($"Iniciando cancelación de venta {idVenta}");
                
                var venta = repositorio.Obtener(idVenta);
                if (venta == null)
                {
                    log4.Error($"Venta {idVenta} no encontrada");
                    return false;
                }

                if (venta.estadoVenta == "CANCELADA")
                {
                    log4.Warn($"Venta {idVenta} ya está cancelada");
                    return true;
                }

                // Obtener detalles para restaurar stock
                var detalles = detalleRepositorio.ObtenerPorVenta(idVenta);
                foreach (var detalle in detalles)
                {
                    stockManager.RegistrarMovimiento(detalle.idProducto, detalle.cantidad, "ENTRADA", 
                        $"Cancelación venta #{idVenta}", null, null, log);
                }

                // Actualizar estado de la venta
                venta.estadoVenta = "CANCELADA";
                venta.userLog = log?.userLog ?? "Sistema";
                venta.fechaLog = log?.fechaLog ?? DateTime.Now;

                var resultado = repositorio.Actualizar(venta);
                log4.Info($"Venta {idVenta} cancelada exitosamente");
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al cancelar venta {idVenta}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int idVenta, string nuevoEstado, Logs log)
        {
            try
            {
                var venta = repositorio.Obtener(idVenta);
                if (venta == null)
                {
                    log4.Error($"Venta {idVenta} no encontrada");
                    return false;
                }

                venta.estadoVenta = nuevoEstado;
                venta.userLog = log?.userLog ?? "Sistema";
                venta.fechaLog = log?.fechaLog ?? DateTime.Now;

                return repositorio.Actualizar(venta);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de venta {idVenta}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
