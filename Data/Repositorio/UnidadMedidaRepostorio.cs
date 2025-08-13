using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class UnidadMedidaRepostorio
    {
        private readonly ApplicationContext context;
        public UnidadMedidaRepostorio()
        {
            context = new ApplicationContext();
        }

        public List<UnidadMedida> ObtenerTodos()
        {
            List<UnidadMedida> respuesta = new List<UnidadMedida>();
            try
            {
                var generados = context.UnidadMedida.ToList();
                if (generados.Count() > 0) { 
                    respuesta = generados;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public UnidadMedida Obtener(int id)
        {
            UnidadMedida respuesta = null;
            try
            {
                var generados = context.UnidadMedida.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generados != null)
                {
                    respuesta = generados;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public UnidadMedida ObtenerPorNombre(string nombre)
        {
            UnidadMedida respuesta = null;
            try
            {
                var generado = context.UnidadMedida.Where(item => item.nombre.Equals(nombre)).FirstOrDefault();
                if (generado != null)
                {
                    respuesta = generado;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        //CRUD
        public bool Insertar(UnidadMedida datos)
        {
            bool respuesta = false;
            try
            {
                context.UnidadMedida.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public bool Editar(UnidadMedida datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.UnidadMedida.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.nombre = datos.nombre;
                    generado.userLog = datos.userLog;
                    generado.fechaLog = datos.fechaLog;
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
                var generado = context.UnidadMedida.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.IsDeleted = isdelete;
                    generado.userLog   = userLog;
                    generado.fechaLog  = fechaLog;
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
