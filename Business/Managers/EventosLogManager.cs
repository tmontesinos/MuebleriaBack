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
    public class EventosLogManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(EventosLogManager));
        private readonly EventosLogRepositorio repositorio;

        public EventosLogManager()
        {
            repositorio = new EventosLogRepositorio();
        }

        public bool RegistrarEvento(int idUsuario, string accion, string modulo, string descripcion, 
            string datosAnteriores = null, string datosNuevos = null, string ipAddress = null, 
            string userAgent = null, Logs log = null)
        {
            try
            {
                var evento = new EventosLog
                {
                    idUsuario = idUsuario,
                    accion = accion,
                    modulo = modulo,
                    descripcion = descripcion,
                    datosAnteriores = datosAnteriores,
                    datosNuevos = datosNuevos,
                    ipAddress = ipAddress,
                    userAgent = userAgent,
                    userLog = log?.userLog ?? "Sistema",
                    fechaLog = log?.fechaLog ?? DateTime.Now
                };

                var resultado = repositorio.Insertar(evento);
                if (resultado > 0)
                {
                    log4.Info($"Evento registrado exitosamente. ID: {resultado}");
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al registrar evento: {ex.Message}", ex);
                return false;
            }
        }

        public List<EventosLog> ObtenerEventosPorUsuario(int idUsuario)
        {
            try
            {
                return repositorio.ObtenerPorUsuario(idUsuario);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener eventos del usuario {idUsuario}: {ex.Message}", ex);
                return new List<EventosLog>();
            }
        }

        public List<EventosLog> ObtenerEventosPorModulo(string modulo)
        {
            try
            {
                return repositorio.ObtenerPorModulo(modulo);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener eventos del módulo {modulo}: {ex.Message}", ex);
                return new List<EventosLog>();
            }
        }

        public List<EventosLog> ObtenerEventosPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                return repositorio.ObtenerPorFecha(fechaInicio, fechaFin);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener eventos por fecha: {ex.Message}", ex);
                return new List<EventosLog>();
            }
        }

        public List<EventosLog> ObtenerEventosPorAccion(string accion)
        {
            try
            {
                return repositorio.ObtenerPorAccion(accion);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener eventos por acción {accion}: {ex.Message}", ex);
                return new List<EventosLog>();
            }
        }

        public List<EventosLog> ObtenerTodos()
        {
            try
            {
                return repositorio.ObtenerTodos();
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los eventos: {ex.Message}", ex);
                return new List<EventosLog>();
            }
        }

        public EventosLog Obtener(int id)
        {
            try
            {
                return repositorio.Obtener(id);
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener evento {id}: {ex.Message}", ex);
                return null;
            }
        }
    }
}
