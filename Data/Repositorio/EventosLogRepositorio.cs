using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class EventosLogRepositorio
    {
        private readonly ApplicationContext context;
        
        public EventosLogRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<EventosLog> ObtenerTodos()
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => !item.IsDeleted).OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public EventosLog Obtener(int id)
        {
            EventosLog respuesta = null;
            try
            {
                respuesta = context.EventosLog.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorUsuario(int idUsuario)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.idUsuario.Equals(idUsuario) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorModulo(string modulo)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.modulo.Equals(modulo) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorAccion(string accion)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.accion.Equals(accion) && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.fechaLog >= fechaInicio && 
                    item.fechaLog <= fechaFin && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorUsuarioYFecha(int idUsuario, DateTime fechaInicio, DateTime fechaFin)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.idUsuario.Equals(idUsuario) &&
                    item.fechaLog >= fechaInicio && 
                    item.fechaLog <= fechaFin && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<EventosLog> ObtenerPorModuloYFecha(string modulo, DateTime fechaInicio, DateTime fechaFin)
        {
            List<EventosLog> respuesta = new List<EventosLog>();
            try
            {
                respuesta = context.EventosLog.Where(item => 
                    item.modulo.Equals(modulo) &&
                    item.fechaLog >= fechaInicio && 
                    item.fechaLog <= fechaFin && 
                    !item.IsDeleted)
                    .OrderByDescending(item => item.fechaLog).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(EventosLog datos)
        {
            int respuesta = 0;
            try
            {
                context.EventosLog.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(EventosLog datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.EventosLog.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.idUsuario = datos.idUsuario;
                    generado.accion = datos.accion;
                    generado.modulo = datos.modulo;
                    generado.descripcion = datos.descripcion;
                    generado.datosAnteriores = datos.datosAnteriores;
                    generado.datosNuevos = datos.datosNuevos;
                    generado.ipAddress = datos.ipAddress;
                    generado.userAgent = datos.userAgent;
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
                var generado = context.EventosLog.Where(item => item.Id.Equals(id)).FirstOrDefault();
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

        public bool LimpiarLogsAntiguos(DateTime fechaLimite)
        {
            bool respuesta = false;
            try
            {
                var logsAntiguos = context.EventosLog.Where(item => 
                    item.fechaLog < fechaLimite && 
                    !item.IsDeleted).ToList();
                
                foreach (var log in logsAntiguos)
                {
                    log.IsDeleted = true;
                    log.userLog = "Sistema";
                    log.fechaLog = DateTime.Now;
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
