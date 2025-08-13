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
    public class StockMovimientosManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(StockMovimientosManager));
        private readonly StockMovimientosRepositorio repositorio;
        private readonly ProductosManager productosManager;

        public StockMovimientosManager()
        {
            repositorio = new StockMovimientosRepositorio();
            productosManager = new ProductosManager();
        }

        public bool RegistrarMovimiento(int idProducto, int cantidad, string tipoMovimiento, 
            string motivo, int? idVenta = null, int? idFactura = null, Logs log = null)
        {
            try
            {
                log4.Info($"Registrando movimiento de stock: Producto {idProducto}, Cantidad {cantidad}, Tipo {tipoMovimiento}");

                var movimiento = new StockMovimientos
                {
                    idProducto = idProducto,
                    idTipoMovimiento = tipoMovimiento == "ENTRADA" ? 1 : 2, // 1=ENTRADA, 2=SALIDA
                    Cantidad = cantidad,
                    Fecha = DateTime.Now,
                    motivo = motivo,
                    idVenta = idVenta,
                    idFactura = idFactura,
                    userLog = log?.userLog ?? "Sistema",
                    fechaLog = log?.fechaLog ?? DateTime.Now
                };

                var resultado = repositorio.Insertar(movimiento);
                if (resultado > 0)
                {
                    // Actualizar stock del producto
                    ActualizarStockProducto(idProducto, cantidad, tipoMovimiento);
                    log4.Info($"Movimiento de stock registrado exitosamente. ID: {resultado}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al registrar movimiento de stock: {ex.Message}", ex);
                return false;
            }
        }

        private void ActualizarStockProducto(int idProducto, int cantidad, string tipoMovimiento)
        {
            try
            {
                var producto = productosManager.Obtener(idProducto);
                if (producto != null)
                {
                    if (tipoMovimiento == "ENTRADA")
                    {
                        producto.stock += cantidad;
                    }
                    else if (tipoMovimiento == "SALIDA")
                    {
                        producto.stock -= cantidad;
                        if (producto.stock < 0)
                        {
                            producto.stock = 0; // No permitir stock negativo
                        }
                    }

                    productosManager.Editar(producto);
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar stock del producto {idProducto}: {ex.Message}", ex);
            }
        }

        public List<StockMovimientos> ObtenerMovimientosPorProducto(int idProducto)
        {
            try
            {
                return repositorio.ObtenerPorProducto(idProducto);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener movimientos del producto {idProducto}: {ex.Message}", ex);
                return new List<StockMovimientos>();
            }
        }

        public List<StockMovimientos> ObtenerMovimientosPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                return repositorio.ObtenerPorFecha(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener movimientos por fecha: {ex.Message}", ex);
                return new List<StockMovimientos>();
            }
        }

        public List<StockMovimientos> ObtenerMovimientosPorVenta(int idVenta)
        {
            try
            {
                return repositorio.ObtenerPorVenta(idVenta);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener movimientos de la venta {idVenta}: {ex.Message}", ex);
                return new List<StockMovimientos>();
            }
        }

        public List<StockMovimientos> ObtenerMovimientosPorFactura(int idFactura)
        {
            try
            {
                return repositorio.ObtenerPorFactura(idFactura);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener movimientos de la factura {idFactura}: {ex.Message}", ex);
                return new List<StockMovimientos>();
            }
        }

        public int ObtenerStockActual(int idProducto)
        {
            try
            {
                var producto = productosManager.Obtener(idProducto);
                return producto?.stock ?? 0;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener stock actual del producto {idProducto}: {ex.Message}", ex);
                return 0;
            }
        }

        public bool VerificarStockDisponible(int idProducto, int cantidad)
        {
            try
            {
                var stockActual = ObtenerStockActual(idProducto);
                return stockActual >= cantidad;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al verificar stock disponible del producto {idProducto}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
