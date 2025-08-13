using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class EstadosFacturaRepositorio
    {
        private readonly ApplicationContext context;
        public EstadosFacturaRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<EstadosFactura> ObtenerTodos()
        {
            List<EstadosFactura> respuesta = new List<EstadosFactura>();
            try
            {
                var datos = context.EstadosFactura.ToList();
                if (datos.Count() > 0)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public EstadosFactura Obtener(int id)
        {
            EstadosFactura respuesta = null;
            try
            {
                var datos = context.EstadosFactura.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (datos != null)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public EstadosFactura ObtenerPorNombre(string nombre)
        {
            EstadosFactura respuesta = null;
            try
            {
                var datos = context.EstadosFactura.Where(item => item.nombre.Equals(nombre)).FirstOrDefault();
                if (datos != null)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        //CRUD
        public bool Insertar(EstadosFactura datos)
        {
            bool respuesta = false;
            try
            {
                var valido = context.EstadosFactura.Where(item => item.nombre.Equals(datos.nombre)).FirstOrDefault();
                if (valido == null)
                {
                    context.EstadosFactura.Add(datos);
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
        public bool Editar(EstadosFactura datos)
        {
            bool respuesta = false;
            try
            {
                var existente = context.EstadosFactura.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (existente != null)
                {
                    existente.nombre = datos.nombre;
                    existente.userLog = datos.userLog;
                    existente.fechaLog = datos.fechaLog;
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
                var existente = context.EstadosFactura.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (existente != null)
                {
                    existente.IsDeleted = isdelete;
                    existente.userLog = userLog;
                    existente.fechaLog = fechaLog;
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
    }
}
