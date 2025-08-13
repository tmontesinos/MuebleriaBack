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

namespace WebApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class PerfilesController : ApiController
    {
        private readonly PerfilesManager service;
        private const string path = "perfiles/";

        public PerfilesController()
        {
            service = new PerfilesManager();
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

        [HttpPost]
        [Route(path + "nuevo")]
        public HttpResponseMessage Insertar([FromBody] Perfiles datos)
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
        public HttpResponseMessage Editar([FromBody] Perfiles datos)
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
    }
}