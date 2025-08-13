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
    public class StockController : ApiController
    {
        private readonly StockMovimientosManager service;
        private const string path = "stock/";
        
        public StockController()
        {
            service = new StockMovimientosManager();
        }

        /// <summary>
        /// Obtiene el stock actual de un producto
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <returns>Stock actual</returns>
        [HttpGet]
        [Route(path + "stock-actual/{idProducto}")]
        public HttpResponseMessage ObtenerStockActual(int idProducto)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerStockActual(idProducto);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Verifica si hay stock disponible para un producto
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <param name="cantidad">Cantidad solicitada</param>
        /// <returns>True si hay stock disponible</returns>
        [HttpGet]
        [Route(path + "verificar-disponibilidad/{idProducto}/{cantidad}")]
        public HttpResponseMessage VerificarDisponibilidad(int idProducto, int cantidad)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.VerificarStockDisponible(idProducto, cantidad);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene movimientos de stock por producto
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <returns>Lista de movimientos</returns>
        [HttpGet]
        [Route(path + "movimientos-producto/{idProducto}")]
        public HttpResponseMessage ObtenerMovimientosPorProducto(int idProducto)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerMovimientosPorProducto(idProducto);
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
        /// Obtiene movimientos de stock por fecha
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio</param>
        /// <param name="fechaFin">Fecha de fin</param>
        /// <returns>Lista de movimientos</returns>
        [HttpGet]
        [Route(path + "movimientos-fecha")]
        public HttpResponseMessage ObtenerMovimientosPorFecha([FromUri] DateTime fechaInicio, [FromUri] DateTime fechaFin)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerMovimientosPorFecha(fechaInicio, fechaFin);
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
        /// Obtiene movimientos de stock por venta
        /// </summary>
        /// <param name="idVenta">ID de la venta</param>
        /// <returns>Lista de movimientos</returns>
        [HttpGet]
        [Route(path + "movimientos-venta/{idVenta}")]
        public HttpResponseMessage ObtenerMovimientosPorVenta(int idVenta)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerMovimientosPorVenta(idVenta);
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
        /// Obtiene movimientos de stock por factura
        /// </summary>
        /// <param name="idFactura">ID de la factura</param>
        /// <returns>Lista de movimientos</returns>
        [HttpGet]
        [Route(path + "movimientos-factura/{idFactura}")]
        public HttpResponseMessage ObtenerMovimientosPorFactura(int idFactura)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerMovimientosPorFactura(idFactura);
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
    }
}
