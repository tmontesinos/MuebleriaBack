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
    public class FacturaController : ApiController
    {
        private readonly FacturasManager service;
        private const string path = "facturas/";
        
        public FacturaController()
        {
            service = new FacturasManager();
        }

        /// <summary>
        /// Obtiene una factura por su ID
        /// </summary>
        /// <param name="id">ID de la factura</param>
        /// <returns>Factura encontrada</returns>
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
        /// Genera una nueva factura con integración a TuFacturaApp
        /// </summary>
        /// <param name="datos">Datos de la factura a generar</param>
        /// <returns>Resultado de la generación</returns>
        [HttpPost]
        [Route(path + "generar")]
        public HttpResponseMessage Generar([FromBody] FacturaDTO datos)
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
        /// Cancela una factura con integración a TuFacturaApp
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
                var proceso = service.Cancelar(datos);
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
        /// Actualiza el estado de una factura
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
                // Obtener el estado actual de la factura para determinar el nuevo estado
                var factura = service.Obtener(datos.id);
                if (factura == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.NotFound, "Factura no encontrada");
                    return respuesta;
                }

                // Determinar el nuevo estado basado en isdelete
                int nuevoEstado = datos.isdelete ? 3 : 1; // 3 = Cancelado, 1 = Activo (ajustar según los estados del sistema)
                
                var proceso = service.ActualizarEstadoFactura(datos.id, nuevoEstado, datos.log);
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
        /// Sincroniza el estado de una factura con TuFacturaApp
        /// </summary>
        /// <param name="id">ID de la factura a sincronizar</param>
        /// <returns>Resultado de la sincronización</returns>
        [HttpPost]
        [Route(path + "sincronizar-estado/{id}")]
        public HttpResponseMessage SincronizarEstado(int id)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.SincronizarEstadoConTuFacturaApp(id);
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
        /// Obtiene el estado de una factura en TuFacturaApp
        /// </summary>
        /// <param name="id">ID de la factura</param>
        /// <returns>Estado de la factura en TuFacturaApp</returns>
        [HttpGet]
        [Route(path + "estado-tufacturaapp/{id}")]
        public HttpResponseMessage ObtenerEstadoTuFacturaApp(int id)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                TuFacturaAppManager tuFacturaApp = new TuFacturaAppManager();
                var proceso = tuFacturaApp.ConsultarEstado(id);
                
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
        /// Obtiene información de una factura para generar nota de crédito
        /// </summary>
        /// <param name="id">ID de la factura</param>
        /// <returns>Datos para generar nota de crédito</returns>
        [HttpGet]
        [Route(path + "datos-nota-credito/{id}")]
        public HttpResponseMessage ObtenerDatosNotaCredito(int id)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ArmarNotaDeCredito(id, new Logs { userLog = "Sistema", fechaLog = DateTime.Now });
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
        /// Obtiene el prefijo de nota de crédito para un tipo de factura
        /// </summary>
        /// <param name="prefijo">Prefijo de la factura</param>
        /// <returns>Prefijo de la nota de crédito correspondiente</returns>
        [HttpGet]
        [Route(path + "prefijo-nota-credito/{prefijo}")]
        public HttpResponseMessage ObtenerPrefijoNotaCredito(string prefijo)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPrefijoNotaCredito(prefijo);
                if (!string.IsNullOrEmpty(proceso))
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
