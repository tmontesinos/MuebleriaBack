using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class StockMovimientosRepositorio
    {
        private readonly ApplicationContext context;
        
        public StockMovimientosRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<StockMovimientos> ObtenerTodos()
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => !item.IsDeleted).OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public StockMovimientos Obtener(int id)
        {
            StockMovimientos respuesta = null;
            try
            {
                respuesta = context.StockMovimientos.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<StockMovimientos> ObtenerPorProducto(int idProducto)
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => item.idProducto.Equals(idProducto) && !item.IsDeleted)
                    .OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<StockMovimientos> ObtenerPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => 
                    item.Fecha >= fechaInicio && 
                    item.Fecha <= fechaFin && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<StockMovimientos> ObtenerPorVenta(int idVenta)
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => 
                    item.idVenta.Equals(idVenta) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<StockMovimientos> ObtenerPorFactura(int idFactura)
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => 
                    item.idFactura.Equals(idFactura) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<StockMovimientos> ObtenerPorTipoMovimiento(int idTipoMovimiento)
        {
            List<StockMovimientos> respuesta = new List<StockMovimientos>();
            try
            {
                respuesta = context.StockMovimientos.Where(item => 
                    item.idTipoMovimiento.Equals(idTipoMovimiento) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.Fecha).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(StockMovimientos datos)
        {
            int respuesta = 0;
            try
            {
                context.StockMovimientos.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(StockMovimientos datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.StockMovimientos.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.idProducto = datos.idProducto;
                    generado.idTipoMovimiento = datos.idTipoMovimiento;
                    generado.Cantidad = datos.Cantidad;
                    generado.Fecha = datos.Fecha;
                    generado.motivo = datos.motivo;
                    generado.idVenta = datos.idVenta;
                    generado.idFactura = datos.idFactura;
                    generado.userLog = datos.userLog;
                    generado.fechaLog = datos.fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.StockMovimientos.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.IsDeleted = isdelete;
                    generado.userLog = userLog;
                    generado.fechaLog = fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
    }
}
