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
    public class UsuariosController : ApiController
    {
        private readonly UsuariosManager service;
        private const string path = "usuarios/";

        public UsuariosController()
        {
            service = new UsuariosManager();
        }

        /// <summary>
        /// Autentica un usuario
        /// </summary>
        /// <param name="datos">Datos de login</param>
        /// <returns>Usuario autenticado</returns>
        [HttpPost]
        [Route(path + "autenticar")]
        public HttpResponseMessage Autenticar([FromBody] LoginDTO datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Autenticar(datos);
                if (proceso != null)
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, proceso);
                }
                else
                {
                    respuesta = Request.CreateResponse(HttpStatusCode.Unauthorized, "Credenciales inválidas");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateResponse(HttpStatusCode.NotFound, ex.Message);
            }
            return respuesta;
        }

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

        [HttpGet]
        [Route(path + "obtener/{id}")]
        public HttpResponseMessage Obtener([FromUri] int id)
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
        /// Obtiene usuarios por sucursal
        /// </summary>
        /// <param name="sucursal">Sucursal (PINO o MELAMINA)</param>
        /// <returns>Lista de usuarios de la sucursal</returns>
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
        /// Obtiene usuarios por perfil
        /// </summary>
        /// <param name="idPerfil">ID del perfil</param>
        /// <returns>Lista de usuarios del perfil</returns>
        [HttpGet]
        [Route(path + "obtener-por-perfil/{idPerfil}")]
        public HttpResponseMessage ObtenerPorPerfil(int idPerfil)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.ObtenerPorPerfil(idPerfil);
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

        [HttpPost]
        [Route(path + "nuevo")]
        public HttpResponseMessage Insertar([FromBody] Usuarios datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Insertar(datos);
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

        [HttpPost]
        [Route(path + "editar")]
        public HttpResponseMessage Editar([FromBody] Usuarios datos)
        {
            HttpResponseMessage respuesta = new HttpResponseMessage();
            try
            {
                var proceso = service.Editar(datos);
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
        /// Actualiza el estado de un usuario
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
                var proceso = service.ActualizarEstado(datos.id, !datos.isdelete, new Logs { userLog = "Sistema", fechaLog = DateTime.Now });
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