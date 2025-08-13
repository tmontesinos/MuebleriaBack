using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Mvc;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;
using Business.Managers;
using Business.Entidades;
using Entities.Entidades;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;

namespace WebApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class EventosLogController : ApiController
    {
        private readonly EventosLogManager service;
        private const string path = "eventos-log/";
        
        public EventosLogController()
        {
            service = new EventosLogManager();
        }

        /// <summary>
        /// Obtiene todos los eventos de log
        /// </summary>
        /// <returns>Lista de todos los eventos</returns>
        [HttpGet]
        [Route(path + "obtener-todos")]
        public HttpResponseMessage ObtenerTodos()
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerTodos();
                if (proceso.Count > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene un evento por su ID
        /// </summary>
        /// <param name="id">ID del evento</param>
        /// <returns>Evento encontrado</returns>
        [HttpGet]
        [Route(path + "obtener/{id}")]
        public HttpResponseMessage Obtener(int id)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Obtener(id);
                if (proceso != null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene eventos por usuario
        /// </summary>
        /// <param name="idUsuario">ID del usuario</param>
        /// <returns>Lista de eventos del usuario</returns>
        [HttpGet]
        [Route(path + "obtener-por-usuario/{idUsuario}")]
        public HttpResponseMessage ObtenerPorUsuario(int idUsuario)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerEventosPorUsuario(idUsuario);
                if (proceso.Count > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene eventos por módulo
        /// </summary>
        /// <param name="modulo">Nombre del módulo</param>
        /// <returns>Lista de eventos del módulo</returns>
        [HttpGet]
        [Route(path + "obtener-por-modulo/{modulo}")]
        public HttpResponseMessage ObtenerPorModulo(string modulo)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerEventosPorModulo(modulo);
                if (proceso.Count > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene eventos por fecha
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio</param>
        /// <param name="fechaFin">Fecha de fin</param>
        /// <returns>Lista de eventos en el rango de fechas</returns>
        [HttpGet]
        [Route(path + "obtener-por-fecha")]
        public HttpResponseMessage ObtenerPorFecha([FromUri] DateTime fechaInicio, [FromUri] DateTime fechaFin)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerEventosPorFecha(fechaInicio, fechaFin);
                if (proceso.Count > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene eventos por acción
        /// </summary>
        /// <param name="accion">Tipo de acción</param>
        /// <returns>Lista de eventos de la acción</returns>
        [HttpGet]
        [Route(path + "obtener-por-accion/{accion}")]
        public HttpResponseMessage ObtenerPorAccion(string accion)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerEventosPorAccion(accion);
                if (proceso.Count > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Registra un nuevo evento
        /// </summary>
        /// <param name="datos">Datos del evento a registrar</param>
        /// <returns>Resultado del registro</returns>
        [HttpPost]
        [Route(path + "registrar")]
        public HttpResponseMessage Registrar([FromBody] EventosLog datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.RegistrarEvento(
                    datos.idUsuario, 
                    datos.accion, 
                    datos.modulo, 
                    datos.descripcion, 
                    datos.datosAnteriores, 
                    datos.datosNuevos, 
                    datos.ipAddress, 
                    datos.userAgent,
                    new Logs { userLog = "Sistema", fechaLog = DateTime.Now }
                );
                
                if (proceso)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }
    }
}
