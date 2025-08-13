using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using Business.Managers;
using Entities.Entidades;
using Business.Entidades;

namespace WebApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class SucursalesController : ApiController
    {
        private readonly SucursalesManager service;
        private const string path = "sucursales/";
        
        public SucursalesController()
        {
            service = new SucursalesManager();
        }

        /// <summary>
        /// Obtiene todas las sucursales
        /// </summary>
        /// <returns>Lista de todas las sucursales</returns>
        [HttpGet]
        [Route(path + "obtener-todas")]
        public HttpResponseMessage ObtenerTodas()
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerTodas();
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene una sucursal por su ID
        /// </summary>
        /// <param name="id">ID de la sucursal</param>
        /// <returns>Sucursal encontrada</returns>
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
                    respuesta = Request.CreateResponse(HttpStatusCode.NotFound, "Sucursal no encontrada");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene sucursales activas
        /// </summary>
        /// <returns>Lista de sucursales activas</returns>
        [HttpGet]
        [Route(path + "obtener-activas")]
        public HttpResponseMessage ObtenerActivas()
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerActivas();
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene sucursales por tipo de producto
        /// </summary>
        /// <param name="tipoProducto">Tipo de producto (PINO, MELAMINA)</param>
        /// <returns>Lista de sucursales del tipo especificado</returns>
        [HttpGet]
        [Route(path + "obtener-por-tipo-producto/{tipoProducto}")]
        public HttpResponseMessage ObtenerPorTipoProducto(string tipoProducto)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPorTipoProducto(tipoProducto);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene una sucursal por nombre
        /// </summary>
        /// <param name="nombre">Nombre de la sucursal</param>
        /// <returns>Sucursal encontrada</returns>
        [HttpGet]
        [Route(path + "obtener-por-nombre/{nombre}")]
        public HttpResponseMessage ObtenerPorNombre(string nombre)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPorNombre(nombre);
                if (proceso != null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.NotFound, "Sucursal no encontrada");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene sucursales por perfil de usuario
        /// </summary>
        /// <param name="idPerfil">ID del perfil del usuario</param>
        /// <returns>Lista de sucursales disponibles para el perfil</returns>
        [HttpGet]
        [Route(path + "obtener-por-perfil-usuario/{idPerfil}")]
        public HttpResponseMessage ObtenerPorPerfilUsuario(int idPerfil)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPorPerfilUsuario(idPerfil);
                respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Crea una nueva sucursal
        /// </summary>
        /// <param name="datos">Datos de la sucursal a crear</param>
        /// <returns>Resultado de la creación</returns>
        [HttpPost]
        [Route(path + "nuevo")]
        public HttpResponseMessage Nuevo([FromBody] Sucursales datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Los datos de la sucursal no pueden ser nulos");
                    return respuesta;
                }

                var proceso = service.Insertar(datos);
                if (proceso > 0)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.Created, new { id = proceso, mensaje = "Sucursal creada exitosamente" });
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo crear la sucursal");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Edita una sucursal existente
        /// </summary>
        /// <param name="datos">Datos actualizados de la sucursal</param>
        /// <returns>Resultado de la actualización</returns>
        [HttpPost]
        [Route(path + "editar")]
        public HttpResponseMessage Editar([FromBody] Sucursales datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Los datos de la sucursal no pueden ser nulos");
                    return respuesta;
                }

                var proceso = service.Actualizar(datos);
                if (proceso)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, new { mensaje = "Sucursal actualizada exitosamente" });
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar la sucursal");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Actualiza el estado activo de una sucursal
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
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Los datos no pueden ser nulos");
                    return respuesta;
                }

                var proceso = service.ActualizarEstado(datos.id, !datos.isdelete, datos.log);
                if (proceso)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, new { mensaje = "Estado de sucursal actualizado exitosamente" });
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar el estado de la sucursal");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        /// <summary>
        /// Actualiza el estado de eliminación de una sucursal
        /// </summary>
        /// <param name="datos">Datos para actualizar el estado de eliminación</param>
        /// <returns>Resultado de la actualización</returns>
        [HttpPost]
        [Route(path + "actualizar-estado-eliminacion")]
        public HttpResponseMessage ActualizarEstadoEliminacion([FromBody] ActualizarEstados datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                if (datos == null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "Los datos no pueden ser nulos");
                    return respuesta;
                }

                var proceso = service.ActualizarEstadoEliminacion(datos.id, datos.isdelete, datos.log);
                if (proceso)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, new { mensaje = "Estado de eliminación actualizado exitosamente" });
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.BadRequest, "No se pudo actualizar el estado de eliminación de la sucursal");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }
    }
}
