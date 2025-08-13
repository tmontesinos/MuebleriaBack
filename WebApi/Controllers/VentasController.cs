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
    public class VentasController : ApiController
    {
        private readonly VentasManager service;
        private const string path = "ventas/";
        
        public VentasController()
        {
            service = new VentasManager();
        }

        /// <summary>
        /// Obtiene una venta por su ID
        /// </summary>
        /// <param name="id">ID de la venta</param>
        /// <returns>Venta encontrada</returns>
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
        /// Obtiene todas las ventas
        /// </summary>
        /// <returns>Lista de todas las ventas</returns>
        [HttpGet]
        [Route(path + "obtener-todas")]
        public HttpResponseMessage ObtenerTodas()
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerTodas();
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
        /// Obtiene ventas por sucursal
        /// </summary>
        /// <param name="sucursal">Sucursal (PINO o MELAMINA)</param>
        /// <returns>Lista de ventas de la sucursal</returns>
        [HttpGet]
        [Route(path + "obtener-por-sucursal/{sucursal}")]
        public HttpResponseMessage ObtenerPorSucursal(string sucursal)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPorSucursal(sucursal);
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
        /// Genera una nueva venta
        /// </summary>
        /// <param name="datos">Datos de la venta a generar</param>
        /// <returns>Resultado de la generación</returns>
        [HttpPost]
        [Route(path + "generar")]
        public HttpResponseMessage Generar([FromBody] VentaDTO datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Generar(datos);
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

        /// <summary>
        /// Cancela una venta
        /// </summary>
        /// <param name="datos">Datos para la cancelación</param>
        /// <returns>Resultado de la cancelación</returns>
        [HttpPost]
        [Route(path + "cancelar")]
        public HttpResponseMessage Cancelar([FromBody] ActualizarEstados datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Cancelar(datos.id, new Logs { userLog = "Sistema", fechaLog = DateTime.Now });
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

        /// <summary>
        /// Actualiza el estado de una venta
        /// </summary>
        /// <param name="datos">Datos para actualizar el estado</param>
        /// <returns>Resultado de la actualización</returns>
        [HttpPost]
        [Route(path + "actualizar-estado")]
        public HttpResponseMessage ActualizarEstado([FromBody] ActualizarEstados datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                // Determinar el nuevo estado basado en isdelete
                string nuevoEstado = datos.isdelete ? "CANCELADA" : "COMPLETADA";
                
                var proceso = service.ActualizarEstado(datos.id, nuevoEstado, new Logs { userLog = "Sistema", fechaLog = DateTime.Now });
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
