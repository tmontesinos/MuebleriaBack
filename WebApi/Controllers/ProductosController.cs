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
using Entities.Entidades;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using log4net;

namespace WebApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ProductosController : ApiController
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(ProductosController));
        private readonly ProductosManager service;
        private const string path = "productos/";

        public ProductosController()
        {
            service = new ProductosManager();
        }

        [HttpGet]
        [Route(path + "obtener-todos")]
        public HttpResponseMessage ObtenerTodos()
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info("Obteniendo todos los productos");
                var productos = service.ObtenerTodos();
                respuesta = Request.CreateResponse(HttpStatusCode.OK, productos);
                log4.Info($"Productos obtenidos exitosamente: {productos.Count}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los productos: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpGet]
        [Route(path + "obtener/{id}")]
        public HttpResponseMessage Obtener([FromUri] int id)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Obteniendo producto con ID: {id}");
                var producto = service.Obtener(id);
                if (producto != null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, producto);
                    log4.Info($"Producto {id} obtenido exitosamente");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.NotFound, "Producto no encontrado");
                    log4.Warn($"Producto {id} no encontrado");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener producto {id}: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpGet]
        [Route(path + "obtener-por-codigo/{codigo}")]
        public HttpResponseMessage ObtenerPorCodigo([FromUri] string codigo)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Obteniendo producto con código: {codigo}");
                var producto = service.ObtenerPorCodigo(codigo);
                if (producto != null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, producto);
                    log4.Info($"Producto con código {codigo} obtenido exitosamente");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.NotFound, "Producto no encontrado");
                    log4.Warn($"Producto con código {codigo} no encontrado");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener producto por código {codigo}: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpGet]
        [Route(path + "obtener-por-categoria/{idCategoria}")]
        public HttpResponseMessage ObtenerPorCategoria([FromUri] int idCategoria)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Obteniendo productos por categoría: {idCategoria}");
                var productos = service.ObtenerPorCategoria(idCategoria);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, productos);
                log4.Info($"Productos por categoría {idCategoria} obtenidos exitosamente: {productos.Count}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener productos por categoría {idCategoria}: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpGet]
        [Route(path + "obtener-con-stock-bajo/{stockMinimo?}")]
        public HttpResponseMessage ObtenerConStockBajo([FromUri] int stockMinimo = 10)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Obteniendo productos con stock bajo (mínimo: {stockMinimo})");
                var productos = service.ObtenerConStockBajo(stockMinimo);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, productos);
                log4.Info($"Productos con stock bajo obtenidos exitosamente: {productos.Count}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener productos con stock bajo: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpPost]
        [Route(path + "nuevo")]
        public HttpResponseMessage Insertar([FromBody] Productos datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Insertando nuevo producto: {datos.nombre}");
                
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Datos del producto no pueden ser nulos");
                    return respuesta;
                }

                var resultado = service.Insertar(datos);
                if (resultado)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.Created, "Producto creado exitosamente");
                    log4.Info($"Producto {datos.nombre} insertado exitosamente");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo crear el producto");
                    log4.Warn($"No se pudo insertar el producto {datos.nombre}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar producto: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpPost]
        [Route(path + "editar")]
        public HttpResponseMessage Editar([FromBody] Productos datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                log4.Info($"Editando producto: {datos.Id}");
                
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Datos del producto no pueden ser nulos");
                    return respuesta;
                }

                var resultado = service.Editar(datos);
                if (resultado)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, "Producto actualizado exitosamente");
                    log4.Info($"Producto {datos.Id} actualizado exitosamente");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar el producto");
                    log4.Warn($"No se pudo actualizar el producto {datos.Id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar producto: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpPost]
        [Route(path + "actualizar-stock")]
        public HttpResponseMessage ActualizarStock([FromBody] dynamic datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                int id = datos.id;
                int nuevoStock = datos.nuevoStock;
                string userLog = datos.userLog;
                
                log4.Info($"Actualizando stock del producto {id} a {nuevoStock}");
                
                var resultado = service.ActualizarStock(id, nuevoStock, userLog, DateTime.Now);
                if (resultado)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, "Stock actualizado exitosamente");
                    log4.Info($"Stock del producto {id} actualizado exitosamente a {nuevoStock}");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar el stock");
                    log4.Warn($"No se pudo actualizar el stock del producto {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar stock: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        [HttpPost]
        [Route(path + "actualizar-estado")]
        public HttpResponseMessage ActualizarEstado([FromBody] dynamic datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                int id = datos.id;
                bool isdelete = datos.isdelete;
                string userLog = datos.userLog;
                
                log4.Info($"Actualizando estado del producto {id} a IsDeleted: {isdelete}");
                
                var resultado = service.ActualizarEstado(id, isdelete, userLog, DateTime.Now);
                if (resultado)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, "Estado actualizado exitosamente");
                    log4.Info($"Estado del producto {id} actualizado exitosamente");
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar el estado");
                    log4.Warn($"No se pudo actualizar el estado del producto {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado: {ex.Message}", ex);
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }
    }
}