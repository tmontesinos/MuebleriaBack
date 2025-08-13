using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class TiposFacturaRepositorio
    {
        private readonly ApplicationContext context;
        public TiposFacturaRepositorio()
        {
            context = new ApplicationContext();
        }
        public List<TiposFacturas> ObtenerTodos()
        {
            List<TiposFacturas> respuesta = new List<TiposFacturas>();
            try
            {
                var existentes = context.TiposFactura.ToList();
                if(existentes.Count() > 0)
                {
                    respuesta = existentes;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public TiposFacturas Obtener(int id)
        {
            TiposFacturas respuesta = null;
            try
            {
                var generado = context.TiposFactura.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
        public TiposFacturas ObtenerPorNombre(string nombre)
        {
            TiposFacturas respuesta = null;
            try
            {
                var generado = context.TiposFactura.Where(item => item.nombre.Equals(nombre)).FirstOrDefault();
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
        public TiposFacturas ObtenerPorPrefijo(string prefijo)
        {
            TiposFacturas respuesta = null;
            try
            {
                var generado = context.TiposFactura.Where(item => item.prefijo.Equals(prefijo)).FirstOrDefault();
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
        public bool Insertar(TiposFacturas datos)
        {
            bool respuesta = false;
            try
            {
                context.TiposFactura.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public bool Editar(TiposFacturas datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.TiposFactura.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null) {
                    generado.nombre   = datos.nombre;
                    generado.userLog  = datos.userLog;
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
                var generado = context.TiposFactura.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
