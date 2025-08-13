using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class VentaDetalleRepositorio
    {
        private readonly ApplicationContext context;
        
        public VentaDetalleRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<VentaDetalle> ObtenerTodos()
        {
            List<VentaDetalle> respuesta = new List<VentaDetalle>();
            try
            {
                respuesta = context.VentaDetalle.Where(item => !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public VentaDetalle Obtener(int id)
        {
            VentaDetalle respuesta = null;
            try
            {
                respuesta = context.VentaDetalle.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<VentaDetalle> ObtenerPorVenta(int idVenta)
        {
            List<VentaDetalle> respuesta = new List<VentaDetalle>();
            try
            {
                respuesta = context.VentaDetalle.Where(item => 
                    item.idVenta.Equals(idVenta) && 
                    !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<VentaDetalle> ObtenerPorProducto(int idProducto)
        {
            List<VentaDetalle> respuesta = new List<VentaDetalle>();
            try
            {
                respuesta = context.VentaDetalle.Where(item => 
                    item.idProducto.Equals(idProducto) && 
                    !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(VentaDetalle datos)
        {
            int respuesta = 0;
            try
            {
                context.VentaDetalle.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(VentaDetalle datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.VentaDetalle.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.idVenta = datos.idVenta;
                    generado.idProducto = datos.idProducto;
                    generado.cantidad = datos.cantidad;
                    generado.precioUnitario = datos.precioUnitario;
                    generado.subtotal = datos.subtotal;
                    generado.descuento = datos.descuento;
                    generado.total = datos.total;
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
                var generado = context.VentaDetalle.Where(item => item.Id.Equals(id)).FirstOrDefault();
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

        public bool EliminarPorVenta(int idVenta)
        {
            bool respuesta = false;
            try
            {
                var detalles = context.VentaDetalle.Where(item => item.idVenta.Equals(idVenta)).ToList();
                foreach (var detalle in detalles)
                {
                    detalle.IsDeleted = true;
                    detalle.userLog = "Sistema";
                    detalle.fechaLog = DateTime.Now;
                }
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
    }
}
