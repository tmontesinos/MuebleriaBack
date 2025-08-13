using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class VentasRepositorio
    {
        private readonly ApplicationContext context;
        
        public VentasRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<Ventas> ObtenerTodos()
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => !item.IsDeleted).OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Ventas Obtener(int id)
        {
            Ventas respuesta = null;
            try
            {
                respuesta = context.Ventas.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Ventas> ObtenerPorSucursal(string sucursal)
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => 
                    item.sucursal.Equals(sucursal) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Ventas> ObtenerPorCliente(int idCliente)
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => 
                    item.idCliente.Equals(idCliente) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Ventas> ObtenerPorUsuario(int idUsuario)
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => 
                    item.idUsuario.Equals(idUsuario) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Ventas> ObtenerPorEstado(string estadoVenta)
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => 
                    item.estadoVenta.Equals(estadoVenta) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Ventas> ObtenerPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            List<Ventas> respuesta = new List<Ventas>();
            try
            {
                respuesta = context.Ventas.Where(item => 
                    item.fechaVenta >= fechaInicio && 
                    item.fechaVenta <= fechaFin && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaVenta).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(Ventas datos)
        {
            int respuesta = 0;
            try
            {
                context.Ventas.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(Ventas datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Ventas.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.idCliente = datos.idCliente;
                    generado.idUsuario = datos.idUsuario;
                    generado.idMedioPago = datos.idMedioPago;
                    generado.fechaVenta = datos.fechaVenta;
                    generado.totalVenta = datos.totalVenta;
                    generado.estadoVenta = datos.estadoVenta;
                    generado.sucursal = datos.sucursal;
                    generado.observaciones = datos.observaciones;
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

        public bool ActualizarEstado(int id, string nuevoEstado, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Ventas.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.estadoVenta = nuevoEstado;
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

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Ventas.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
